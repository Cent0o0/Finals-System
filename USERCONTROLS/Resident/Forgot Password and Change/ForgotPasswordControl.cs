using Barangay_E_Service_System;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ForgotPasswordControl : UserControl
    {
        public ForgotPasswordControl()
        {
            InitializeComponent();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            string identifier = txtEmailOrContactNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(identifier))
            {
                MessageBox.Show("Enter your registered email or contact number.");
                return;
            }

            try
            {
                string residentID = "";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT r.ResidentID
                        FROM dbo.Residents AS r
                        INNER JOIN dbo.Users AS u
                            ON u.UserID = r.UserID
                        WHERE (u.LoginIdentifier = @Identifier
                            OR r.ContactNumber = @Identifier)
                        AND u.Role = 'Resident'
                        AND u.IsActive = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Identifier", identifier);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("No matching account found.");
                                return;
                            }

                            residentID = reader["ResidentID"].ToString();

                            if (reader.Read())
                            {
                                MessageBox.Show("Multiple accounts matched. Please use your registered email.");
                                return;
                            }
                        }
                    }
                }

                MainForm main = FindForm() as MainForm;

                if (main != null)
                {
                    main.ShowResidentChangePasswordControl(residentID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to find your account: " + ex.Message);
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            MainForm main = FindForm() as MainForm;

            if (main != null)
            {
                main.ShowResidentLoginControl();
            }
        }
    }
}