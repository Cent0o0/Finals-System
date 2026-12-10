using System.Windows.Forms;
using System.Data;
using Microsoft.Data.SqlClient;
using Barangay_E_Service_System.DATA;
using System;
using Barangay_E_Service_System.FORMS.Admin;
namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    public partial class ResidentManagementControl : UserControl
    {
        public ResidentManagementControl()
        {
            InitializeComponent();
            ConfigureLayout();
            dgvResidents.CellFormatting += GridActionColors.FormatViewButton;
            LoadResidents();
        }

        // LOAD RESIDENT RECORDS
        private void LoadResidents(string searchTerm = "")
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                        SELECT r.ResidentID,
                               r.FullName,
                               u.LoginIdentifier AS Email,
                               r.ContactNumber,
                               r.Address,
                               r.CreatedAt AS RegistrationDate,
                               CASE
                                   WHEN u.IsActive = 1 THEN 'Active'
                                   ELSE 'Inactive'
                               END AS AccountStatus
                        FROM dbo.Residents AS r
                        INNER JOIN dbo.Users AS u
                            ON u.UserID = r.UserID
                        WHERE (
                            CAST(r.ResidentID AS VARCHAR(50)) LIKE @SearchTerm
                            OR r.FullName LIKE @SearchTerm
                            OR u.LoginIdentifier LIKE @SearchTerm
                            OR r.ContactNumber LIKE @SearchTerm
                            OR r.Address LIKE @SearchTerm
                        )
                        ORDER BY r.CreatedAt DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable residentTable = new DataTable();
                            adapter.Fill(residentTable);

                            dgvResidents.AutoGenerateColumns = false;
                            dgvResidents.DataSource = residentTable;

                            lblNoResults.Visible = residentTable.Rows.Count == 0;
                            lblNoResults.BringToFront();
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load resident records. Please try again.");
            }
        }

        private void dgvResidents_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvResidents.Columns[e.ColumnIndex].Name == "btnView")
            {
                if (e.RowIndex >= dgvResidents.Rows.Count ||
                    dgvResidents.Rows[e.RowIndex].Cells["ResidentID"].Value is not int residentID || residentID <= 0)
                    return;

                using (AdminResidentDetailsForm form = new AdminResidentDetailsForm(residentID))
                {
                    form.ShowDialog(this);
                }

                LoadResidents(txtSearchResident.Text.Trim());
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadResidents(txtSearchResident.Text.Trim());
        }

        private void txtSearchResident_TextChanged(object sender, EventArgs e)
        {
            LoadResidents(txtSearchResident.Text.Trim());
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
            ResponsiveLayout.ScrollContent(this, 615, 415);
            ResponsiveLayout.CenterEmptyState(dgvResidents, lblNoResults);
        }
    }
}
