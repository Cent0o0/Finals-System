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
                                    AvailableQuantity,
                                    DamagedQuantity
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

                equipmentTable.DefaultView.RowFilter = "EquipmentName LIKE '%" + search + "%'";
            }
        }

        private void dgvEquipment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dgvEquipment.Rows[e.RowIndex];
            string column = dgvEquipment.Columns[e.ColumnIndex].Name;

            if (column == "btnEdit")
            {
                int equipmentID = Convert.ToInt32(row.Cells["colEquipmentID"].Value);

                using (AddEquipmentForm form = new AddEquipmentForm(equipmentID))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    {
                        LoadEquipment();
                    }
                }
            }
            else if (column == "btnManageDamage")
            {
                ManageDamagedEquipment(row);
            }
        }

        private void ManageDamagedEquipment(DataGridViewRow row)
        {
            int damagedQuantity = Convert.ToInt32(row.Cells["colDamagedQuantity"].Value);

            if (damagedQuantity == 0)
            {
                MessageBox.Show("This equipment has no damaged units.");
                return;
            }

            int equipmentID = Convert.ToInt32(row.Cells["colEquipmentID"].Value);
            string equipmentName = Convert.ToString(row.Cells["colEquipmentName"].Value) ?? "";

            using (ManageDamagedEquipmentForm form = new ManageDamagedEquipmentForm(equipmentName, damagedQuantity))
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    using (SqlConnection connection = DatabaseConnection.GetConnection())
                    {
                        connection.Open();

                        string query = form.IsRepair
                            ? @"UPDATE dbo.Equipment
                                SET DamagedQuantity = DamagedQuantity - @Quantity,
                                    AvailableQuantity = AvailableQuantity + @Quantity
                                WHERE EquipmentID = @EquipmentID
                                AND @Quantity > 0 AND DamagedQuantity >= @Quantity"
                            : @"UPDATE dbo.Equipment
                                SET DamagedQuantity = DamagedQuantity - @Quantity,
                                    TotalQuantity = TotalQuantity - @Quantity
                                WHERE EquipmentID = @EquipmentID
                                AND @Quantity > 0 AND DamagedQuantity >= @Quantity";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@EquipmentID", equipmentID);
                            command.Parameters.AddWithValue("@Quantity", form.Quantity);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                MessageBox.Show("The damaged stock has changed. Review the updated quantity and try again.");
                                LoadEquipment();
                                return;
                            }
                        }
                    }

                    LoadEquipment();
                    MessageBox.Show(form.IsRepair ? "Equipment marked as repaired." : "Damaged units permanently removed from stock.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to update damaged stock: " + ex.Message);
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
