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
            string email = txtEmail.Text.Trim();
            string contactNumber = txtContactNumber.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(contactNumber))
            {
                MessageBox.Show("Enter your email and contact number.", "Missing Information");
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    const string query = @"SELECT r.ResidentID FROM dbo.Residents AS r
                        JOIN dbo.Users AS u ON u.UserID = r.UserID
                        WHERE u.LoginIdentifier = @Email AND r.ContactNumber = @ContactNumber
                        AND u.Role = 'resident' AND u.IsActive = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);
                        command.Parameters.AddWithValue("@ContactNumber", contactNumber);

                        object residentIDValue = command.ExecuteScalar();
                        if (residentIDValue == null || residentIDValue == DBNull.Value)
                        {
                            MessageBox.Show("The email or contact number does not match our records.", "Account Not Found");
                            return;
                        }

                        string residentID = Convert.ToInt32(residentIDValue).ToString();
                        MainForm main = (MainForm)this.FindForm();
                        main.ShowResidentChangePasswordControl(residentID);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not verify your account. " + ex.Message, "Password Recovery");
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.FindForm();
            main.ShowResidentLoginControl();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
