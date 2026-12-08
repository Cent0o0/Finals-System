using Barangay_E_Service_System.DATA;
using Barangay_E_Service_System.FORMS.Admin;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    public partial class AdminAllActivitiesControl : UserControl
    {
        private string currentFilter = "All";

        private bool isLoadingActivities;
        private bool isProcessingAction;

        public AdminAllActivitiesControl()
        {
            InitializeComponent();
            dgvAllActivities.CellFormatting += GridActionColors.FormatViewButton;

            dgvAllActivities.AutoGenerateColumns = false;

            lblNoActivitiesFound.Visible = false;

            btnArchive.UseColumnTextForButtonValue = false;

            // Prevent manual editing of request information
            ReferenceID.ReadOnly = true;
            RequestType.ReadOnly = true;
            DateSubmitted.ReadOnly = true;
            Status.ReadOnly = true;

            dgvAllActivities.CurrentCellDirtyStateChanged +=
                dgvAllActivities_CurrentCellDirtyStateChanged;

            dgvAllActivities.CellValueChanged +=
                dgvAllActivities_CellValueChanged;

            dgvAllActivities.CellContentClick +=
                dgvAllActivities_CellContentClick;

            txtSearchActivities.TextChanged +=
                txtSearchActivities_TextChanged;

            LoadAllActivities();
        }

        // LOAD ALL ACTIVITIES
        private void LoadAllActivities(string searchTerm = "")
        {
            isLoadingActivities = true;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT ReferenceID, RequestType,
                               DateSubmitted, Status
                        FROM dbo.AllResidentRequests
                        WHERE IsArchived = @IsArchived

                        AND (
                            ReferenceID LIKE @Search
                            OR RequestType LIKE @Search
                            OR Status LIKE @Search
                        )

                        AND (
                            @Filter = 'All'
                            OR (@Filter = 'Certificate'
                                AND ReferenceID LIKE 'CRT-%')
                            OR (@Filter = 'Equipment'
                                AND ReferenceID LIKE 'RSV-%')
                            OR (@Filter = 'Complaint'
                                AND ReferenceID LIKE 'CMP-%')
                        )

                        ORDER BY DateSubmitted DESC";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Search", "%" + searchTerm + "%");

                        command.Parameters.AddWithValue(
                            "@IsArchived", chkShowArchived.Checked);

                        command.Parameters.AddWithValue(
                            "@Filter", currentFilter);

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }

                        dgvAllActivities.DataSource = dt;

                        ConfigureArchiveButtons();

                        lblNoActivitiesFound.Visible =
                            dt.Rows.Count == 0;

                        lblNoActivitiesFound.BringToFront();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load activities: " + ex.Message);
            }
            finally
            {
                isLoadingActivities = false;
            }
        }

        // GET AVAILABLE ACTIONS
        private string[] GetAvailableActions(
            string referenceID, string status)
        {
            if (referenceID.StartsWith("CRT-"))
            {
                if (status == "Pending")
                {
                    return new string[] { "Approve", "Reject" };
                }

                if (status == "Approved")
                {
                    return new string[] { "Release" };
                }
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                if (status == "Pending")
                {
                    return new string[] { "Approve", "Reject" };
                }

                if (status == "Approved")
                {
                    return new string[] { "Release" };
                }

                if (status == "Borrowed")
                {
                    return new string[] { "Return" };
                }
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                if (status == "Pending")
                {
                    return new string[] { "In Progress", "Reject" };
                }

                if (status == "In Progress")
                {
                    return new string[] { "Resolve" };
                }
            }

            return new string[0];
        }

        private void ConfigureArchiveButtons()
        {
            foreach (DataGridViewRow row in dgvAllActivities.Rows)
            {
                string status =
                    Convert.ToString(row.Cells["Status"].Value);

                if (chkShowArchived.Checked)
                {
                    row.Cells["btnArchive"].Value = "Restore";
                }
                else if (CanArchive(status))
                {
                    row.Cells["btnArchive"].Value = "Archive";
                }
                else
                {
                    row.Cells["btnArchive"].Value = "";
                }
            }
        }

        // CHECK IF REQUEST CAN BE ARCHIVED
        private bool CanArchive(string status)
        {
            return status == "Released" ||
                   status == "Returned" ||
                   status == "Resolved" ||
                   status == "Rejected" ||
                   status == "Cancelled";
        }

        // SEARCH ACTIVITIES
        private void txtSearchActivities_TextChanged(
            object sender, EventArgs e)
        {
            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // SHOW ARCHIVED ACTIVITIES
        private void chkShowArchived_CheckedChanged(
            object sender, EventArgs e)
        {
            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // COMMIT COMBOBOX CHANGES
        private void dgvAllActivities_CurrentCellDirtyStateChanged(
            object sender, EventArgs e)
        {
            if (dgvAllActivities.IsCurrentCellDirty &&
                dgvAllActivities.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvAllActivities.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }

        // HANDLE SELECTED ACTION
        private void dgvAllActivities_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (isLoadingActivities || isProcessingAction)
            {
                return;
            }

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvAllActivities.Columns[e.ColumnIndex].Name
                != "cmbAction")
            {
                return;
            }

            if (chkShowArchived.Checked)
            {
                return;
            }

            DataGridViewRow row =
                dgvAllActivities.Rows[e.RowIndex];

            string referenceID =
                Convert.ToString(row.Cells["ReferenceID"].Value);

            string currentStatus =
                Convert.ToString(row.Cells["Status"].Value);

            string selectedAction =
                Convert.ToString(row.Cells["cmbAction"].Value);

            if (string.IsNullOrEmpty(referenceID) ||
                string.IsNullOrEmpty(selectedAction))
            {
                return;
            }

            isProcessingAction = true;

            BeginInvoke(new Action(() =>
            {
                ProcessAction(
                    referenceID,
                    currentStatus,
                    selectedAction);
            }));
        }

        // PROCESS REQUEST ACTION
        private void ProcessAction(
            string referenceID,
            string currentStatus,
            string selectedAction)
        {
            try
            {
                dgvAllActivities.EndEdit();

                bool validAction = false;

                foreach (string action in GetAvailableActions(
                    referenceID, currentStatus))
                {
                    if (action == selectedAction)
                    {
                        validAction = true;
                        break;
                    }
                }

                if (!validAction)
                {
                    MessageBox.Show("Invalid request action.");
                    return;
                }

                // Equipment processing will be implemented next
                if (referenceID.StartsWith("RSV-"))
                {
                    ProcessEquipmentAction( referenceID, currentStatus, selectedAction);

                    return;
                }

                string newStatus = "";

                if (selectedAction == "Approve")
                {
                    newStatus = "Approved";
                }
                else if (selectedAction == "Reject")
                {
                    newStatus = "Rejected";
                }
                else if (selectedAction == "Release")
                {
                    newStatus = "Released";
                }
                else if (selectedAction == "In Progress")
                {
                    newStatus = "In Progress";
                }
                else if (selectedAction == "Resolve")
                {
                    newStatus = "Resolved";
                }

                if (newStatus == "")
                {
                    return;
                }

                DialogResult confirmation = MessageBox.Show(
                    "Change the status of " + referenceID +
                    " to " + newStatus + "?",
                    "Confirm Action",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                UpdateRequestStatus(
                    referenceID, currentStatus, newStatus);

                MessageBox.Show(
                    "Request status updated successfully.",
                    "Request Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update request: " + ex.Message);
            }
            finally
            {
                LoadAllActivities(txtSearchActivities.Text.Trim());

                isProcessingAction = false;
            }
        }
        private void ProcessEquipmentAction(
    string referenceID,
    string currentStatus,
    string selectedAction)
        {
            string newStatus = "";

            if (selectedAction == "Approve" &&
                currentStatus == "Pending")
            {
                newStatus = "Approved";
            }
            else if (selectedAction == "Reject" &&
                     currentStatus == "Pending")
            {
                newStatus = "Rejected";
            }
            else if (selectedAction == "Release" &&
                     currentStatus == "Approved")
            {
                newStatus = "Borrowed";
            }
            else if (selectedAction == "Return" &&
                     currentStatus == "Borrowed")
            {
                newStatus = "Returned";
            }
            else
            {
                MessageBox.Show("Invalid equipment action.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                selectedAction + " reservation " + referenceID + "?",
                "Confirm Equipment Action",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    // Prevent simultaneous inventory changes
                    string lockQuery = @"
                SELECT COUNT(*)
                FROM dbo.Equipment WITH (TABLOCKX, HOLDLOCK)";

                    using (SqlCommand command =
                        new SqlCommand(lockQuery, connection, transaction))
                    {
                        command.ExecuteScalar();
                    }

                    int reservationID;
                    DateTime borrowingDate;
                    DateTime returnDate;
                    DateTime today = DateTime.Today;

                    // GET RESERVATION INFORMATION
                    string query = @"
                SELECT ReservationID, EventDate, ReturnDate
                FROM dbo.EquipmentReservations
                WITH (UPDLOCK, HOLDLOCK)
                WHERE ReferenceID = @ReferenceID
                AND Status = @CurrentStatus";

                    using (SqlCommand command =
                        new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        command.Parameters.AddWithValue(
                            "@CurrentStatus", currentStatus);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception(
                                    "Reservation status has already changed.");
                            }

                            reservationID =
                                Convert.ToInt32(reader["ReservationID"]);

                            borrowingDate =
                                Convert.ToDateTime(reader["EventDate"]).Date;

                            returnDate =
                                reader["ReturnDate"] == DBNull.Value
                                ? borrowingDate
                                : Convert.ToDateTime(reader["ReturnDate"]).Date;
                        }
                    }

                    // APPROVE EQUIPMENT
                    if (selectedAction == "Approve")
                    {
                        if (borrowingDate < today)
                        {
                            throw new Exception(
                                "The borrowing date has already passed.");
                        }

                        CheckEquipmentApproval(
                            connection,
                            transaction,
                            reservationID,
                            borrowingDate,
                            returnDate);
                    }

                    // RELEASE EQUIPMENT
                    else if (selectedAction == "Release")
                    {
                        if (today < borrowingDate || today > returnDate)
                        {
                            throw new Exception(
                                "Equipment can only be released within the reserved dates.");
                        }

                        UpdateEquipmentStock(
                            connection,
                            transaction,
                            reservationID,
                            false);
                    }

                    // RETURN EQUIPMENT
                    else if (selectedAction == "Return")
                    {
                        UpdateEquipmentStock(
                            connection,
                            transaction,
                            reservationID,
                            true);
                    }

                    // UPDATE RESERVATION STATUS
                    string updateQuery = @"
                UPDATE dbo.EquipmentReservations
                SET Status = @NewStatus,
                    ActualReturnDate =
                        CASE
                            WHEN @NewStatus = 'Returned'
                            THEN @Today
                            ELSE ActualReturnDate
                        END
                WHERE ReservationID = @ReservationID
                AND Status = @CurrentStatus";

                    using (SqlCommand command =
                        new SqlCommand(updateQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@NewStatus", newStatus);

                        command.Parameters.AddWithValue(
                            "@Today", today);

                        command.Parameters.AddWithValue(
                            "@ReservationID", reservationID);

                        command.Parameters.AddWithValue(
                            "@CurrentStatus", currentStatus);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to update reservation status.");
                        }
                    }

                    // UPDATE REQUEST TRACKING
                    string trackingQuery = @"
                UPDATE dbo.AllResidentRequests
                SET Status = @NewStatus
                WHERE ReferenceID = @ReferenceID
                AND Status = @CurrentStatus
                AND IsArchived = 0";

                    using (SqlCommand command =
                        new SqlCommand(trackingQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@NewStatus", newStatus);

                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        command.Parameters.AddWithValue(
                            "@CurrentStatus", currentStatus);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to update request tracking.");
                        }
                    }

                    transaction.Commit();
                }
            }

            MessageBox.Show(
                "Reservation successfully updated to " + newStatus + ".");
        }
        private DataTable GetReservedEquipment(
    SqlConnection connection,
    SqlTransaction transaction,
    int reservationID)
        {
            DataTable equipment = new DataTable();

            string query = @"
        SELECT I.EquipmentID,
               I.Quantity,
               E.EquipmentName,
               E.TotalQuantity,
               E.AvailableQuantity
        FROM dbo.EquipmentReservationItems I

        INNER JOIN dbo.Equipment E
        ON I.EquipmentID = E.EquipmentID

        WHERE I.ReservationID = @ReservationID";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue(
                    "@ReservationID", reservationID);

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(equipment);
                }
            }

            if (equipment.Rows.Count == 0)
            {
                throw new Exception(
                    "No equipment items found in this reservation.");
            }

            return equipment;
        }
        private void CheckEquipmentApproval(
    SqlConnection connection,
    SqlTransaction transaction,
    int reservationID,
    DateTime borrowingDate,
    DateTime returnDate)
        {
            if (returnDate < borrowingDate)
            {
                throw new Exception("Invalid reservation dates.");
            }

            DataTable requestedItems = GetReservedEquipment(
                connection, transaction, reservationID);

            DataTable existingReservations = new DataTable();

            string query = @"
        SELECT I.EquipmentID,
               I.Quantity,
               R.EventDate,
               R.ReturnDate,
               R.Status

        FROM dbo.EquipmentReservationItems I

        INNER JOIN dbo.EquipmentReservations R
        ON I.ReservationID = R.ReservationID

        WHERE R.Status IN ('Approved', 'Borrowed')
        AND R.ReservationID != @ReservationID";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue(
                    "@ReservationID", reservationID);

                using (SqlDataAdapter adapter =
                    new SqlDataAdapter(command))
                {
                    adapter.Fill(existingReservations);
                }
            }

            foreach (DataRow item in requestedItems.Rows)
            {
                int equipmentID =
                    Convert.ToInt32(item["EquipmentID"]);

                int requestedQuantity =
                    Convert.ToInt32(item["Quantity"]);

                int totalQuantity =
                    Convert.ToInt32(item["TotalQuantity"]);

                string equipmentName =
                    item["EquipmentName"].ToString();

                DateTime date = borrowingDate.Date;

                while (date <= returnDate.Date)
                {
                    long reservedQuantity = 0;

                    foreach (DataRow reservation in existingReservations.Rows)
                    {
                        if (Convert.ToInt32(
                            reservation["EquipmentID"]) != equipmentID)
                        {
                            continue;
                        }

                        DateTime existingStart =
                            Convert.ToDateTime(
                                reservation["EventDate"]).Date;

                        DateTime existingEnd =
                            reservation["ReturnDate"] == DBNull.Value
                            ? existingStart
                            : Convert.ToDateTime(
                                reservation["ReturnDate"]).Date;

                        string status =
                            reservation["Status"].ToString();

                        // Overdue equipment is still unavailable
                        if (status == "Borrowed" &&
                            existingEnd < DateTime.Today)
                        {
                            existingEnd = returnDate.Date;
                        }

                        if (date >= existingStart &&
                            date <= existingEnd)
                        {
                            reservedQuantity +=
                                Convert.ToInt32(reservation["Quantity"]);
                        }
                    }

                    if (reservedQuantity + requestedQuantity > totalQuantity)
                    {
                        throw new Exception(
                            "Insufficient " + equipmentName +
                            " on " + date.ToString("MMMM d, yyyy") + ".");
                    }

                    if (date == returnDate.Date)
                    {
                        break;
                    }

                    date = date.AddDays(1);
                }
            }
        }
        private void UpdateEquipmentStock(
    SqlConnection connection,
    SqlTransaction transaction,
    int reservationID,
    bool isReturning)
        {
            DataTable equipment = GetReservedEquipment(
                connection, transaction, reservationID);

            foreach (DataRow item in equipment.Rows)
            {
                int equipmentID =
                    Convert.ToInt32(item["EquipmentID"]);

                int quantity =
                    Convert.ToInt32(item["Quantity"]);

                string equipmentName =
                    item["EquipmentName"].ToString();

                int quantityChange;

                if (isReturning)
                {
                    quantityChange = quantity;
                }
                else
                {
                    quantityChange = -quantity;
                }

                string query = @"
            UPDATE dbo.Equipment
            SET AvailableQuantity =
                AvailableQuantity + @QuantityChange

            WHERE EquipmentID = @EquipmentID

            AND AvailableQuantity + @QuantityChange >= 0

            AND AvailableQuantity + @QuantityChange
                <= TotalQuantity";

                using (SqlCommand command =
                    new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue(
                        "@QuantityChange", quantityChange);

                    command.Parameters.AddWithValue(
                        "@EquipmentID", equipmentID);

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new Exception(
                            "Unable to update inventory for "
                            + equipmentName
                            + ". Please check the available quantity.");
                    }
                }
            }
        }
        // UPDATE CERTIFICATE OR COMPLAINT STATUS
        private void UpdateRequestStatus(
            string referenceID,
            string currentStatus,
            string newStatus)
        {
            string tableName;

            if (referenceID.StartsWith("CRT-"))
            {
                tableName = "dbo.CertificateRequests";
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                tableName = "dbo.Complaints";
            }
            else
            {
                throw new Exception("Invalid request type.");
            }

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    string query = "UPDATE " + tableName + @"
                        SET Status = @NewStatus
                        WHERE ReferenceID = @ReferenceID
                        AND Status = @CurrentStatus";

                    using (SqlCommand command =
                        new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@NewStatus", newStatus);

                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        command.Parameters.AddWithValue(
                            "@CurrentStatus", currentStatus);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Request status has already changed.");
                        }
                    }

                    // UPDATE REQUEST TRACKING
                    string trackingQuery = @"
                        UPDATE dbo.AllResidentRequests
                        SET Status = @NewStatus
                        WHERE ReferenceID = @ReferenceID
                        AND Status = @CurrentStatus
                        AND IsArchived = 0";

                    using (SqlCommand command =
                        new SqlCommand(
                            trackingQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue(
                            "@NewStatus", newStatus);

                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        command.Parameters.AddWithValue(
                            "@CurrentStatus", currentStatus);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to update request tracking.");
                        }
                    }

                    transaction.Commit();
                }
            }
        }

        // VIEW AND ARCHIVE BUTTONS
        private void dgvAllActivities_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                isProcessingAction)
            {
                return;
            }

            string columnName =
                dgvAllActivities.Columns[e.ColumnIndex].Name;

            DataGridViewRow row =
                dgvAllActivities.Rows[e.RowIndex];

            string referenceID =
                Convert.ToString(row.Cells["ReferenceID"].Value);

            string status =
                Convert.ToString(row.Cells["Status"].Value);

            if (string.IsNullOrEmpty(referenceID))
            {
                return;
            }

            if (columnName == "btnView")
            {
                LoadActivityDetails(referenceID);
            }
            else if (columnName == "btnArchive")
            {
                if (!chkShowArchived.Checked && !CanArchive(status))
                {
                    MessageBox.Show(
                        "Only completed requests can be archived.");

                    return;
                }

                ArchiveRequest(referenceID);
            }
        }

        // VIEW REQUEST DETAILS
        private void LoadActivityDetails(string referenceID)
        {
            using (AdminRequestDetailsForm form =
                new AdminRequestDetailsForm(referenceID))
            {
                form.ShowDialog(this);
            }
        }

        // ARCHIVE OR RESTORE REQUEST
        private void ArchiveRequest(string referenceID)
        {
            bool archive = !chkShowArchived.Checked;

            string action = archive ? "Archive" : "Restore";

            DialogResult confirmation = MessageBox.Show(
                action + " request " + referenceID + "?",
                "Confirm " + action,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query;

                    if (archive)
                    {
                        query = @"
                            UPDATE dbo.AllResidentRequests
                            SET IsArchived = 1
                            WHERE ReferenceID = @ReferenceID
                            AND IsArchived = 0
                            AND Status IN (
                                'Released', 'Returned', 'Resolved',
                                'Rejected', 'Cancelled'
                            )";
                    }
                    else
                    {
                        query = @"
                            UPDATE dbo.AllResidentRequests
                            SET IsArchived = 0
                            WHERE ReferenceID = @ReferenceID
                            AND IsArchived = 1";
                    }

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception(
                                "Unable to change archive status.");
                        }
                    }
                }

                MessageBox.Show(
                    archive
                    ? "Request archived successfully."
                    : "Request restored successfully.");

                LoadAllActivities(txtSearchActivities.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to " + action.ToLower() +
                    " request: " + ex.Message);
            }
        }

        // ALL FILTER
        private void btnAll_Click_1(
            object sender, EventArgs e)
        {
            currentFilter = "All";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // CERTIFICATE FILTER
        private void btnCertificate_Click_1(
            object sender, EventArgs e)
        {
            currentFilter = "Certificate";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // EQUIPMENT FILTER
        private void btnEquipment_Click_1(
            object sender, EventArgs e)
        {
            currentFilter = "Equipment";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // COMPLAINT FILTER
        private void btnComplaint_Click_1(
            object sender, EventArgs e)
        {
            currentFilter = "Complaint";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            if (Parent?.Parent is AdminDashboardControl dashboard)
            {
                dashboard.ShowDashboardContent();
            }
        }

    }
}
