using System;
using System.Data;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;
using Barangay_E_Service_System.FORMS.Admin;

namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    public partial class AdminHomeContentControl : UserControl
    {
        private bool isLoadingActivities = false;
        private bool isProcessingAction = false;
        public AdminHomeContentControl()
        {
            InitializeComponent();

            dgvRecentActivities.AutoGenerateColumns = false;
            dgvRecentActivities.DataBindingComplete += dgvRecentActivities_DataBindingComplete;

            dgvRecentActivities.CurrentCellDirtyStateChanged += dgvRecentActivities_CurrentCellDirtyStateChanged;

            dgvRecentActivities.CellValueChanged += dgvRecentActivities_CellValueChanged;

            this.Load += AdminHomeContentControl_Load;
        }
        private void AdminHomeContentControl_Load(object sender, EventArgs e)
        {
            LoadRecentActivities();
            LoadDashboardStatistics();
        }
        private void LoadRecentActivities()
        {
            isLoadingActivities = true;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT ReferenceID, RequestType,DateSubmitted, Status FROM dbo.AllResidentRequests WHERE IsArchived = 0 AND Status IN ('Pending',
                    'Approved',
                    'Borrowed',
                    'In Progress') ORDER BY DateSubmitted DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dgvRecentActivities.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load activities: " + ex.Message);
            }
            finally
            {
                isLoadingActivities = false;
            }
        }
        private void dgvRecentActivities_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            bool previousState = isLoadingActivities;
            isLoadingActivities = true;

            try
            {
                ConfigureActionDropdown();
            }
            finally
            {
                isLoadingActivities = previousState;
            }
        }

        private void dgvRecentActivities_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvRecentActivities.IsCurrentCellDirty &&
                dgvRecentActivities.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvRecentActivities.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);
            }
        }
        private string[] GetAvailableActions(string referenceID, string status)
        {
            if (referenceID.StartsWith("CRT-"))
            {
                if (status == "Pending")
                    return new string[] { "Approve", "Reject" };

                if (status == "Approved")
                    return new string[] { "Release" };
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                if (status == "Pending")
                    return new string[] { "Approve", "Reject" };

                if (status == "Approved")
                    return new string[] { "Release" };

                if (status == "Borrowed")
                    return new string[] { "Return" };
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                if (status == "Pending")
                    return new string[] { "In Progress", "Reject" };

                if (status == "In Progress")
                    return new string[] { "Resolve" };
            }

            return new string[0];
        }
        private void ConfigureActionDropdown()
        {
            foreach (DataGridViewRow row in dgvRecentActivities.Rows)
            {
                string referenceID = Convert.ToString(
                    row.Cells["ReferenceID"].Value);

                string status = Convert.ToString(
                    row.Cells["Status"].Value);

                DataGridViewComboBoxCell actionCell =
                    (DataGridViewComboBoxCell)row.Cells["cmbAction"];

                actionCell.Value = null;
                actionCell.Items.Clear();

                string[] actions =
                    GetAvailableActions(referenceID, status);

                foreach (string action in actions)
                {
                    actionCell.Items.Add(action);
                }

                if (actionCell.Items.Count == 0)
                {
                    actionCell.ReadOnly = true;

                    actionCell.DisplayStyle =
                        DataGridViewComboBoxDisplayStyle.Nothing;
                }
                else
                {
                    actionCell.ReadOnly = false;

                    actionCell.DisplayStyle =
                        DataGridViewComboBoxDisplayStyle.DropDownButton;
                }
            }
        }
        private void dgvRecentActivities_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (isLoadingActivities || isProcessingAction)
            {
                return;
            }

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvRecentActivities.Columns[e.ColumnIndex].Name
                != "cmbAction")
            {
                return;
            }

            DataGridViewRow row =
                dgvRecentActivities.Rows[e.RowIndex];

            string referenceID = Convert.ToString(
                row.Cells["ReferenceID"].Value);

            string currentStatus = Convert.ToString(
                row.Cells["Status"].Value);

            string selectedAction = Convert.ToString(
                row.Cells["cmbAction"].Value);

            if (string.IsNullOrEmpty(referenceID) ||
                string.IsNullOrEmpty(selectedAction))
            {
                return;
            }

            isProcessingAction = true;

            BeginInvoke(new Action(() =>
            {
                ProcessDashboardAction(
                    referenceID,
                    currentStatus,
                    selectedAction);
            }));
        }
        private void ProcessDashboardAction( string referenceID,string currentStatus, string selectedAction)
        {
            try
            {
                dgvRecentActivities.EndEdit();

                bool validAction = false;

                foreach (string action in
                    GetAvailableActions(referenceID, currentStatus))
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

                // EQUIPMENT RESERVATIONS
                if (referenceID.StartsWith("RSV-"))
                {
                    ProcessEquipmentAction(
                        referenceID,
                        currentStatus,
                        selectedAction);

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
                    referenceID,
                    currentStatus,
                    newStatus);

                MessageBox.Show(
                    "Request status updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update request: " + ex.Message);
            }
            finally
            {
                LoadRecentActivities();
                LoadDashboardStatistics();

                isProcessingAction = false;
            }
        }

        private void dgvRecentActivities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvRecentActivities.Columns[e.ColumnIndex].Name != "btnView")
            {
                return;
            }

            string referenceID = Convert.ToString(
                dgvRecentActivities.Rows[e.RowIndex]
                .Cells["ReferenceID"].Value);

            if (string.IsNullOrEmpty(referenceID))
            {
                return;
            }

            using (AdminRequestDetailsForm form =
                new AdminRequestDetailsForm(referenceID))
            {
                form.ShowDialog(this);
            }
        }
        private void LoadDashboardStatistics()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT
                    (SELECT COUNT(*) FROM dbo.Residents) AS TotalResidents,
                    (SELECT COUNT(*) FROM dbo.AllResidentRequests) AS TotalRequests,
                    (SELECT COUNT(*) FROM dbo.AllResidentRequests WHERE Status = 'Approved') AS ApprovedCount,
                    (SELECT COUNT(*) FROM dbo.AllResidentRequests WHERE Status = 'Pending') AS PendingCount,
                    (SELECT COUNT(*) FROM dbo.CertificateRequests) AS TotalCertificates,
                    (SELECT COUNT(*) FROM dbo.EquipmentReservations) AS TotalReservations,
                    (SELECT COUNT(*) FROM dbo.Complaints) AS TotalComplaints";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotalResidents.Text = reader["TotalResidents"].ToString();
                            lblTotalCount.Text = reader["TotalRequests"].ToString();
                            lblApprovedCount.Text = reader["ApprovedCount"].ToString();
                            lblPendingCount.Text = reader["PendingCount"].ToString();
                            lblTotalCert.Text = reader["TotalCertificates"].ToString();
                            lblTotalReserve.Text = reader["TotalReservations"].ToString();
                            lblTotalComplaint.Text = reader["TotalComplaints"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load dashboard statistics: " + ex.Message, "Admin Dashboard");
            }
        }        
        
        // UPDATE CERTIFICATE AND COMPLAINT STATUS
        private void UpdateRequestStatus(string referenceID, string currentStatus, string newStatus)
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

                    UpdateTrackingStatus(
                        connection, transaction,
                        referenceID, currentStatus, newStatus);

                    transaction.Commit();
                }
            }
        }

        // PROCESS EQUIPMENT ACTION
        private void ProcessEquipmentAction(
            string referenceID,
            string currentStatus,
            string selectedAction)
        {
            string newStatus;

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
                throw new Exception("Invalid equipment action.");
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
                    connection.BeginTransaction(
                        IsolationLevel.Serializable))
                {
                    string lockQuery = @"
                SELECT COUNT(*)
                FROM dbo.Equipment
                WITH (TABLOCKX, HOLDLOCK)";

                    using (SqlCommand command =
                        new SqlCommand(
                            lockQuery, connection, transaction))
                    {
                        command.ExecuteScalar();
                    }

                    int reservationID;
                    DateTime borrowingDate;
                    DateTime returnDate;
                    DateTime today = DateTime.Today;

                    string query = @"
                SELECT ReservationID,
                       EventDate,
                       ReturnDate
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

                    // APPROVE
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

                    // RELEASE
                    else if (selectedAction == "Release")
                    {
                        if (today < borrowingDate ||
                            today > returnDate)
                        {
                            throw new Exception(
                                "Equipment can only be released " +
                                "within the reserved dates.");
                        }

                        UpdateEquipmentStock(
                            connection,
                            transaction,
                            reservationID,
                            false);
                    }

                    // RETURN
                    else if (selectedAction == "Return")
                    {
                        UpdateEquipmentStock(
                            connection,
                            transaction,
                            reservationID,
                            true);
                    }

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
                        new SqlCommand(
                            updateQuery, connection, transaction))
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

                    UpdateTrackingStatus(
                        connection,
                        transaction,
                        referenceID,
                        currentStatus,
                        newStatus);

                    transaction.Commit();
                }
            }

            MessageBox.Show(
                "Reservation successfully updated to " + newStatus + ".");
        }

        // GET REQUESTED EQUIPMENT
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
                    "No equipment items found.");
            }

            return equipment;
        }

        // CHECK EQUIPMENT AVAILABILITY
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

                    foreach (DataRow reservation
                        in existingReservations.Rows)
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

                        // OVERDUE BORROWED EQUIPMENT
                        if (status == "Borrowed" &&
                            existingEnd < DateTime.Today)
                        {
                            existingEnd = returnDate.Date;
                        }

                        if (date >= existingStart &&
                            date <= existingEnd)
                        {
                            reservedQuantity +=
                                Convert.ToInt32(
                                    reservation["Quantity"]);
                        }
                    }

                    if (reservedQuantity + requestedQuantity
                        > totalQuantity)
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

        // UPDATE EQUIPMENT INVENTORY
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
                            + equipmentName + ".");
                    }
                }
            }
        }

        // UPDATE REQUEST TRACKING
        private void UpdateTrackingStatus(
            SqlConnection connection,
            SqlTransaction transaction,
            string referenceID,
            string currentStatus,
            string newStatus)
        {
            string query = @"
                UPDATE dbo.AllResidentRequests

                SET Status = @NewStatus,
                    LastUpdated = SYSDATETIME(),
                    IsAcknowledged = CASE
                        WHEN @NewStatus IN ('Released', 'Returned', 'Resolved', 'Rejected')
                            OR (@NewStatus = 'Approved' AND @ReferenceID LIKE 'RSV-%')
                            OR (@NewStatus = 'In Progress' AND @ReferenceID LIKE 'CMP-%')
                        THEN 0
                        ELSE 1
                    END

                WHERE ReferenceID = @ReferenceID
                AND Status = @CurrentStatus
                AND IsArchived = 0";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue(
                    "@ReferenceID", referenceID);

                command.Parameters.AddWithValue(
                    "@CurrentStatus", currentStatus);

                command.Parameters.AddWithValue(
                    "@NewStatus", newStatus);

                if (command.ExecuteNonQuery() != 1)
                {
                    throw new Exception(
                        "Unable to update request tracking.");
                }
            }
        }
    }
}
