using System.IO;
using System;
using System.Data;
using System.Drawing;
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
            ConfigureLayout();
            dgvRecentActivities.CellFormatting += GridActionColors.FormatViewButton;
            dgvRecentActivities.CellFormatting += dgvRecentActivities_CellFormatting;
            dgvRecentActivities.EditingControlShowing += dgvRecentActivities_EditingControlShowing;

            dgvRecentActivities.AutoGenerateColumns = false;
            dgvRecentActivities.DataBindingComplete += dgvRecentActivities_DataBindingComplete;

            dgvRecentActivities.CurrentCellDirtyStateChanged += dgvRecentActivities_CurrentCellDirtyStateChanged;

            dgvRecentActivities.CellValueChanged += dgvRecentActivities_CellValueChanged;

            cboRecentStatus.SelectedIndex = 0;
            cboRecentStatus.SelectedIndexChanged += cboRecentStatus_SelectedIndexChanged;

            this.Load += AdminHomeContentControl_Load;
        }
        private void AdminHomeContentControl_Load(object sender, EventArgs e)
        {
            LoadRecentActivities();
            LoadDashboardStatistics();
        }
        private void cboRecentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadRecentActivities();
        }

        private void LoadRecentActivities()
        {
            isLoadingActivities = true;

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT A.ReferenceID, A.RequestType, A.DateSubmitted, A.Status,
                        ER.EventDate AS ReservationStartDate,
                        COALESCE(ER.ReturnDate, ER.EventDate) AS ReservationEndDate,
                        CASE WHEN A.Status = 'Borrowed' AND CAST(ER.ReturnDate AS DATE) < CAST(GETDATE() AS DATE)
                            THEN DATEDIFF(DAY, ER.ReturnDate, GETDATE()) ELSE 0 END AS OverdueDays
                    FROM dbo.AllResidentRequests A
                    LEFT JOIN dbo.EquipmentReservations ER ON A.ReferenceID = ER.ReferenceID
                    WHERE A.IsArchived = 0
                    AND (
                        @StatusFilter IS NULL
                        OR A.Status = @StatusFilter
                        OR (@StatusFilter = 'Completed' AND A.Status IN ('Released', 'Returned', 'Resolved'))
                        OR (@StatusFilter = 'On going' AND A.Status IN ('Approved', 'Ready for Pickup', 'Borrowed', 'In Progress'))
                    )
                    ORDER BY A.DateSubmitted DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.Add("@StatusFilter", SqlDbType.NVarChar, 32).Value =
                            cboRecentStatus.SelectedIndex <= 0 ? (object)DBNull.Value : cboRecentStatus.SelectedItem;

                        DataTable dt = new DataTable();

                        adapter.Fill(dt);

                        dgvRecentActivities.DataSource = dt;
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load activities. Please try again.");
            }
            finally
            {
                isLoadingActivities = false;
            }
        }
        private void dgvRecentActivities_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvRecentActivities.Columns[e.ColumnIndex].Name != "Status")
            {
                return;
            }

            DataRowView row = dgvRecentActivities.Rows[e.RowIndex].DataBoundItem as DataRowView;

            if (row == null)
            {
                return;
            }

            int overdueDays = Convert.ToInt32(row["OverdueDays"]);

            if (overdueDays > 0)
            {
                e.Value = "Overdue (" + overdueDays + "d)";
                e.FormattingApplied = true;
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
            if (dgvRecentActivities.IsCurrentCellDirty && dgvRecentActivities.CurrentCell is DataGridViewComboBoxCell)
            {
                dgvRecentActivities.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvRecentActivities_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgvRecentActivities.CurrentCell?.OwningColumn == cmbAction && e.Control is ComboBox actionList)
            {
                actionList.DrawMode = DrawMode.OwnerDrawFixed;
                actionList.DrawItem -= ActionList_DrawItem;
                actionList.DrawItem += ActionList_DrawItem;
            }
        }

        private void ActionList_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (!(sender is ComboBox actionList) || e.Index < 0 || e.Index >= actionList.Items.Count)
            {
                e.DrawBackground();
                return;
            }

            string action = actionList.GetItemText(actionList.Items[e.Index]);
            Color backgroundColor = GetActionColor(action);
            Color textColor = GetActionTextColor(action);
            using (SolidBrush brush = new SolidBrush(backgroundColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            Rectangle textBounds = Rectangle.Inflate(e.Bounds, -4, 0);
            TextRenderer.DrawText(e.Graphics, action, e.Font ?? actionList.Font, textBounds, textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            e.DrawFocusRectangle();
        }

        private Color GetActionColor(string action)
        {
            switch (action)
            {
                case "Approve":
                case "Resolve":
                    return Color.FromArgb(46, 125, 50);
                case "Reject":
                case "Cancel":
                    return Color.FromArgb(198, 40, 40);
                case "Ready for Pickup":
                    return Color.FromArgb(0, 121, 107);
                case "Release":
                    return Color.FromArgb(21, 101, 192);
                case "Return":
                    return Color.FromArgb(109, 76, 65);
                case "In Progress":
                    return Color.FromArgb(224, 161, 38);
                default:
                    return Color.FromArgb(18, 52, 86);
            }
        }

        private Color GetActionTextColor(string action)
        {
            return action == "In Progress" ? Color.FromArgb(18, 52, 86) : Color.White;
        }

        private string[] GetAvailableActions(string referenceID, string status, DateTime? reservationStartDate, DateTime? reservationEndDate)
        {
            if (referenceID.StartsWith("CRT-"))
            {
                if (status == "Pending")
                    return new string[] { "Approve", "Reject" };

                if (status == "Approved")
                    return new string[] { "Ready for Pickup" };

                if (status == "Ready for Pickup")
                    return new string[] { "Release" };
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                if (status == "Pending")
                    return new string[] { "Approve", "Reject" };

                if (status == "Approved")
                {
                    if (reservationEndDate.HasValue && reservationEndDate.Value.Date < DateTime.Today)
                    {
                        return new string[] { "Cancel" };
                    }

                    if (reservationStartDate?.Date <= DateTime.Today && reservationEndDate?.Date >= DateTime.Today)
                        return new string[] { "Release" };

                    return Array.Empty<string>();
                }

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
                string referenceID = Convert.ToString(row.Cells["ReferenceID"].Value) ?? "";
                string status = Convert.ToString(row.Cells["Status"].Value) ?? "";
                DateTime? reservationStartDate = (row.DataBoundItem as DataRowView)?.Row.Field<DateTime?>("ReservationStartDate");
                DateTime? reservationEndDate = (row.DataBoundItem as DataRowView)?.Row.Field<DateTime?>("ReservationEndDate");
                string[] actions = GetAvailableActions(referenceID, status, reservationStartDate, reservationEndDate);

                if (actions.Length == 1)
                {
                    DataGridViewButtonCell buttonCell = new DataGridViewButtonCell();
                    buttonCell.FlatStyle = cmbAction.FlatStyle;
                    string action = actions[0];
                    Color backgroundColor = GetActionColor(action);
                    Color textColor = GetActionTextColor(action);
                    GridActionColors.SetButtonColors(buttonCell.Style, backgroundColor, textColor);
                    buttonCell.Value = action;

                    row.Cells[cmbAction.Index] = buttonCell;
                }
                else
                {
                    DataGridViewComboBoxCell actionCell = (DataGridViewComboBoxCell)cmbAction.CellTemplate.Clone();
                    row.Cells[cmbAction.Index] = actionCell;

                    actionCell.Value = null;
                    actionCell.Items.Clear();

                    foreach (string action in actions)
                    {
                        actionCell.Items.Add(action);
                    }

                    actionCell.ReadOnly = actions.Length == 0;
                    if (actionCell.ReadOnly)
                    {
                        actionCell.DisplayStyle = DataGridViewComboBoxDisplayStyle.Nothing;
                    }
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

            if (dgvRecentActivities.Columns[e.ColumnIndex].Name == "cmbAction")
            {
                ProcessSelectedAction(dgvRecentActivities.Rows[e.RowIndex]);
            }
        }
        private void ProcessDashboardAction(string referenceID, string currentStatus,
            string selectedAction, DateTime? reservationStartDate, DateTime? reservationEndDate)
        {
            try
            {
                dgvRecentActivities.EndEdit();

                bool validAction = false;

                foreach (string action in GetAvailableActions(referenceID, currentStatus, reservationStartDate, reservationEndDate))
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

                string rejectionReason = "";

                if (selectedAction == "Reject" || selectedAction == "Cancel")
                {
                    using (RejectionReasonForm form = selectedAction == "Cancel"
                        ? RejectionReasonForm.ForCancellation(referenceID)
                        : new RejectionReasonForm(referenceID))
                    {
                        if (form.ShowDialog(this) != DialogResult.OK)
                        {
                            return;
                        }

                        rejectionReason = form.RejectionReason.Trim();
                    }
                }

                // EQUIPMENT RESERVATIONS
                if (referenceID.StartsWith("RSV-"))
                {
                    ProcessEquipmentAction(referenceID, currentStatus, selectedAction, rejectionReason);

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
                else if (selectedAction == "Ready for Pickup")
                {
                    newStatus = "Ready for Pickup";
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

                UpdateRequestStatus(referenceID, currentStatus, newStatus, rejectionReason);

                MessageBox.Show("Request status updated successfully.");
            }
            catch (InvalidDataException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update the request. Refresh the dashboard and try again.");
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
            if (isLoadingActivities || isProcessingAction)
            {
                return;
            }

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvRecentActivities.Rows[e.RowIndex];

            string columnName = dgvRecentActivities.Columns[e.ColumnIndex].Name;
            string referenceID = Convert.ToString(row.Cells["ReferenceID"].Value);

            if (string.IsNullOrEmpty(referenceID))
            {
                return;
            }

            if (columnName == "cmbAction" &&
                row.Cells["cmbAction"] is DataGridViewButtonCell)
            {
                ProcessSelectedAction(row);
            }
            else if (columnName == "btnView")
            {
                using (AdminRequestDetailsForm form = new AdminRequestDetailsForm(referenceID))
                {
                    form.ShowDialog(this);
                }
            }
        }
        // PROCESS SELECTED ACTION
        private void ProcessSelectedAction(DataGridViewRow row)
        {
            string referenceID = Convert.ToString(row.Cells["ReferenceID"].Value);
            string currentStatus = Convert.ToString(row.Cells["Status"].Value);
            string selectedAction = Convert.ToString(row.Cells["cmbAction"].Value);
            DateTime? reservationStartDate = (row.DataBoundItem as DataRowView)?.Row.Field<DateTime?>("ReservationStartDate");
            DateTime? reservationEndDate = (row.DataBoundItem as DataRowView)?.Row.Field<DateTime?>("ReservationEndDate");

            if (string.IsNullOrEmpty(referenceID) ||
                string.IsNullOrEmpty(selectedAction))
            {
                return;
            }

            isProcessingAction = true;

            BeginInvoke(new Action(() =>
            {
                ProcessDashboardAction(referenceID, currentStatus, selectedAction, reservationStartDate, reservationEndDate);
            }));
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
                    (SELECT COUNT(*) FROM dbo.AllResidentRequests
                     WHERE Status IN ('Approved', 'Ready for Pickup', 'Borrowed', 'In Progress')
                     AND IsArchived = 0) AS OngoingCount,
                    (SELECT COUNT(*) FROM dbo.AllResidentRequests
                     WHERE Status = 'Pending' AND IsArchived = 0) AS PendingCount,
                    (SELECT COUNT(*) FROM dbo.CertificateRequests) AS TotalCertificates,
                    (SELECT COUNT(*) FROM dbo.EquipmentReservations) AS TotalReservations,
                    (SELECT COUNT(*) FROM dbo.Complaints) AS TotalComplaints,
                    (SELECT COUNT(*) FROM dbo.EquipmentReservations ER
                     INNER JOIN dbo.AllResidentRequests A ON ER.ReferenceID = A.ReferenceID
                     WHERE A.Status = 'Borrowed' AND A.IsArchived = 0
                     AND CAST(ER.ReturnDate AS DATE) < CAST(GETDATE() AS DATE)) AS OverdueCount";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblTotalResidents.Text = reader["TotalResidents"].ToString();
                            lblTotalCount.Text = reader["TotalRequests"].ToString();
                            lblPendingCount.Text = reader["PendingCount"].ToString();
                            lblApprovedCount.Text = reader["OngoingCount"].ToString();
                            lblTotalCert.Text = reader["TotalCertificates"].ToString();
                            lblTotalReserve.Text = reader["TotalReservations"].ToString();
                            lblTotalComplaint.Text = reader["TotalComplaints"].ToString();
                            lblOverdueCount.Text = reader["OverdueCount"].ToString();
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load dashboard statistics. Please try again.", "Admin Dashboard");
            }
        }

        // UPDATE CERTIFICATE AND COMPLAINT STATUS
        private void UpdateRequestStatus(string referenceID, string currentStatus, string newStatus, string rejectionReason)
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
                throw new InvalidDataException("Invalid request type.");
            }

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    if (referenceID.StartsWith("CRT-") && (newStatus == "Ready for Pickup" || newStatus == "Released"))
                    {
                        string checkQuery = @"SELECT COUNT(*) FROM dbo.CertificateRequests WITH (UPDLOCK, HOLDLOCK)
                            WHERE ReferenceID = @ReferenceID AND PreparedAt IS NOT NULL";

                        using (SqlCommand command = new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);

                            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                            {
                                throw new InvalidDataException("Please generate and print or save the certificate first.");
                            }
                        }
                    }

                    string query = "UPDATE " + tableName + @" SET Status = @NewStatus  WHERE ReferenceID = @ReferenceID  AND Status = @CurrentStatus";

                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@NewStatus", newStatus);

                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        command.Parameters.AddWithValue("@CurrentStatus", currentStatus);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new InvalidDataException("Request status has already changed.");
                        }
                    }

                    UpdateTrackingStatus(connection, transaction, referenceID, currentStatus, newStatus, rejectionReason);
                    transaction.Commit();
                }
            }
        }

        // PROCESS EQUIPMENT ACTION
        private void ProcessEquipmentAction(string referenceID, string currentStatus, string selectedAction, string rejectionReason)
        {
            string newStatus;

            if (selectedAction == "Approve" && currentStatus == "Pending")
            {
                newStatus = "Approved";
            }
            else if (selectedAction == "Reject" && currentStatus == "Pending")
            {
                newStatus = "Rejected";
            }
            else if (selectedAction == "Release" && currentStatus == "Approved")
            {
                newStatus = "Borrowed";
            }
            else if (selectedAction == "Cancel" && currentStatus == "Approved")
            {
                newStatus = "Cancelled";
            }
            else if (selectedAction == "Return" && currentStatus == "Borrowed")
            {
                newStatus = "Returned";
            }
            else
            {
                throw new InvalidDataException("Invalid equipment action.");
            }

            DataTable? returnItems = null;

            if (selectedAction == "Return")
            {
                using (EquipmentReturnForm form = new EquipmentReturnForm(referenceID, LoadBorrowedEquipment(referenceID)))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    returnItems = form.ReturnItems;
                }
            }
            else if (selectedAction != "Reject" && selectedAction != "Cancel" &&
                MessageBox.Show(selectedAction + " reservation " + referenceID + "?",
                "Confirm Equipment Action", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    string lockQuery = @"SELECT COUNT(*) FROM dbo.Equipment WITH (TABLOCKX, HOLDLOCK)";

                    using (SqlCommand command = new SqlCommand(lockQuery, connection, transaction))
                    {
                        command.ExecuteScalar();
                    }

                    int reservationID;
                    DateTime borrowingDate;
                    DateTime returnDate;
                    DateTime today = DateTime.Today;

                    string query = @" SELECT ReservationID,  EventDate,  ReturnDate FROM dbo.EquipmentReservations  WITH (UPDLOCK, HOLDLOCK) WHERE ReferenceID = @ReferenceID AND Status = @CurrentStatus";

                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        command.Parameters.AddWithValue("@CurrentStatus", currentStatus);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidDataException("Reservation status has already changed.");
                            }

                            reservationID = Convert.ToInt32(reader["ReservationID"]);

                            borrowingDate = Convert.ToDateTime(reader["EventDate"]).Date;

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
                            throw new InvalidDataException("The borrowing date has already passed.");
                        }

                        CheckEquipmentApproval(connection, transaction, reservationID, borrowingDate, returnDate);
                    }

                    // RELEASE
                    else if (selectedAction == "Release")
                    {
                        if (today < borrowingDate || today > returnDate)
                        {
                            throw new InvalidDataException("Equipment can only be released " + "within the reserved dates.");
                        }

                        ReleaseEquipmentStock(connection, transaction, reservationID);
                    }

                    // CANCEL EXPIRED RESERVATION
                    else if (selectedAction == "Cancel" && today <= returnDate)
                    {
                        throw new InvalidDataException("Only expired reservations can be cancelled.");
                    }

                    // RETURN
                    else if (returnItems != null)
                    {
                        SaveEquipmentReturn(connection, transaction, reservationID, returnItems);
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

                    using (SqlCommand command = new SqlCommand(updateQuery, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@NewStatus", newStatus);

                        command.Parameters.AddWithValue("@Today", today);

                        command.Parameters.AddWithValue("@ReservationID", reservationID);

                        command.Parameters.AddWithValue("@CurrentStatus", currentStatus);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new InvalidDataException("Unable to update reservation status.");
                        }
                    }

                    UpdateTrackingStatus(connection, transaction, referenceID, currentStatus, newStatus, rejectionReason);
                    transaction.Commit();
                }
            }

            MessageBox.Show("Reservation successfully updated to " + newStatus + ".");
        }

        private DataTable LoadBorrowedEquipment(string referenceID)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                const string query = @"SELECT ReservationID FROM dbo.EquipmentReservations
                                       WHERE ReferenceID = @ReferenceID AND Status = 'Borrowed'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ReferenceID", referenceID);

                    if (command.ExecuteScalar() is not int reservationID)
                    {
                        throw new InvalidOperationException("Only borrowed reservations can be returned.");
                    }

                    return GetReservedEquipment(connection, null, reservationID);
                }
            }
        }

        // GET REQUESTED EQUIPMENT
        private DataTable GetReservedEquipment(SqlConnection connection, SqlTransaction? transaction, int reservationID)
        {
            DataTable equipment = new DataTable();

            string query = @"
        SELECT I.EquipmentID,
               I.Quantity,
               E.EquipmentName,
               E.TotalQuantity - E.DamagedQuantity AS UsableQuantity,
               I.DamagedQuantity,
               I.DamageRemarks

        FROM dbo.EquipmentReservationItems I

        INNER JOIN dbo.Equipment E
        ON I.EquipmentID = E.EquipmentID

        WHERE I.ReservationID = @ReservationID
        ORDER BY E.EquipmentName, I.EquipmentID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ReservationID", reservationID);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(equipment);
                }
            }

            if (equipment.Rows.Count == 0)
            {
                throw new InvalidDataException("No equipment items found.");
            }

            equipment.PrimaryKey = new[] { equipment.Columns["EquipmentID"]! };
            return equipment;
        }

        // CHECK EQUIPMENT AVAILABILITY
        private void CheckEquipmentApproval(SqlConnection connection, SqlTransaction transaction, int reservationID, DateTime borrowingDate, DateTime returnDate)
        {
            if (returnDate < borrowingDate)
            {
                throw new InvalidDataException("Invalid reservation dates.");
            }

            DataTable requestedItems = GetReservedEquipment(connection, transaction, reservationID);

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

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ReservationID", reservationID);

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(existingReservations);
                }
            }

            foreach (DataRow item in requestedItems.Rows)
            {
                int equipmentID = Convert.ToInt32(item["EquipmentID"]);

                int requestedQuantity = Convert.ToInt32(item["Quantity"]);

                int usableQuantity = Convert.ToInt32(item["UsableQuantity"]);

                string equipmentName = item["EquipmentName"].ToString();

                int availableQuantity = EquipmentAvailability.GetAvailableQuantity(existingReservations,
                    equipmentID, usableQuantity, borrowingDate, returnDate, DateTime.Today);
                if (requestedQuantity <= 0 || requestedQuantity > availableQuantity)
                    throw new InvalidDataException("Insufficient available stock for " + equipmentName + ".");

            }
        }

        // DEDUCT EQUIPMENT RELEASED TO THE RESIDENT
        private void ReleaseEquipmentStock(SqlConnection connection, SqlTransaction transaction, int reservationID)
        {
            DataTable equipment = GetReservedEquipment(connection, transaction, reservationID);

            const string query = @"UPDATE dbo.Equipment
                                   SET AvailableQuantity = AvailableQuantity - @Quantity
                                   WHERE EquipmentID = @EquipmentID
                                   AND AvailableQuantity >= @Quantity
                                   AND AvailableQuantity <= TotalQuantity - DamagedQuantity";

            foreach (DataRow item in equipment.Rows)
            {
                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@Quantity", item["Quantity"]);
                    command.Parameters.AddWithValue("@EquipmentID", item["EquipmentID"]);

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("Not enough usable stock to release " + item["EquipmentName"] + ".");
                    }
                }
            }
        }

        private void SaveEquipmentReturn(SqlConnection connection, SqlTransaction transaction,
            int reservationID, DataTable returnItems)
        {
            DataTable borrowedItems = GetReservedEquipment(connection, transaction, reservationID);

            if (borrowedItems.Rows.Count != returnItems.Rows.Count)
            {
                throw new InvalidOperationException("The equipment list has changed. Reopen the return and try again.");
            }

            const string itemQuery = @"UPDATE dbo.EquipmentReservationItems
                                       SET DamagedQuantity = @DamagedQuantity, DamageRemarks = @DamageRemarks
                                       WHERE ReservationID = @ReservationID AND EquipmentID = @EquipmentID
                                       AND Quantity = @BorrowedQuantity";

            const string stockQuery = @"UPDATE dbo.Equipment
                                        SET AvailableQuantity = AvailableQuantity + @GoodQuantity,
                                            DamagedQuantity = DamagedQuantity + @DamagedQuantity
                                        WHERE EquipmentID = @EquipmentID
                                        AND @BorrowedQuantity <= TotalQuantity - AvailableQuantity - DamagedQuantity";

            foreach (DataRow item in borrowedItems.Rows)
            {
                int equipmentID = (int)item["EquipmentID"];
                int borrowed = (int)item["Quantity"];
                DataRow? returned = returnItems.Rows.Find(equipmentID);

                if (returned == null || (int)returned["Quantity"] != borrowed)
                {
                    throw new InvalidOperationException("The equipment list has changed. Reopen the return and try again.");
                }

                int damaged = (int)returned["DamagedQuantity"];
                string remarks = Convert.ToString(returned["DamageRemarks"])?.Trim() ?? "";
                if (damaged < 0 || damaged > borrowed ||
                    (damaged > 0 && (remarks.Length == 0 || remarks.Length > EquipmentReturnForm.MaxRemarksLength)))
                {
                    throw new InvalidOperationException("Invalid damage details for " + item["EquipmentName"] + ".");
                }

                using (SqlCommand command = new SqlCommand(itemQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@ReservationID", reservationID);
                    command.Parameters.AddWithValue("@EquipmentID", equipmentID);
                    command.Parameters.AddWithValue("@BorrowedQuantity", borrowed);
                    command.Parameters.AddWithValue("@DamagedQuantity", damaged);
                    command.Parameters.Add("@DamageRemarks", SqlDbType.NVarChar, EquipmentReturnForm.MaxRemarksLength).Value =
                        damaged > 0 ? remarks : DBNull.Value;

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("Unable to save the return details for " + item["EquipmentName"] + ".");
                    }
                }

                using (SqlCommand command = new SqlCommand(stockQuery, connection, transaction))
                {
                    command.Parameters.AddWithValue("@EquipmentID", equipmentID);
                    command.Parameters.AddWithValue("@BorrowedQuantity", borrowed);
                    command.Parameters.AddWithValue("@GoodQuantity", borrowed - damaged);
                    command.Parameters.AddWithValue("@DamagedQuantity", damaged);

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("Unable to update returned stock for " + item["EquipmentName"] + ".");
                    }
                }
            }
        }

        // UPDATE REQUEST TRACKING
        private void UpdateTrackingStatus(SqlConnection connection, SqlTransaction transaction, string referenceID, string currentStatus, string newStatus, string rejectionReason)
        {
            if ((newStatus == "Rejected" || newStatus == "Cancelled") &&
                (string.IsNullOrWhiteSpace(rejectionReason) || rejectionReason.Length > RejectionReasonForm.MaxReasonLength))
            {
                throw new InvalidDataException("Enter a reason of 1 to 500 characters.");
            }

            string query = @"UPDATE dbo.AllResidentRequests
                SET Status = @NewStatus,
                    RejectionReason = CASE WHEN @NewStatus = 'Rejected' THEN @Reason ELSE NULL END,
                    CancellationReason = CASE WHEN @NewStatus = 'Cancelled' THEN @Reason ELSE CancellationReason END,
                    LastUpdated = SYSDATETIME(),
                    IsAcknowledged = CASE
                        WHEN @NewStatus IN ('Released', 'Returned', 'Resolved', 'Rejected')
                            OR (@NewStatus = 'Ready for Pickup' AND @ReferenceID LIKE 'CRT-%')
                            OR (@NewStatus = 'Approved' AND @ReferenceID LIKE 'RSV-%')
                            OR (@NewStatus = 'In Progress' AND @ReferenceID LIKE 'CMP-%')
                        THEN 0
                        ELSE 1
                    END

                WHERE ReferenceID = @ReferenceID
                AND Status = @CurrentStatus
                AND IsArchived = 0";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ReferenceID", referenceID);

                command.Parameters.AddWithValue("@CurrentStatus", currentStatus);

                command.Parameters.AddWithValue("@NewStatus", newStatus);

                command.Parameters.Add("@Reason", SqlDbType.NVarChar, RejectionReasonForm.MaxReasonLength).Value = rejectionReason;

                if (command.ExecuteNonQuery() != 1)
                {
                    throw new InvalidDataException("Unable to update request tracking.");
                }
            }
        }
        private void ConfigureLayout()
        {
            Panel content = ResponsiveLayout.ScrollContent(this, 810, 577);
            ResponsiveLayout.AddCardRow(content, guna2CustomGradientPanel1, pnlTotalRequests, pnlPending, pnlApproved);
            ResponsiveLayout.AddCardRow(content, guna2CustomGradientPanel2, guna2CustomGradientPanel3, guna2CustomGradientPanel4, pnlOverdue);
        }
    }
}
