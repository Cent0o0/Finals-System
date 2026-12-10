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
            ConfigureLayout();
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
            catch (Exception)
            {
                MessageBox.Show("Unable to load equipment. Please try again.");
            }
        }
        private void btnAddEquipment_Click(object sender, EventArgs e)
        {
            using (AddEquipmentForm form = new AddEquipmentForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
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
                string search = txtSearch.Text.Trim();
                string filterText = string.Concat(search.Select(character => character switch
                {
                    '\'' => "''",
                    '[' or ']' or '%' or '*' => "[" + character + "]",
                    _ => character.ToString()
                }));
                equipmentTable.DefaultView.RowFilter = "EquipmentName LIKE '%" + filterText + "%'";
            }
        }

        private void dgvEquipment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvEquipment.Rows.Count || e.ColumnIndex < 0 || e.ColumnIndex >= dgvEquipment.Columns.Count)
            {
                return;
            }

            DataGridViewRow row = dgvEquipment.Rows[e.RowIndex];
            string column = dgvEquipment.Columns[e.ColumnIndex].Name;

            if (column == "btnEdit")
            {
                if (row.Cells["colEquipmentID"].Value is not int equipmentID || equipmentID <= 0)
                    return;

                using (AddEquipmentForm form = new AddEquipmentForm(equipmentID))
                {
                    if (form.ShowDialog(this) == DialogResult.OK)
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
            if (row.Cells["colEquipmentID"].Value is not int equipmentID || equipmentID <= 0)
                return;

            if (row.Cells["colDamagedQuantity"].Value is not int damagedQuantity || damagedQuantity <= 0)
            {
                MessageBox.Show("This equipment has no damaged units.");
                return;
            }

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
                                AND @Quantity > 0 AND DamagedQuantity = @OriginalDamagedQuantity
                                AND DamagedQuantity >= @Quantity
                                AND AvailableQuantity >= 0
                                AND DamagedQuantity <= TotalQuantity - AvailableQuantity"
                            : @"UPDATE dbo.Equipment
                                SET DamagedQuantity = DamagedQuantity - @Quantity,
                                    TotalQuantity = TotalQuantity - @Quantity
                                WHERE EquipmentID = @EquipmentID
                                AND @Quantity > 0 AND DamagedQuantity = @OriginalDamagedQuantity
                                AND DamagedQuantity >= @Quantity
                                AND AvailableQuantity >= 0
                                AND DamagedQuantity <= TotalQuantity - AvailableQuantity";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@EquipmentID", equipmentID);
                            command.Parameters.AddWithValue("@Quantity", form.Quantity);
                            command.Parameters.AddWithValue("@OriginalDamagedQuantity", damagedQuantity);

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
                catch (Exception)
                {
                    MessageBox.Show("Unable to update damaged stock. Please try again.");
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
        private void ConfigureLayout()
        {
            ResponsiveLayout.ScrollContent(this, 605, 400);
        }
    }
}
