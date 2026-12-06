
using System;
using System.Data;
using System.Windows.Forms;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.TrackReq
{
    public partial class TrackRequestControl : UserControl
    {
        private string residentID;

        public TrackRequestControl()
        {
            InitializeComponent();
        }

        public TrackRequestControl(string residentID) : this()
        {
            this.residentID = residentID;
            LoadTrackRequests(residentID);
        }

        // LOAD RESIDENT REQUESTS
        private void LoadTrackRequests(string residentID)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string reservationTableName =
                        FindEquipmentReservationTable(connection);

                    DataTable requestRows = CreateRequestTable();

                    LoadCertificateRequests(connection, residentID, requestRows);
                    LoadComplaintRequests(connection, residentID, requestRows);

                    if (reservationTableName.Length > 0)
                    {
                        LoadEquipmentRequests(
                            connection,
                            residentID,
                            requestRows,
                            reservationTableName);
                    }

                    DisplayTrackRequests(requestRows);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your requests: " + ex.Message,
                    "Track Request");
            }
        }

        // CREATE REQUEST TABLE
        private DataTable CreateRequestTable()
        {
            DataTable requestTable = new DataTable();

            requestTable.Columns.Add("ReferenceID", typeof(string));
            requestTable.Columns.Add("RequestType", typeof(string));

            DataColumn dateColumn =
                requestTable.Columns.Add("DateRequested", typeof(DateTime));

            dateColumn.AllowDBNull = true;

            requestTable.Columns.Add("Status", typeof(string));

            return requestTable;
        }

        // LOAD CERTIFICATE REQUESTS
        private void LoadCertificateRequests(SqlConnection connection, string residentID, DataTable requestTable)
        {
            string query = @"
                SELECT ReferenceID, CertificateType AS RequestType,
                       DateRequested, Status
                FROM dbo.CertificateRequests
                WHERE ResidentID = @ResidentID
                ORDER BY DateRequested DESC, RequestID DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);

                AddRowsToRequestTable(command, requestTable, "");
            }
        }

        // LOAD COMPLAINT REQUESTS
        private void LoadComplaintRequests(
            SqlConnection connection,
            string residentID,
            DataTable requestTable)
        {
            string query = @"
                SELECT ReferenceID, Category,
                       DateSubmitted AS DateRequested, Status
                FROM dbo.Complaints
                WHERE ResidentID = @ResidentID
                ORDER BY DateSubmitted DESC, ComplaintID DESC";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);

                AddRowsToRequestTable(
                    command,
                    requestTable,
                    "Complaint: ");
            }
        }

        // LOAD EQUIPMENT REQUESTS
        private void LoadEquipmentRequests(
            SqlConnection connection,
            string residentID,
            DataTable requestTable,
            string tableName)
        {
            string requestDateColumn =
                FindEquipmentRequestDateColumn(connection, tableName);

            string safeTableName =
                "dbo.[" + tableName.Replace("]", "]]") + "]";

            string query;

            if (requestDateColumn.Length > 0)
            {
                string safeDateColumn =
                    "[" + requestDateColumn.Replace("]", "]]") + "]";

                query = "SELECT ReferenceID, EventName, " +
                        safeDateColumn + " AS DateRequested, Status " +
                        "FROM " + safeTableName +
                        " WHERE ResidentID = @ResidentID " +
                        "ORDER BY " + safeDateColumn + " DESC";
            }
            else
            {
                query = "SELECT ReferenceID, EventName, " +
                        "CAST(NULL AS datetime2) AS DateRequested, Status " +
                        "FROM " + safeTableName +
                        " WHERE ResidentID = @ResidentID";
            }

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ResidentID", residentID);

                AddRowsToRequestTable(
                    command,
                    requestTable,
                    "Equipment: ");
            }
        }

        // FIND EQUIPMENT RESERVATION TABLE
        private string FindEquipmentReservationTable(
            SqlConnection connection)
        {
            string query = @"
                SELECT TOP (1) TABLE_NAME
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_SCHEMA = 'dbo'
                  AND TABLE_NAME IN
                  ('EquipmentReservation', 'EquipmentReservations')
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

                return result.ToString();
            }
        }

        // FIND EQUIPMENT REQUEST DATE COLUMN
        private string FindEquipmentRequestDateColumn(
            SqlConnection connection,
            string tableName)
        {
            string query = @"
                SELECT TOP (1) COLUMN_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = 'dbo'
                  AND TABLE_NAME = @TableName
                  AND COLUMN_NAME IN
                  ('DateRequested', 'DateSubmitted', 'CreatedAt',
                   'CreatedDate', 'RequestDate', 'RequestedAt', 'SubmittedAt')
                  AND DATA_TYPE IN
                  ('date', 'datetime', 'datetime2',
                   'smalldatetime', 'datetimeoffset')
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

                return result.ToString();
            }
        }

        // ADD DATABASE ROWS TO REQUEST TABLE
        private void AddRowsToRequestTable(
            SqlCommand command,
            DataTable requestTable,
            string requestTypePrefix)
        {
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string referenceID = GetReaderText(reader, 0);
                    string requestType = GetReaderText(reader, 1);

                    bool hasRequestedDate = reader[2] != DBNull.Value;

                    DateTime requestedDate = DateTime.MinValue;

                    if (hasRequestedDate)
                    {
                        requestedDate =
                            Convert.ToDateTime(reader.GetValue(2));
                    }

                    string status = GetReaderText(reader, 3);

                    DataRow requestRow = requestTable.NewRow();

                    requestRow["ReferenceID"] = referenceID;
                    requestRow["RequestType"] =
                        requestTypePrefix + requestType;

                    if (hasRequestedDate)
                    {
                        requestRow["DateRequested"] = requestedDate;
                    }
                    else
                    {
                        requestRow["DateRequested"] = DBNull.Value;
                    }

                    requestRow["Status"] = status;

                    requestTable.Rows.Add(requestRow);
                }
            }
        }

        // READ DATABASE TEXT
        private string GetReaderText(
            SqlDataReader reader,
            int columnIndex)
        {
            object value = reader.GetValue(columnIndex);

            if (value == DBNull.Value)
            {
                return "";
            }

            return value.ToString();
        }

        // DISPLAY REQUESTS IN DATAGRIDVIEW
        private void DisplayTrackRequests(DataTable requestTable)
        {
            DataView sortedRequests = new DataView(requestTable);

            sortedRequests.Sort = "DateRequested DESC";

            dgvTrackRequests.DataSource = sortedRequests.ToTable();

            foreach (DataGridViewRow row in dgvTrackRequests.Rows)
            {
                string referenceID = row.Cells["ReferenceID"].Value?.ToString();
                string status = row.Cells["colStatus"].Value?.ToString();

                row.Cells["btnCancel"].Value =
                    referenceID != null &&
                    (referenceID.StartsWith("RSV-") || referenceID.StartsWith("CMP-")) &&
                    status == "Pending"
                        ? "Cancel"
                        : "";
            }
        }

        private void CancelRequest(string referenceID)
        {
            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to cancel request " + referenceID + "?",
                "Cancel Request",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string requestQuery;

                            if (referenceID.StartsWith("RSV-"))
                            {
                                requestQuery = @"
                                    UPDATE dbo.EquipmentReservations
                                    SET Status = 'Cancelled'
                                    WHERE ReferenceID = @ReferenceID
                                      AND ResidentID = @ResidentID
                                      AND Status = 'Pending'";
                            }
                            else if (referenceID.StartsWith("CMP-"))
                            {
                                requestQuery = @"
                                    UPDATE dbo.Complaints
                                    SET Status = 'Cancelled'
                                    WHERE ReferenceID = @ReferenceID
                                      AND ResidentID = @ResidentID
                                      AND Status = 'Pending'";
                            }
                            else
                            {
                                throw new InvalidOperationException(
                                    "This type of request cannot be cancelled here.");
                            }

                            using (SqlCommand command = new SqlCommand(requestQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ReferenceID", referenceID);
                                command.Parameters.AddWithValue("@ResidentID", residentID);

                                if (command.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException(
                                        "Only a pending request can be cancelled.");
                            }

                            string trackingQuery = @"
                                UPDATE dbo.AllResidentRequests
                                SET Status = 'Cancelled'
                                WHERE ReferenceID = @ReferenceID
                                  AND Status = 'Pending'";

                            using (SqlCommand command = new SqlCommand(trackingQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ReferenceID", referenceID);

                                if (command.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException(
                                        "The tracking status could not be updated.");
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show(
                    "Request " + referenceID + " has been cancelled.",
                    "Request Cancelled",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTrackRequests(residentID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to cancel the request: " + ex.Message,
                    "Cancel Request",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                LoadTrackRequests(residentID);
            }
        }

        // SEARCH REQUESTS
        private void txtSearchRequest_TextChanged(
            object sender,
            EventArgs e)
        {
            if (dgvTrackRequests.DataSource is DataTable dt)
            {
                string search = txtSearchRequest.Text.Trim()
                    .Replace("'", "''");

                dt.DefaultView.RowFilter =
                    "ReferenceID LIKE '%" + search + "%' OR " +
                    "RequestType LIKE '%" + search + "%'";
            }
        }



        private void dgvTrackRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName = dgvTrackRequests.Columns[e.ColumnIndex].Name;

            DataRowView selectedRow =
                (DataRowView)dgvTrackRequests.Rows[e.RowIndex].DataBoundItem;

            string referenceID = selectedRow["ReferenceID"].ToString();

            if (string.IsNullOrEmpty(referenceID))
                return;

            // EDIT BUTTON
            if (columnName == "btnEdit")
            {
                string status = selectedRow["Status"].ToString();

                if (status == "Pending")
                {
                    EditRequest(referenceID);
                }
                else
                {
                    MessageBox.Show(
                        "You can only edit requests that are still pending.",
                        "Edit Request");
                }

                return;
            }

            if (columnName == "btnCancel")
            {
                string status = selectedRow["Status"].ToString();

                if ((referenceID.StartsWith("RSV-") || referenceID.StartsWith("CMP-")) &&
                    status == "Pending")
                {
                    CancelRequest(referenceID);
                }

                return;
            }

            // VIEW BUTTON
            if (columnName != "btnView")
                return;

            string query;

            if (referenceID.StartsWith("CRT-"))
            {
                query = @"
            SELECT ReferenceID, CertificateType, Purpose,
                   DateRequested, AdditionalRemarks, Status
            FROM dbo.CertificateRequests
            WHERE ReferenceID = @ReferenceID
            AND ResidentID = @ResidentID";
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                query = @"
            SELECT ReferenceID, Category, IncidentLocation,
                   Description, IncidentDate, DateSubmitted, Status
            FROM dbo.Complaints
            WHERE ReferenceID = @ReferenceID
            AND ResidentID = @ResidentID";
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                query = @"
            SELECT ER.ReferenceID, E.EquipmentName, ER.Quantity,
                   ER.EventName, ER.EventDate, ER.ReturnDate, ER.ActualReturnDate,
                   ER.Purpose, ER.DateRequested, ER.Status
            FROM dbo.EquipmentReservations ER
            INNER JOIN dbo.Equipment E ON ER.EquipmentID = E.EquipmentID
            WHERE ER.ReferenceID = @ReferenceID
            AND ER.ResidentID = @ResidentID";
            }
            else
            {
                MessageBox.Show("Unknown request type.");
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string details = "";

                                for (int i = 0; i < reader.FieldCount; i++)
                                {
                                    string value = reader.IsDBNull(i)
                                        ? "N/A"
                                        : reader[i].ToString();

                                    if (!reader.IsDBNull(i) && reader[i] is DateTime)
                                    {
                                        value = Convert.ToDateTime(reader[i])
                                            .ToString("dd/MM/yyyy");
                                    }

                                    details += reader.GetName(i) + ": " +
                                               value + Environment.NewLine;
                                }

                                MessageBox.Show(details,"My Request Details - " + referenceID, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Request details not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load request details: " + ex.Message,
                    "My Request Details");
            }
        }

        private void EditRequest(string referenceID)
        {
            if (referenceID.StartsWith("CRT-"))
            {
                try
                {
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

                            string certificateType = command.ExecuteScalar()?.ToString();

                            if (certificateType == "Barangay Clearance")
                            {
                                Barangay_E_Service_System.MainForm mainForm =
                                    FindForm() as Barangay_E_Service_System.MainForm;

                                if (mainForm != null)
                                {
                                    mainForm.ShowResidentDashboardContent(
                                        new Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests.BarangayClearanceControl(
                                            residentID, referenceID));
                                }
                            }
                            else
                            {
                                MessageBox.Show("This certificate type is not connected to editing yet.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to open the request for editing: " + ex.Message);
                }
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                MessageBox.Show("Complaint editing will be connected next.");
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                MessageBox.Show("Equipment reservation editing will be connected next.");
            }
        }
    }
}
