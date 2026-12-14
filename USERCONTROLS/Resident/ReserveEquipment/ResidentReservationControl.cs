
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Barangay_E_Service_System.FORMS.Resident;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentReservationControl : UserControl
    {
        private string residentID;
        private string editReferenceID = "";
        private bool isSubmitting;
        private bool loadingEquipment;

        public ResidentReservationControl()
        {
            InitializeComponent();
            ConfigureLayout();
        }
        public ResidentReservationControl(string residentID, string referenceID) : this(residentID)
        {
            editReferenceID = referenceID;

            lblWelcome.Text = "Edit Equipment Reservation";
            btnSubmit.Text = "Save Changes";

            LoadExistingReservation();
        }

        public ResidentReservationControl(string residentID) : this()
        {
            this.residentID = residentID;

            dtpBorrowingDate.MinDate = DateTime.Today;
            dtpReturnDate.MinDate = DateTime.Today;

            LoadResidentInformation();
            LoadEquipment();
        }
        private void LoadExistingReservation()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int reservationID;

                    DateTime borrowingDate;
                    DateTime returnDate;

                    string query = @"SELECT ReservationID, EventName,
                                    EventLocation, EventDate,
                                    ReturnDate, AdditionalRemarks
                             FROM dbo.EquipmentReservations
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);

                        command.Parameters.AddWithValue("@ResidentID", Convert.ToInt32(residentID));

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                DisableReservationSubmission();

                                MessageBox.Show("Only pending reservations can be edited.");

                                return;
                            }

                            reservationID = Convert.ToInt32(reader["ReservationID"]);

                            txtEventName.Text = reader["EventName"].ToString();

                            txtEventLocation.Text = reader["EventLocation"].ToString();

                            borrowingDate = Convert.ToDateTime(reader["EventDate"]).Date;

                            returnDate = borrowingDate;

                            if (reader["ReturnDate"] != DBNull.Value)
                            {
                                returnDate = Convert.ToDateTime(reader["ReturnDate"]).Date;
                            }

                            txtRemarks.Text = reader["AdditionalRemarks"].ToString();
                        }
                    }

                    // Prevent past reservation dates
                    if (borrowingDate < DateTime.Today)
                    {
                        borrowingDate = DateTime.Today;

                        MessageBox.Show("The previous borrowing date has passed. Please select new dates.");
                    }

                    if (returnDate < borrowingDate)
                    {
                        returnDate = borrowingDate;
                    }

                    dtpBorrowingDate.Value = borrowingDate;
                    dtpReturnDate.Value = returnDate;

                    LoadEquipment();

                    // Load previously requested quantities that still fit the available stock.
                    bool needsQuantityReview = false;
                    string itemQuery = @"SELECT EquipmentID, Quantity
                                 FROM dbo.EquipmentReservationItems
                                 WHERE ReservationID = @ReservationID";

                    using (SqlCommand command = new SqlCommand(itemQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ReservationID", reservationID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int equipmentID = Convert.ToInt32(reader["EquipmentID"]);

                                int quantity = Convert.ToInt32(reader["Quantity"]);

                                if (!RestoreRequestedQuantity(equipmentID, quantity))
                                {
                                    needsQuantityReview = true;
                                }
                            }
                        }
                    }

                    if (needsQuantityReview)
                    {
                        MessageBox.Show("Some saved quantities exceed the available stock. Review the equipment before saving.");
                    }
                }
            }
            catch (Exception)
            {
                DisableReservationSubmission();

                MessageBox.Show("Unable to load reservation. Please try again.");
            }
        }

        private bool RestoreRequestedQuantity(int equipmentID, int quantity)
        {
            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                if (Convert.ToInt32(row.Cells["colEquipmentID"].Value) == equipmentID &&
                    quantity >= 0 && quantity <= Convert.ToInt32(row.Cells["colAvailableQuantity"].Value))
                {
                    row.Cells["colRequestedQuantity"].Value = quantity;
                    return true;
                }
            }

            return false;
        }

        private void LoadResidentInformation()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT FullName, Address, ContactNumber
                                     FROM dbo.Residents
                                     WHERE ResidentID = @ResidentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFullName.Text = reader["FullName"].ToString();

                                txtAddress.Text = reader["Address"].ToString();

                                txtContactNumber.Text = reader["ContactNumber"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load resident information. Please try again.");
            }
        }

        private void LoadEquipment()
        {
            loadingEquipment = true;

            try
            {
                dgvEquipment.Rows.Clear();

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    DataTable reservations = new DataTable();

                    string reservationQuery = @"
                SELECT i.EquipmentID, i.Quantity,
                       r.EventDate, r.ReturnDate, r.Status
                FROM dbo.EquipmentReservationItems AS i
                INNER JOIN dbo.EquipmentReservations AS r
                ON i.ReservationID = r.ReservationID
                WHERE r.Status IN ('Approved', 'Borrowed')";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(reservationQuery, connection))
                    {
                        adapter.Fill(reservations);
                    }

                    string query = @"SELECT EquipmentID,
                                    EquipmentName,
                                    TotalQuantity - DamagedQuantity AS UsableQuantity
                             FROM dbo.Equipment
                             ORDER BY EquipmentName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int equipmentID = Convert.ToInt32(reader["EquipmentID"]);

                                int usableQuantity = Convert.ToInt32(reader["UsableQuantity"]);

                                int availableQuantity = GetAvailableQuantity(reservations, equipmentID, usableQuantity);

                                AddEquipmentRow(equipmentID, reader["EquipmentName"].ToString() ?? "", availableQuantity);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                dgvEquipment.Rows.Clear();

                MessageBox.Show("Unable to load equipment. Please try again.");
            }
            finally
            {
                loadingEquipment = false;
                UpdateRequestedTotal();
            }
        }

        private void AddEquipmentRow(int equipmentID, string equipmentName, int availableQuantity)
        {
            int index = dgvEquipment.Rows.Add();
            DataGridViewCellCollection cells = dgvEquipment.Rows[index].Cells;
            bool available = availableQuantity > 0;

            cells["colEquipmentID"].Value = equipmentID;
            cells["colEquipmentName"].Value = equipmentName;
            cells["colAvailableQuantity"].Value = availableQuantity;
            cells["colAvailabilityStatus"].Value = available ? "Available" : "Unavailable";

            Color statusColor = available ? Color.FromArgb(22, 101, 52) : Color.FromArgb(185, 28, 28);
            cells["colAvailabilityStatus"].Style.ForeColor = statusColor;
            cells["colAvailabilityStatus"].Style.SelectionForeColor = statusColor;

            cells["colRequestedQuantity"].Value = 0;
            cells["colRequestedQuantity"].ReadOnly = !available;
            if (!available)
            {
                cells["colRequestedQuantity"].Style.BackColor = Color.FromArgb(226, 232, 240);
            }
        }

        private int GetAvailableQuantity(DataTable reservations, int equipmentID, int usableQuantity)
        {
            return EquipmentAvailability.GetAvailableQuantity(reservations, equipmentID, usableQuantity,
                dtpBorrowingDate.Value.Date, dtpReturnDate.Value.Date, DateTime.Today);
        }

        private void ReservationDate_ValueChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(residentID))
            {
                return;
            }

            if (dtpReturnDate.Value.Date < dtpBorrowingDate.Value.Date)
            {
                dtpReturnDate.Value = dtpBorrowingDate.Value.Date;
                return;
            }

            LoadEquipment();
        }
        private static string? GetRequestedQuantityError(string? input, int availableQuantity, out int requestedQuantity)
        {
            requestedQuantity = 0;
            if (!string.IsNullOrWhiteSpace(input) && !int.TryParse(input.Trim(), System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out requestedQuantity))
            {
                return "Please enter a whole number.";
            }

            if (requestedQuantity < 0)
            {
                return "Quantity cannot be negative.";
            }

            if (requestedQuantity > availableQuantity)
            {
                return "Requested quantity exceeds available quantity.";
            }

            return null;
        }

        private void dgvEquipment_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (loadingEquipment || e.RowIndex < 0 || e.ColumnIndex != colRequestedQuantity.Index)
            {
                return;
            }

            DataGridViewCellCollection cells = dgvEquipment.Rows[e.RowIndex].Cells;
            int availableQuantity = Convert.ToInt32(cells["colAvailableQuantity"].Value);
            string? error = GetRequestedQuantityError(Convert.ToString(e.FormattedValue), availableQuantity, out _);
            cells["colRequestedQuantity"].ErrorText = error ?? "";
            e.Cancel = error != null;
        }

        private void dgvEquipment_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colRequestedQuantity.Index)
            {
                dgvEquipment.Rows[e.RowIndex].Cells[e.ColumnIndex].ErrorText = "";
            }
        }

        private void dgvEquipment_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (!loadingEquipment && e.RowIndex >= 0 && e.ColumnIndex == colRequestedQuantity.Index)
            {
                UpdateRequestedTotal();
            }
        }

        private void UpdateRequestedTotal()
        {
            long total = 0;
            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                if (int.TryParse(Convert.ToString(row.Cells["colRequestedQuantity"].Value), out int quantity) && quantity > 0)
                {
                    total += quantity;
                }
            }

            lblRequestedTotal.Text = "Total Requested Quantity: " + total;
        }

        private void chkAgreement_CheckedChanged(object? sender, EventArgs e)
        {
            btnSubmit.Enabled = chkAgreement.Enabled && chkAgreement.Checked;
        }

        private void DisableReservationSubmission()
        {
            chkAgreement.Checked = false;
            chkAgreement.Enabled = false;
            btnSubmit.Enabled = false;
        }

        private bool ValidateAgreement()
        {
            if (chkAgreement.Checked)
            {
                return true;
            }

            MessageBox.Show("Please acknowledge the borrowing agreement before continuing.");
            chkAgreement.Focus();
            return false;
        }

        private bool ValidateReservation()
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a reservation.");
                return false;
            }

            if (!ValidateAgreement())
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEventName.Text))
            {
                MessageBox.Show("Please enter the event name or purpose.");
                txtEventName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEventLocation.Text))
            {
                MessageBox.Show("Please enter the event location.");
                txtEventLocation.Focus();
                return false;
            }

            if (dtpBorrowingDate.Value.Date < DateTime.Today)
            {
                MessageBox.Show("Invalid borrowing date.");
                return false;
            }

            if (dtpReturnDate.Value.Date < dtpBorrowingDate.Value.Date)
            {
                MessageBox.Show("Invalid return date.");
                return false;
            }

            if (txtEventName.Text.Trim().Length > 150 ||
                txtEventLocation.Text.Trim().Length > 255 ||
                txtRemarks.Text.Trim().Length > 1000)
            {
                MessageBox.Show("One of the inputs exceeds the allowed length.");
                return false;
            }

            bool hasSelectedEquipment = false;

            if (!dgvEquipment.EndEdit())
            {
                MessageBox.Show("Please correct the requested quantity.");
                return false;
            }

            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                string? input = Convert.ToString(row.Cells["colRequestedQuantity"].Value);
                int availableQuantity = Convert.ToInt32(row.Cells["colAvailableQuantity"].Value);
                string? error = GetRequestedQuantityError(input, availableQuantity, out int requestedQuantity);

                if (error != null)
                {
                    MessageBox.Show(error);
                    return false;
                }

                row.Cells["colRequestedQuantity"].Value = requestedQuantity;

                if (requestedQuantity > 0)
                {
                    hasSelectedEquipment = true;
                }
            }

            if (!hasSelectedEquipment)
            {
                MessageBox.Show("Please select at least one equipment.");
                return false;
            }

            return true;
        }
        private bool CheckAvailability(SqlConnection connection, SqlTransaction transaction)
        {
            // Keep stock stable until the reservation is saved.
            const string lockQuery = @"SELECT COUNT(*) FROM dbo.Equipment WITH (TABLOCK, HOLDLOCK)";
            using (SqlCommand command = new SqlCommand(lockQuery, connection, transaction))
            {
                command.ExecuteScalar();
            }

            DataTable reservations = new DataTable();

            string query = @"
        SELECT i.EquipmentID, i.Quantity,
               r.EventDate, r.ReturnDate, r.Status
        FROM dbo.EquipmentReservationItems AS i
        INNER JOIN dbo.EquipmentReservations AS r
        ON i.ReservationID = r.ReservationID
        WHERE r.Status IN ('Approved', 'Borrowed')";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(reservations);
                }
            }

            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                int quantity = Convert.ToInt32(row.Cells["colRequestedQuantity"].Value);

                if (quantity > 0)
                {
                    int equipmentID = Convert.ToInt32(row.Cells["colEquipmentID"].Value);

                    string equipmentQuery = @"SELECT TotalQuantity - DamagedQuantity
                                      FROM dbo.Equipment
                                      WHERE EquipmentID = @EquipmentID";

                    using (SqlCommand command = new SqlCommand(equipmentQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@EquipmentID", equipmentID);

                        object result = command.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            return false;
                        }

                        int usableQuantity = Convert.ToInt32(result);

                        int availableQuantity = GetAvailableQuantity(reservations, equipmentID, usableQuantity);

                        if (quantity > availableQuantity)
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        // SAVE SELECTED EQUIPMENT
        private void SaveEquipmentItems(SqlConnection connection,
            SqlTransaction transaction, int reservationID)
        {
            string query = @"
                INSERT INTO dbo.EquipmentReservationItems
                (ReservationID, EquipmentID, Quantity)
                VALUES
                (@ReservationID, @EquipmentID, @Quantity)";

            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                int equipmentID = Convert.ToInt32(
                    row.Cells["colEquipmentID"].Value);

                int quantity = Convert.ToInt32(
                    row.Cells["colRequestedQuantity"].Value);

                if (quantity > 0)
                {
                    using (SqlCommand command = new SqlCommand(
                        query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ReservationID", reservationID);
                        command.Parameters.AddWithValue("@EquipmentID", equipmentID);
                        command.Parameters.AddWithValue("@Quantity", quantity);

                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        private void UpdateReservation()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, Convert.ToInt32(residentID), transaction))
                            return;

                        // Check equipment availability
                        if (!CheckAvailability(connection, transaction))
                        {
                            transaction.Rollback();

                            MessageBox.Show("Equipment availability has changed. Please select your quantities again.");

                            LoadEquipment();
                            return;
                        }

                        int reservationID;

                        // Update reservation information
                        string query = @"
                    UPDATE dbo.EquipmentReservations
                    SET EventName = @EventName,
                        EventLocation = @EventLocation,
                        EventDate = @EventDate,
                        ReturnDate = @ReturnDate,
                        Purpose = @Purpose,
                        AdditionalRemarks = @AdditionalRemarks
                    OUTPUT INSERTED.ReservationID
                    WHERE ReferenceID = @ReferenceID
                    AND ResidentID = @ResidentID
                    AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@EventName", txtEventName.Text.Trim());

                            command.Parameters.AddWithValue("@EventLocation", txtEventLocation.Text.Trim());

                            command.Parameters.AddWithValue("@EventDate", dtpBorrowingDate.Value.Date);

                            command.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value.Date);

                            command.Parameters.AddWithValue("@Purpose", txtEventName.Text.Trim());

                            command.Parameters.AddWithValue("@AdditionalRemarks", txtRemarks.Text.Trim());

                            command.Parameters.AddWithValue("@ReferenceID", editReferenceID);

                            command.Parameters.AddWithValue("@ResidentID", Convert.ToInt32(residentID));

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                transaction.Rollback();
                                DisableReservationSubmission();

                                MessageBox.Show("Only pending reservations can be edited.");

                                return;
                            }

                            reservationID = Convert.ToInt32(result);
                        }

                        // Remove previous equipment selections
                        string deleteQuery = @"
                    DELETE FROM dbo.EquipmentReservationItems
                    WHERE ReservationID = @ReservationID";

                        using (SqlCommand command = new SqlCommand(deleteQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReservationID", reservationID);

                            command.ExecuteNonQuery();
                        }

                        // Save updated equipment selections
                        SaveEquipmentItems(connection, transaction, reservationID);

                        transaction.Commit();
                    }
                }

                DisableReservationSubmission();

                RequestSubmissionSummaryForm.ShowSaved(this, editReferenceID, isEdit: true);
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update reservation. Please try again.");
            }
        }
        private void dtpBorrowingDate_ValueChanged(object sender, EventArgs e)
        {
            ReservationDate_ValueChanged(sender, e);
        }

        private void dtpReturnDate_ValueChanged(object sender, EventArgs e)
        {
            ReservationDate_ValueChanged(sender, e);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new ResidentHomeContentControl(residentID));
            }
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            if (isSubmitting || !btnSubmit.Enabled)
            {
                return;
            }

            isSubmitting = true;
            try
            {
                ReviewAndSaveReservation();
            }
            finally
            {
                isSubmitting = false;
            }
        }

        private void ReviewAndSaveReservation()
        {
            if (!chkAgreement.Enabled || !ValidateReservation())
            {
                return;
            }

            List<string> requestedEquipment = new List<string>();
            long totalRequested = 0;
            foreach (DataGridViewRow row in dgvEquipment.Rows)
            {
                int quantity = Convert.ToInt32(row.Cells["colRequestedQuantity"].Value);
                if (quantity > 0)
                {
                    requestedEquipment.Add(Convert.ToString(row.Cells["colEquipmentName"].Value) + " - " + quantity);
                    totalRequested += quantity;
                }
            }

            if (!RequestSubmissionSummaryForm.Review(this, "Equipment Reservation", editReferenceID,
                ("Full name", txtFullName.Text),
                ("Address", txtAddress.Text),
                ("Contact number", txtContactNumber.Text),
                ("Event name", txtEventName.Text),
                ("Event location", txtEventLocation.Text),
                ("Borrowing date", dtpBorrowingDate.Value.ToString("MMMM d, yyyy")),
                ("Return date", dtpReturnDate.Value.ToString("MMMM d, yyyy")),
                ("Requested equipment", string.Join(Environment.NewLine, requestedEquipment)),
                ("Total requested quantity", totalRequested.ToString()),
                ("Remarks", txtRemarks.Text),
                ("Borrowing agreement", chkAgreement.Checked ? "Acknowledged" : "Not acknowledged")) ||
                !ValidateReservation())
            {
                return;
            }

            if (editReferenceID != "")
            {
                UpdateReservation();
                return;
            }

            string referenceID = "";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, Convert.ToInt32(residentID), transaction))
                            return;

                        // Check that the resident exists
                        string residentQuery = @"SELECT COUNT(*)
                    FROM dbo.Residents
                    WHERE ResidentID = @ResidentID";

                        using (SqlCommand command = new SqlCommand(residentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ResidentID", Convert.ToInt32(residentID));

                            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                            {
                                transaction.Rollback();

                                MessageBox.Show("Resident record not found. Please sign in again.");
                                return;
                            }
                        }

                        // Check latest equipment availability
                        if (!CheckAvailability(connection, transaction))
                        {
                            transaction.Rollback();

                            MessageBox.Show("Equipment availability has changed. Please select your quantities again.");

                            LoadEquipment();
                            return;
                        }

                        int reservationID;

                        // Save reservation details
                        string query = @"
                    INSERT INTO dbo.EquipmentReservations
                    (
                        ResidentID,
                        EventName,
                        EventLocation,
                        EventDate,
                        ReturnDate,
                        Purpose,
                        AdditionalRemarks,
                        Status
                    )
                    OUTPUT INSERTED.ReservationID
                    VALUES
                    (
                        @ResidentID,
                        @EventName,
                        @EventLocation,
                        @EventDate,
                        @ReturnDate,
                        @Purpose,
                        @AdditionalRemarks,
                        'Pending'
                    )";

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ResidentID", Convert.ToInt32(residentID));

                            command.Parameters.AddWithValue("@EventName", txtEventName.Text.Trim());

                            command.Parameters.AddWithValue("@EventLocation", txtEventLocation.Text.Trim());

                            command.Parameters.AddWithValue("@EventDate", dtpBorrowingDate.Value.Date);

                            command.Parameters.AddWithValue("@ReturnDate", dtpReturnDate.Value.Date);

                            command.Parameters.AddWithValue("@Purpose", txtEventName.Text.Trim());

                            command.Parameters.AddWithValue("@AdditionalRemarks", txtRemarks.Text.Trim());

                            reservationID = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // Generate reference ID
                        referenceID = "RSV-" + reservationID.ToString("D5");

                        string referenceQuery = @"
                    UPDATE dbo.EquipmentReservations
                    SET ReferenceID = @ReferenceID
                    WHERE ReservationID = @ReservationID";

                        using (SqlCommand command = new SqlCommand(referenceQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);

                            command.Parameters.AddWithValue("@ReservationID", reservationID);

                            command.ExecuteNonQuery();
                        }

                        // Save selected equipment
                        SaveEquipmentItems(connection, transaction, reservationID);

                        // Save request for tracking
                        string trackingQuery = @"
                    INSERT INTO dbo.AllResidentRequests
                    (
                        ReferenceID,
                        RequestType,
                        DateSubmitted,
                        Status
                    )
                    VALUES
                    (
                        @ReferenceID,
                        'Equipment Reservation',
                        SYSDATETIME(),
                        'Pending'
                    )";

                        using (SqlCommand command = new SqlCommand(trackingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to submit reservation. Please try again.");
                return;
            }

            chkAgreement.Checked = false;
            RequestSubmissionSummaryForm.ShowSaved(this, referenceID);

            txtEventName.Clear();
            txtEventLocation.Clear();
            txtRemarks.Clear();

            LoadEquipment();
        }
        private void ConfigureLayout()
        {
            int designWidth = pnlForm.Width;
            Panel content = ResponsiveLayout.ScrollContent(pnlForm, 760, 1003);
            ResponsiveLayout.ResizeFields(content, designWidth);
        }
    }
}
