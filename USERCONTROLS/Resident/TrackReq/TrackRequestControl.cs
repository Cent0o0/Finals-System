using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using Barangay_E_Service_System.FORMS.Admin;
namespace Barangay_E_Service_System.USERCONTROLS.Resident.TrackReq
{
    public partial class TrackRequestControl : UserControl
    {
        private string residentID;

        public TrackRequestControl()
        {
            InitializeComponent();
            dgvTrackRequests.CellFormatting += GridActionColors.FormatViewButton;

            dgvTrackRequests.AutoGenerateColumns = false;
            lblNoResults.Visible = false;
        }

        public TrackRequestControl(string residentID) : this()
        {
            this.residentID = residentID;

            LoadTrackRequests(residentID);
        }

        // LOAD RESIDENT REQUESTS
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new ResidentHomeContentControl(residentID));
            }
        }

        private void LoadTrackRequests(string residentID)
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    DataTable requestRows = CreateRequestTable();

                    LoadCertificateRequests(
                        connection, residentID, requestRows);

                    LoadComplaintRequests(
                        connection, residentID, requestRows);

                    LoadEquipmentRequests(
                        connection, residentID, requestRows);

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

            requestTable.Columns.Add(
                "ReferenceID", typeof(string));

            requestTable.Columns.Add(
                "RequestType", typeof(string));

            DataColumn dateColumn =
                requestTable.Columns.Add(
                    "DateRequested", typeof(DateTime));

            dateColumn.AllowDBNull = true;

            requestTable.Columns.Add(
                "Status", typeof(string));

            return requestTable;
        }

        // LOAD CERTIFICATE REQUESTS
        private void LoadCertificateRequests(
            SqlConnection connection,
            string residentID,
            DataTable requestTable)
        {
            string query = @"
                SELECT ReferenceID,
                       CertificateType AS RequestType,
                       DateRequested,
                       Status
                FROM dbo.CertificateRequests
                WHERE ResidentID = @ResidentID
                ORDER BY DateRequested DESC";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue(
                    "@ResidentID",
                    Convert.ToInt32(residentID));

                AddRowsToRequestTable(
                    command, requestTable, "");
            }
        }

        // LOAD COMPLAINT REQUESTS
        private void LoadComplaintRequests(
            SqlConnection connection,
            string residentID,
            DataTable requestTable)
        {
            string query = @"
                SELECT ReferenceID,
                       Category,
                       DateSubmitted AS DateRequested,
                       Status
                FROM dbo.Complaints
                WHERE ResidentID = @ResidentID
                ORDER BY DateSubmitted DESC";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue(
                    "@ResidentID",
                    Convert.ToInt32(residentID));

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
            DataTable requestTable)
        {
            string query = @"
                SELECT ReferenceID,
                       EventName,
                       DateRequested,
                       Status
                FROM dbo.EquipmentReservations
                WHERE ResidentID = @ResidentID
                ORDER BY DateRequested DESC";

            using (SqlCommand command =
                new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue(
                    "@ResidentID",
                    Convert.ToInt32(residentID));

                AddRowsToRequestTable(
                    command,
                    requestTable,
                    "Equipment: ");
            }
        }

        // ADD DATABASE ROWS TO REQUEST TABLE
        private void AddRowsToRequestTable(
            SqlCommand command,
            DataTable requestTable,
            string requestTypePrefix)
        {
            using (SqlDataReader reader =
                command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string referenceID =
                        GetReaderText(reader, 0);

                    string requestType =
                        GetReaderText(reader, 1);

                    string status =
                        GetReaderText(reader, 3);

                    DataRow requestRow =
                        requestTable.NewRow();

                    requestRow["ReferenceID"] =
                        referenceID;

                    requestRow["RequestType"] =
                        requestTypePrefix + requestType;

                    if (reader[2] != DBNull.Value)
                    {
                        requestRow["DateRequested"] =
                            Convert.ToDateTime(reader[2]);
                    }
                    else
                    {
                        requestRow["DateRequested"] =
                            DBNull.Value;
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
        private void DisplayTrackRequests(
            DataTable requestTable)
        {
            DataView sortedRequests =
                new DataView(requestTable);

            sortedRequests.Sort = "DateRequested DESC";

            dgvTrackRequests.AutoGenerateColumns = false;

            dgvTrackRequests.DataSource =
                sortedRequests.ToTable();

            lblNoResults.Visible =
                dgvTrackRequests.Rows.Count == 0;

            lblNoResults.BringToFront();
        }

        // SEARCH REQUESTS
        private void txtSearchRequest_TextChanged(
            object sender, EventArgs e)
        {
            if (dgvTrackRequests.DataSource is DataTable dt)
            {
                string search =
                    txtSearchRequest.Text.Trim();

                string filterText = "";

                foreach (char character in search)
                {
                    if (character == '\'')
                    {
                        filterText += "''";
                    }
                    else if (character == '[' ||
                             character == ']' ||
                             character == '%' ||
                             character == '*')
                    {
                        filterText += "[" + character + "]";
                    }
                    else
                    {
                        filterText += character;
                    }
                }

                dt.DefaultView.RowFilter =
                    "ReferenceID LIKE '%" +
                    filterText + "%' OR " +
                    "RequestType LIKE '%" +
                    filterText + "%'";

                lblNoResults.Visible =
                    dt.DefaultView.Count == 0;
            }
        }
        // VIEW REQUEST DETAILS
        private void dgvTrackRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvTrackRequests.Columns[e.ColumnIndex].Name != "btnView")
            {
                return;
            }

            string referenceID = Convert.ToString(
                dgvTrackRequests.Rows[e.RowIndex]
                .Cells["ReferenceID"].Value);

            if (string.IsNullOrEmpty(referenceID))
            {
                return;
            }

            ViewRequest(referenceID);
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

                using (SqlConnection connection =  DatabaseConnection.GetConnection())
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
                using (AdminRequestDetailsForm form = new AdminRequestDetailsForm(referenceID))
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
    }
}
