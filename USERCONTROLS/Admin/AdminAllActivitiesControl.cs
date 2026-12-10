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
        private bool showArchived;

        public AdminAllActivitiesControl()
        {
            InitializeComponent();
            ConfigureLayout();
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
        private void LoadAllActivities(string searchTerm = "", bool? archiveView = null)
        {
            bool requestedArchiveView = archiveView ?? showArchived;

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

                        command.Parameters.AddWithValue("@IsArchived", requestedArchiveView);

                        command.Parameters.AddWithValue("@Filter", currentFilter);

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt);
                        }

                        DisplayActivities(dt, requestedArchiveView);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load activities. Please try again.");
            }
        }

        private void DisplayActivities(DataTable activities, bool archived)
        {
            showArchived = archived;
            btnShowArchived.Text = showArchived ? "Show Active" : "Show Archived";
            btnArchive.Visible = !showArchived;
            dgvAllActivities.DataSource = activities;

            if (!showArchived)
            {
                ConfigureArchiveButtons();
            }

            lblNoActivitiesFound.Visible = activities.Rows.Count == 0;
            lblNoActivitiesFound.BringToFront();
        }

        private void ConfigureArchiveButtons()
        {
            foreach (DataGridViewRow row in dgvAllActivities.Rows)
            {
                string status = Convert.ToString(row.Cells["Status"].Value) ?? "";
                row.Cells["btnArchive"].Value = CanArchive(status) ? "Archive" : "";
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

        private void btnShowArchived_Click(object? sender, EventArgs e)
        {
            LoadAllActivities(txtSearchActivities.Text.Trim(), !showArchived);
        }

        // VIEW AND ARCHIVE BUTTONS
        private void dgvAllActivities_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvAllActivities.Rows.Count ||
                e.ColumnIndex < 0 || e.ColumnIndex >= dgvAllActivities.Columns.Count)
            {
                return;
            }

            string columnName = dgvAllActivities.Columns[e.ColumnIndex].Name;

            DataGridViewRow row = dgvAllActivities.Rows[e.RowIndex];

            string referenceID = Convert.ToString(row.Cells["ReferenceID"].Value);
            string status = Convert.ToString(row.Cells["Status"].Value) ?? "";

            if (string.IsNullOrEmpty(referenceID))
            {
                return;
            }

            if (columnName == "btnView")
            {
                LoadActivityDetails(referenceID);
            }
            else if (columnName == "btnArchive" && !showArchived)
            {
                if (!CanArchive(status))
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

        // ARCHIVE REQUEST
        private void ArchiveRequest(string referenceID)
        {
            DialogResult confirmation = MessageBox.Show(this, "Archive request " + referenceID + "?",
                "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    const string query = @"
                        UPDATE dbo.AllResidentRequests
                        SET IsArchived = 1
                        WHERE ReferenceID = @ReferenceID
                        AND IsArchived = 0
                        AND Status IN ('Released', 'Returned', 'Resolved', 'Rejected', 'Cancelled')";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            throw new Exception("The request is already archived or cannot be archived.");
                        }
                    }
                }

                MessageBox.Show("Request archived successfully.");

                LoadAllActivities(txtSearchActivities.Text.Trim());
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to archive request. Please try again.");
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
        private void ConfigureLayout()
        {
            Panel content = ResponsiveLayout.ScrollContent(this, 745, 410);
            ResponsiveLayout.AddActivityFilters(content, btnAll, btnCertificate, btnEquipment, btnComplaint, btnShowArchived);
            ResponsiveLayout.CenterEmptyState(dgvAllActivities, lblNoActivitiesFound);
        }
    }
}
