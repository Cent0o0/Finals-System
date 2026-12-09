
using System;
using System.Windows.Forms;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class AddEquipmentForm : Form
    {
        private int equipmentID = 0;
        private int originalTotalQuantity;

        public AddEquipmentForm()
        {
            InitializeComponent();
        }

        public AddEquipmentForm(int equipmentID) : this()
        {
            this.equipmentID = equipmentID;

            Text = "Edit Equipment";
            lblTitle.Text = "Edit Equipment";
            btnSave.Text = "Save Changes";
            nudTotalQuantity.Minimum = 0;

            LoadEquipmentDetails();
        }

        private void LoadEquipmentDetails()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT EquipmentName, TotalQuantity
                                     FROM dbo.Equipment
                                     WHERE EquipmentID = @EquipmentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EquipmentID", equipmentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtEquipmentName.Text = reader["EquipmentName"].ToString();

                                originalTotalQuantity = Convert.ToInt32(reader["TotalQuantity"]);
                                nudTotalQuantity.Value = originalTotalQuantity;
                            }
                            else
                            {
                                btnSave.Enabled = false;
                                MessageBox.Show("Equipment not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                btnSave.Enabled = false;
                MessageBox.Show("Unable to load equipment: " + ex.Message);
            }
        }

        private void UpdateEquipment()
        {
            string equipmentName = txtEquipmentName.Text.Trim();
            int totalQuantity = Convert.ToInt32(nudTotalQuantity.Value);

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string checkQuery = @"SELECT COUNT(*)
                                          FROM dbo.Equipment
                                          WHERE EquipmentName = @EquipmentName
                                          AND EquipmentID != @EquipmentID";

                    using (SqlCommand command = new SqlCommand(checkQuery, connection))
                    {
                        command.Parameters.AddWithValue("@EquipmentName", equipmentName);
                        command.Parameters.AddWithValue("@EquipmentID", equipmentID);

                        int count = Convert.ToInt32(command.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Equipment name already exists.");
                            return;
                        }
                    }

                    string query = @"UPDATE dbo.Equipment
                                     SET EquipmentName = @EquipmentName,
                                         AvailableQuantity = AvailableQuantity
                                             + (@TotalQuantity - TotalQuantity),
                                         TotalQuantity = @TotalQuantity
                                     WHERE EquipmentID = @EquipmentID
                                     AND TotalQuantity = @OriginalTotalQuantity
                                     AND @TotalQuantity >= DamagedQuantity
                                     AND AvailableQuantity
                                         + (@TotalQuantity - TotalQuantity) >= 0
                                     AND
                                     (
                                         @TotalQuantity >= TotalQuantity
                                         OR NOT EXISTS
                                         (
                                             SELECT 1
                                             FROM dbo.EquipmentReservationItems AS i
                                             INNER JOIN dbo.EquipmentReservations AS r
                                             ON i.ReservationID = r.ReservationID
                                             WHERE i.EquipmentID = @EquipmentID
                                             AND r.Status IN ('Approved', 'Borrowed')
                                         )
                                     )";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EquipmentName", equipmentName);
                        command.Parameters.AddWithValue("@TotalQuantity", totalQuantity);
                        command.Parameters.AddWithValue("@OriginalTotalQuantity", originalTotalQuantity);
                        command.Parameters.AddWithValue("@EquipmentID", equipmentID);

                        if (command.ExecuteNonQuery() != 1)
                        {
                            MessageBox.Show("Cannot update equipment quantity. Stock may have changed, or the quantity is below damaged or reserved stock.");
                            return;
                        }
                    }
                }

                MessageBox.Show("Equipment updated successfully.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update equipment: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string equipmentName = txtEquipmentName.Text.Trim();
            int totalQuantity = Convert.ToInt32(nudTotalQuantity.Value);

            if (string.IsNullOrWhiteSpace(equipmentName))
            {
                MessageBox.Show("Please enter the equipment name.");
                txtEquipmentName.Focus();
                return;
            }

            if (equipmentID == 0 && totalQuantity <= 0)
            {
                MessageBox.Show("Quantity must be greater than zero.");
                return;
            }

            if (equipmentID != 0)
            {
                UpdateEquipment();
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string checkQuery = @"SELECT COUNT(*)
                                          FROM dbo.Equipment
                                          WHERE EquipmentName = @EquipmentName";

                    using (SqlCommand command = new SqlCommand(checkQuery, connection))
                    {
                        command.Parameters.AddWithValue("@EquipmentName", equipmentName);

                        int count = Convert.ToInt32(command.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Equipment already exists.");
                            return;
                        }
                    }

                    string query = @"INSERT INTO dbo.Equipment
                                    (EquipmentName, TotalQuantity,
                                     AvailableQuantity)
                                    VALUES
                                    (@EquipmentName, @TotalQuantity,
                                     @AvailableQuantity)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EquipmentName", equipmentName);
                        command.Parameters.AddWithValue("@TotalQuantity", totalQuantity);
                        command.Parameters.AddWithValue("@AvailableQuantity", totalQuantity);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Equipment added successfully.");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to add equipment: " + ex.Message);
            }
        }
    }
}
