using Barangay_E_Service_System.FORMS.Admin;
using System.Windows.Forms;
using System.Data;
using Microsoft.Data.SqlClient;
using Barangay_E_Service_System.DATA;

namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    public partial class EquipmentInventoryManagementControl : UserControl
    {
        private DataTable equipmentTable = new DataTable();
        public EquipmentInventoryManagementControl()
        {
            InitializeComponent();
            LoadEquipment();
        }
        private void LoadEquipment()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT EquipmentID,
                                    EquipmentName,
                                    TotalQuantity,
                                    AvailableQuantity
                             FROM dbo.Equipment
                             ORDER BY EquipmentName";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        equipmentTable = new DataTable();

                        adapter.Fill(equipmentTable);

                        dgvEquipment.AutoGenerateColumns = false;
                        dgvEquipment.DataSource = equipmentTable;

                        SearchEquipment();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load equipment: " + ex.Message);
            }
        }
        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            using (AddEquipmentForm form = new AddEquipmentForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadEquipment();
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchEquipment();
        }
        private void SearchEquipment()
        {
            if (equipmentTable.Columns.Contains("EquipmentName"))
            {
                string search = txtSearch.Text.Trim().Replace("'", "''");

                equipmentTable.DefaultView.RowFilter =
                    "EquipmentName LIKE '%" + search + "%'";
            }
        }

        private void dgvEquipment_CellContentClick(
    object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (dgvEquipment.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int equipmentID = Convert.ToInt32(
                    dgvEquipment.Rows[e.RowIndex]
                    .Cells["colEquipmentID"].Value);

                using (AddEquipmentForm form = new AddEquipmentForm(equipmentID))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadEquipment();
                    }
                }
            }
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
