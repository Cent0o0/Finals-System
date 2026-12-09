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

            dgvAllActivities.CellContentClick += dgvAllActivities_CellContentClick;

            txtSearchActivities.TextChanged += txtSearchActivities_TextChanged;

            LoadAllActivities();
        }

        // LOAD ALL ACTIVITIES
        private void LoadAllActivities(string searchTerm = "")
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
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

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                        command.Parameters.AddWithValue("@IsArchived", chkShowArchived.Checked);

                        command.Parameters.AddWithValue("@Filter", currentFilter);

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }

                        dgvAllActivities.DataSource = dt;

                        ConfigureArchiveButtons();

                        lblNoActivitiesFound.Visible = dt.Rows.Count == 0;

                        lblNoActivitiesFound.BringToFront();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load activities: " + ex.Message);
            }
        }

        private void ConfigureArchiveButtons()
        {
            foreach (DataGridViewRow row in dgvAllActivities.Rows)
            {
                string status = Convert.ToString(row.Cells["Status"].Value);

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
        private void txtSearchActivities_TextChanged(object sender, EventArgs e)
        {
            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // SHOW ARCHIVED ACTIVITIES
        private void chkShowArchived_CheckedChanged(object sender, EventArgs e)
        {
            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // VIEW AND ARCHIVE BUTTONS
        private void dgvAllActivities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            string columnName = dgvAllActivities.Columns[e.ColumnIndex].Name;

            DataGridViewRow row = dgvAllActivities.Rows[e.RowIndex];

            string referenceID = Convert.ToString(row.Cells["ReferenceID"].Value);
            string status = Convert.ToString(row.Cells["Status"].Value);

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
                    MessageBox.Show("Only completed requests can be archived.");
                    return;
                }

                ArchiveRequest(referenceID);
            }
        }

        // VIEW REQUEST DETAILS
        private void LoadActivityDetails(string referenceID)
        {
            using (AdminRequestDetailsForm form = new AdminRequestDetailsForm(referenceID))
            {
                form.ShowDialog(this);
            }
        }

        // ARCHIVE OR RESTORE REQUEST
        private void ArchiveRequest(string referenceID)
        {
            bool archive = !chkShowArchived.Checked;

            string action = archive ? "Archive" : "Restore";

            DialogResult confirmation = MessageBox.Show(action + " request " + referenceID + "?","Confirm " + action,  MessageBoxButtons.YesNo,MessageBoxIcon.Question);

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

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception("Unable to change archive status.");
                        }
                    }
                }

                MessageBox.Show( archive  ? "Request archived successfully."  : "Request restored successfully.");

                LoadAllActivities(txtSearchActivities.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to " + action.ToLower() + " request: " + ex.Message);
            }
        }

        // ALL FILTER
        private void btnAll_Click_1(object sender, EventArgs e)
        {
            currentFilter = "All";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // CERTIFICATE FILTER
        private void btnCertificate_Click_1(object sender, EventArgs e)
        {
            currentFilter = "Certificate";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // EQUIPMENT FILTER
        private void btnEquipment_Click_1(object sender, EventArgs e)
        {
            currentFilter = "Equipment";

            LoadAllActivities(txtSearchActivities.Text.Trim());
        }

        // COMPLAINT FILTER
        private void btnComplaint_Click_1(object sender, EventArgs e)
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
