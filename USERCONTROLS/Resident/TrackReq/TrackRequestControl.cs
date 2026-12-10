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
            ConfigureLayout();
            dgvTrackRequests.CellFormatting += GridActionColors.FormatViewButton;

            dgvTrackRequests.AutoGenerateColumns = false;
            lblNoResults.Visible = false;
        }

        public TrackRequestControl(string residentID) : this()
        {
            this.residentID = residentID;

            LoadTrackRequests(residentID);
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new ResidentHomeContentControl(residentID));
            }
        }

        // LOAD RESIDENT REQUESTS
        private void LoadTrackRequests(string residentID)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT R.ReferenceID, R.RequestType, R.DateRequested, R.Status,
                               CASE WHEN R.Status = 'Cancelled' THEN A.CancellationReason END AS CancellationReason
                        FROM
                        (
                            SELECT ReferenceID,
                                   CertificateType AS RequestType,
                                   DateRequested,
                                   Status
                            FROM dbo.CertificateRequests
                            WHERE ResidentID = @ResidentID

                            UNION ALL

                            SELECT ReferenceID,
                                   'Complaint: ' + ISNULL(Category, ''),
                                   DateSubmitted AS DateRequested,
                                   Status
                            FROM dbo.Complaints
                            WHERE ResidentID = @ResidentID

                            UNION ALL

                            SELECT ReferenceID,
                                   'Equipment: ' + ISNULL(EventName, ''),
                                   DateRequested,
                                   Status
                            FROM dbo.EquipmentReservations
                            WHERE ResidentID = @ResidentID
                        ) R
                        LEFT JOIN dbo.AllResidentRequests A ON R.ReferenceID = A.ReferenceID
                        ORDER BY R.DateRequested DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ResidentID",
                            Convert.ToInt32(residentID));

                        DataTable requestTable = new DataTable();

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(requestTable);
                        }

                        DisplayTrackRequests(requestTable);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load your requests. Please try again.",
                    "Track Request");
            }
        }

        // DISPLAY REQUESTS IN DATAGRIDVIEW
        private void DisplayTrackRequests(DataTable requestTable)
        {
            DataView sortedRequests = new DataView(requestTable);

            sortedRequests.Sort = "DateRequested DESC";

            dgvTrackRequests.AutoGenerateColumns = false;

            dgvTrackRequests.DataSource = sortedRequests.ToTable();

            lblNoResults.Visible = dgvTrackRequests.Rows.Count == 0;

            lblNoResults.BringToFront();
        }

        // SEARCH REQUESTS
        private void txtSearchRequest_TextChanged(object sender, EventArgs e)
        {
            if (dgvTrackRequests.DataSource is DataTable dt)
            {
                string search = txtSearchRequest.Text.Trim();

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

                lblNoResults.Visible = dt.DefaultView.Count == 0;
            }
        }
        // VIEW REQUEST DETAILS
        private void dgvTrackRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvTrackRequests.Rows.Count ||
                e.ColumnIndex < 0 || e.ColumnIndex >= dgvTrackRequests.Columns.Count)
            {
                return;
            }

            if (dgvTrackRequests.Columns[e.ColumnIndex].Name != "btnView")
            {
                return;
            }

            string? referenceID = Convert.ToString(dgvTrackRequests.Rows[e.RowIndex].Cells["ReferenceID"].Value);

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

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = "SELECT COUNT(*) FROM " + tableName + @"
                WHERE ReferenceID = @ReferenceID
                AND ResidentID = @ResidentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        command.Parameters.AddWithValue("@ResidentID", residentID);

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
            catch (Exception)
            {
                MessageBox.Show("Unable to view request. Please try again.");
            }
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.ScrollContent(this, 605, 395);
            ResponsiveLayout.CenterEmptyState(dgvTrackRequests, lblNoResults);
        }
    }
}
