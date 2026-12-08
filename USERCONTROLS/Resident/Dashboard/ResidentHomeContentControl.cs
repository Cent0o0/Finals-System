using Barangay_E_Service_System.FORMS.Admin;
using Barangay_E_Service_System.FORMS;
using Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentHomeContentControl : UserControl
    {
        private string residentID;
        public ResidentHomeContentControl()
        {
            InitializeComponent();
            dgvRecentRequests.CellFormatting += GridActionColors.FormatViewButton;

            dgvRecentRequests.DataBindingComplete += dgvRecentRequests_DataBindingComplete;
        }

        public ResidentHomeContentControl(string residentID) : this()
        {

            this.residentID = residentID;
            LoadResidentRequests(residentID);
        }
        private void dgvRecentRequests_DataBindingComplete( object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvRecentRequests.Rows)
            {
                string status = Convert.ToString(
                    row.Cells["colStatus"].Value);

                if (status == "Pending")
                {
                    ConfigureRequestAction(row.Cells["btnEdit"], "Edit", Color.FromArgb(21, 101, 192));
                    ConfigureRequestAction(row.Cells["btnCancel"], "Cancel", Color.FromArgb(198, 40, 40));
                }
                else
                {
                    ConfigureRequestAction(row.Cells["btnEdit"], "", Color.Empty);
                    ConfigureRequestAction(row.Cells["btnCancel"], "", Color.Empty);
                }
            }
        }

        private void ConfigureRequestAction(DataGridViewCell cell, string text, Color backgroundColor)
        {
            Color textColor = backgroundColor.IsEmpty ? Color.Empty : Color.White;
            GridActionColors.SetButtonColors(cell.Style, backgroundColor, textColor);
            cell.Value = text;
        }

        private void LoadResidentRequests(string residentID)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string reservationTableName = FindEquipmentReservationTable(connection);
                    LoadRequestCounts(connection, residentID, reservationTableName);

                    DataTable requestRows = CreateRequestTable();
                    LoadCertificateRequests(connection, residentID, requestRows);
                    LoadComplaintRequests(connection, residentID, requestRows);

                    if (reservationTableName.Length > 0)
                    {
                        LoadEquipmentRequests(connection, residentID, requestRows, reservationTableName);
                    }

                    DisplayRecentRequests(requestRows);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your dashboard requests: " + ex.Message, "Resident Dashboard");
            }
        }

        private void LoadRequestCounts(SqlConnection connection, string residentID, string reservationTableName)
        {
            string equipmentQuery = "";

            if (reservationTableName.Length > 0)
            {
                string safeTableName = "dbo.[" + reservationTableName.Replace("]", "]]") + "]";
                equipmentQuery = " UNION ALL SELECT Status FROM " + safeTableName + " WHERE ResidentID = @ResidentID";
            }

            string query = @"SELECT COUNT(*) AS TotalCount,
                COUNT(CASE WHEN Status = 'Pending' THEN 1 END) AS PendingCount,
                COUNT(CASE WHEN Status IN ('Approved', 'Ready for Pickup', 'Borrowed', 'In Progress') THEN 1 END) AS OngoingCount,
                COUNT(CASE WHEN Status IN ('Released', 'Returned', 'Resolved') THEN 1 END) AS CompletedCount
                FROM (SELECT Status FROM dbo.CertificateRequests WHERE ResidentID = @ResidentID
                      UNION ALL SELECT Status FROM dbo.Complaints WHERE ResidentID = @ResidentID" + equipmentQuery + ") AS ResidentRequests";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        lblTotalCount.Text = reader["TotalCount"].ToString();
                        lblPendingCount.Text = reader["PendingCount"].ToString();
                        lblApprovedCount.Text = reader["OngoingCount"].ToString();
                        lblCompletedCount.Text = reader["CompletedCount"].ToString();
                    }
                }
            }
        }

        private DataTable CreateRequestTable()
        {
            DataTable requestTable = new DataTable();
            requestTable.Columns.Add("ReferenceID", typeof(string));
            requestTable.Columns.Add("RequestType", typeof(string));

            DataColumn requestedDateColumn = requestTable.Columns.Add("DateRequested", typeof(DateTime));
            requestedDateColumn.AllowDBNull = true;

            requestTable.Columns.Add("Status", typeof(string));

            return requestTable;
        }

        private void LoadCertificateRequests(SqlConnection connection, string residentID, DataTable requestTable)
        {
            string query = @"SELECT ReferenceID, CertificateType AS RequestType, DateRequested, Status
                             FROM dbo.CertificateRequests
                             WHERE ResidentID = @ResidentID
                             ORDER BY DateRequested DESC, RequestID DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);
                AddRowsToRequestTable(command, requestTable, "");
            }
        }

        private void LoadComplaintRequests(SqlConnection connection, string residentID, DataTable requestTable)
        {
            string query = @"SELECT ReferenceID, Category, DateSubmitted AS DateRequested, Status
                             FROM dbo.Complaints
                             WHERE ResidentID = @ResidentID
                             ORDER BY DateSubmitted DESC, ComplaintID DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);
                AddRowsToRequestTable(command, requestTable, "Complaint: ");
            }
        }

        private void LoadEquipmentRequests(SqlConnection connection, string residentID, DataTable requestTable, string tableName)
        {
            string requestDateColumn = FindEquipmentRequestDateColumn(connection, tableName);
            string safeTableName = "dbo.[" + tableName.Replace("]", "]]") + "]";
            string query;

            if (requestDateColumn.Length > 0)
            {
                string safeDateColumn = "[" + requestDateColumn.Replace("]", "]]") + "]";
                query = "SELECT ReferenceID, EventName, " + safeDateColumn + " AS DateRequested, Status FROM " + safeTableName + " WHERE ResidentID = @ResidentID ORDER BY " + safeDateColumn + " DESC";
            }
            else
            {
                query = "SELECT ReferenceID, EventName, CAST(NULL AS datetime2) AS DateRequested, Status FROM " + safeTableName + " WHERE ResidentID = @ResidentID";
            }

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);
                AddRowsToRequestTable(command, requestTable, "Equipment: ");
            }
        }

        private string FindEquipmentReservationTable(SqlConnection connection)
        {
            string query = @"SELECT TOP (1) TABLE_NAME
                             FROM INFORMATION_SCHEMA.TABLES
                             WHERE TABLE_SCHEMA = 'dbo'
                               AND TABLE_NAME IN ('EquipmentReservation', 'EquipmentReservations')
                             ORDER BY CASE TABLE_NAME
                                 WHEN 'EquipmentReservation' THEN 0
                                 WHEN 'EquipmentReservations' THEN 1
                                 ELSE 2
                             END";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return "";
                }

                return (string)result;
            }
        }

        private string FindEquipmentRequestDateColumn(SqlConnection connection, string tableName)
        {
            string query = @"SELECT TOP (1) COLUMN_NAME
                             FROM INFORMATION_SCHEMA.COLUMNS
                             WHERE TABLE_SCHEMA = 'dbo'
                               AND TABLE_NAME = @TableName
                               AND COLUMN_NAME IN ('DateRequested', 'DateSubmitted', 'CreatedAt', 'CreatedDate', 'RequestDate', 'RequestedAt', 'SubmittedAt')
                               AND DATA_TYPE IN ('date', 'datetime', 'datetime2', 'smalldatetime', 'datetimeoffset')
                             ORDER BY CASE COLUMN_NAME
                                 WHEN 'DateRequested' THEN 0
                                 WHEN 'DateSubmitted' THEN 1
                                 WHEN 'CreatedAt' THEN 2
                                 WHEN 'CreatedDate' THEN 3
                                 WHEN 'RequestDate' THEN 4
                                 WHEN 'RequestedAt' THEN 5
                                 WHEN 'SubmittedAt' THEN 6
                                 ELSE 7
                             END";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@TableName", tableName);
                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return "";
                }

                string columnName = (string)result;

                if (columnName == null)
                {
                    return "";
                }

                return columnName;
            }
        }

        private void AddRowsToRequestTable(SqlCommand command, DataTable requestTable, string requestTypePrefix)
        {
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string referenceID = GetReaderText(reader, 0);
                    string requestType = GetReaderText(reader, 1);
                    DateTime requestedDate = DateTime.MinValue;
                    bool hasRequestedDate = reader[2] != DBNull.Value;

                    if (hasRequestedDate)
                    {
                        requestedDate = Convert.ToDateTime(reader.GetValue(2));
                    }

                    string status = GetReaderText(reader, 3);

                    DataRow requestRow = requestTable.NewRow();
                    requestRow["ReferenceID"] = referenceID;
                    requestRow["RequestType"] = requestTypePrefix + requestType;
                    requestRow["DateRequested"] = hasRequestedDate ? (object)requestedDate : DBNull.Value;
                    requestRow["Status"] = status;

                    requestTable.Rows.Add(requestRow);
                }
            }
        }

        private string GetReaderText(SqlDataReader reader, int columnIndex)
        {
            object value = reader.GetValue(columnIndex);

            if (value == null || value == DBNull.Value)
            {
                return "";
            }

            return value.ToString();
        }
        private void DisplayRecentRequests(DataTable requestTable)
        {
            DataView sortedRequests = new DataView(requestTable);

            sortedRequests.RowFilter = "Status IN ('Pending', 'Approved', 'Ready for Pickup', 'Borrowed', 'In Progress')";

            sortedRequests.Sort = "DateRequested DESC";

            dgvRecentRequests.AutoGenerateColumns = false;
            dgvRecentRequests.DataSource = sortedRequests.ToTable();
        }
        private void dgvRecentRequests_CellContentClick(
     object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string columnName =
                dgvRecentRequests.Columns[e.ColumnIndex].Name;

            string referenceID = Convert.ToString(
                dgvRecentRequests.Rows[e.RowIndex]
                .Cells["ReferenceID"].Value);

            string status = Convert.ToString(
                dgvRecentRequests.Rows[e.RowIndex]
                .Cells["colStatus"].Value);

            if (string.IsNullOrEmpty(referenceID))
            {
                return;
            }

            if (columnName == "btnView")
            {
                ViewRequest(referenceID);
                return;
            }

            if (columnName != "btnEdit" &&
                columnName != "btnCancel")
            {
                return;
            }

            if (status != "Pending")
            {
                MessageBox.Show(
                    "Only pending requests can be edited or cancelled.");
                return;
            }

            if (columnName == "btnEdit")
            {
                EditRequest(referenceID);
            }
            else if (columnName == "btnCancel")
            {
                CancelRequest(referenceID);
            }
        }



        private void EditRequest(string referenceID)
        {
            if (referenceID.StartsWith("CRT-"))
            {
                try
                {
                    string certificateType = "";

                    using (SqlConnection connection = DatabaseConnection.GetConnection())
                    {
                        connection.Open();

                        string query = @"SELECT CertificateType
                                 FROM dbo.CertificateRequests
                                 WHERE ReferenceID = @ReferenceID
                                 AND ResidentID = @ResidentID
                                 AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);
                            command.Parameters.AddWithValue("@ResidentID", residentID);

                            certificateType = Convert.ToString(command.ExecuteScalar());
                        }
                    }

                    MainForm mainForm = FindForm() as MainForm;

                    if (mainForm != null)
                    {
                        if (certificateType == "Barangay Clearance")
                        {
                            mainForm.ShowResidentDashboardContent(
                                new BarangayClearanceControl(
                                    Convert.ToInt32(residentID), referenceID));
                        }
                        else if (certificateType == "Certificate of Residency")
                        {
                            mainForm.ShowResidentDashboardContent(
                                new CertificateOfResidencyControl(
                                    Convert.ToInt32(residentID), referenceID));
                        }
                        else if (certificateType == "Certificate of Indigency")
                        {
                            mainForm.ShowResidentDashboardContent(
                                new CertificateOfIndigencyControl(
                                    Convert.ToInt32(residentID), referenceID));
                        }
                        else if (certificateType == "Certificate of Good Moral Character")
                        {
                            mainForm.ShowResidentDashboardContent(
                                new CertificateOfGoodMoralCharacterControl(
                                    Convert.ToInt32(residentID), referenceID));
                        }
                        else if (certificateType == "Barangay Business Clearance")
                        {
                            mainForm.ShowResidentDashboardContent(
                                new CertificateForBusinessControl(
                                    Convert.ToInt32(residentID), referenceID));
                        }
                        else if (certificateType == "Certificate of First-Time Job Seeker")
                        {
                            mainForm.ShowResidentDashboardContent(
                                new CertificateOfFirstTimeJobSeekerControl(
                                    Convert.ToInt32(residentID), referenceID));
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to edit request: " + ex.Message);
                }
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                MainForm mainForm = FindForm() as MainForm;

                if (mainForm != null)
                {
                    mainForm.ShowResidentDashboardContent(
                        new ResidentReservationControl(residentID, referenceID));
                }
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                MainForm mainForm = FindForm() as MainForm;

                if (mainForm != null)
                {
                    mainForm.ShowResidentDashboardContent(
                        new ResidentComplaintControl(residentID, referenceID));
                }
            }
        }

        private void CancelRequest(string referenceID)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to cancel this request?",
                "Cancel Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query;

                    if (referenceID.StartsWith("CRT-"))
                    {
                        query = @"UPDATE dbo.CertificateRequests
                          SET Status = 'Cancelled'
                          WHERE ReferenceID = @ReferenceID
                          AND ResidentID = @ResidentID
                          AND Status = 'Pending'";
                    }
                    else if (referenceID.StartsWith("RSV-"))
                    {
                        query = @"UPDATE dbo.EquipmentReservations
                          SET Status = 'Cancelled'
                          WHERE ReferenceID = @ReferenceID
                          AND ResidentID = @ResidentID
                          AND Status = 'Pending'";
                    }
                    else if (referenceID.StartsWith("CMP-"))
                    {
                        query = @"UPDATE dbo.Complaints
                          SET Status = 'Cancelled'
                          WHERE ReferenceID = @ReferenceID
                          AND ResidentID = @ResidentID
                          AND Status = 'Pending'";
                    }
                    else
                    {
                        MessageBox.Show("Unknown request type.");
                        return;
                    }

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);
                            command.Parameters.AddWithValue("@ResidentID", residentID);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show("Only pending requests can be cancelled.");
                                return;
                            }
                        }

                        string trackingQuery = @"UPDATE dbo.AllResidentRequests
                                         SET Status = 'Cancelled'
                                         WHERE ReferenceID = @ReferenceID
                                         AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(trackingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show("Unable to update request tracking.");
                                return;
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Request cancelled successfully.");

                LoadResidentRequests(residentID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to cancel request: " + ex.Message);
            }
        }
        private void ViewRequest(string referenceID)
        {
            try
            {
                string tableName;

                if (referenceID.StartsWith("CRT-"))
                {
                    tableName = "dbo.CertificateRequests";
                }
                else if (referenceID.StartsWith("RSV-"))
                {
                    tableName = "dbo.EquipmentReservations";
                }
                else if (referenceID.StartsWith("CMP-"))
                {
                    tableName = "dbo.Complaints";
                }
                else
                {
                    return;
                }

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM " + tableName + @"
                WHERE ReferenceID = @ReferenceID
                AND ResidentID = @ResidentID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        command.Parameters.AddWithValue(
                            "@ResidentID", residentID);

                        if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                        {
                            MessageBox.Show("Request not found.");
                            return;
                        }
                    }
                }

                using (AdminRequestDetailsForm form =
                    new AdminRequestDetailsForm(referenceID))
                {
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to view request: " + ex.Message);
            }
        }
        private void ShowRequestStatusUpdates()
        {
            try
            {
                DataTable updates = new DataTable();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT ReferenceID,
                       RequestType,
                       Status,
                       LastUpdated,
                       RejectionReason

                FROM dbo.AllResidentRequests

                WHERE IsAcknowledged = 0
                AND LastUpdated IS NOT NULL
                AND (
                    Status IN ('Released', 'Returned', 'Resolved', 'Rejected')
                    OR (Status = 'Ready for Pickup' AND ReferenceID LIKE 'CRT-%')
                    OR (Status = 'Approved' AND ReferenceID LIKE 'RSV-%')
                    OR (Status = 'In Progress' AND ReferenceID LIKE 'CMP-%')
                )

                AND ReferenceID IN
                (
                    SELECT ReferenceID
                    FROM dbo.CertificateRequests
                    WHERE ResidentID = @ResidentID

                    UNION

                    SELECT ReferenceID
                    FROM dbo.EquipmentReservations
                    WHERE ResidentID = @ResidentID

                    UNION

                    SELECT ReferenceID
                    FROM dbo.Complaints
                    WHERE ResidentID = @ResidentID
                )

                ORDER BY LastUpdated DESC";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ResidentID", Convert.ToInt32(residentID));

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(updates);
                        }
                    }
                }

                foreach (DataRow row in updates.Rows)
                {
                    string referenceID =
                        row["ReferenceID"].ToString();

                    string requestType =
                        row["RequestType"].ToString();

                    string status =
                        row["Status"].ToString();
                    string rejectionReason = row["RejectionReason"].ToString() ?? "";

                    DateTime lastUpdated =
                        Convert.ToDateTime(row["LastUpdated"]);

                    using (RequestStatusPopupForm form =
                        new RequestStatusPopupForm(
                            referenceID, requestType, status, rejectionReason))
                    {
                        if (form.ShowDialog(this) == DialogResult.OK)
                        {
                            AcknowledgeRequestUpdate(
                                referenceID, status, lastUpdated);
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load request status updates: " +
                    ex.Message);
            }
        }
        private void AcknowledgeRequestUpdate(string referenceID,string status,DateTime lastUpdated)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE dbo.AllResidentRequests

            SET IsAcknowledged = 1

            WHERE ReferenceID = @ReferenceID
            AND Status = @Status
            AND LastUpdated = @LastUpdated
            AND IsAcknowledged = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@ReferenceID", referenceID);

                    command.Parameters.AddWithValue(
                        "@Status", status);

                    command.Parameters.Add(
                        "@LastUpdated", SqlDbType.DateTime2).Value =
                        lastUpdated;

                    command.ExecuteNonQuery();
                }
            }
        }
        private void ResidentHomeContentControl_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(residentID))
            {
                BeginInvoke(new Action(() =>
                {
                    if (!IsDisposed)
                    {
                        ShowRequestStatusUpdates();
                    }
                }));
            }
        }
    }
}
