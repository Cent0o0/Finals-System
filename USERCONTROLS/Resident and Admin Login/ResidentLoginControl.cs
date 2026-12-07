using Barangay_E_Service_System;
using System.Text.RegularExpressions;
using Barangay_E_Service_System.DATA;
using Barangay_E_Service_System.DATA.Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentLoginControl : UserControl
    {
        public ResidentLoginControl()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '●';
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string identifier = txtEmail.Text.Trim();
            string password = txtPassword.Text;


            if (string.IsNullOrWhiteSpace(identifier) ||
        string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter your email and password.");
                return;
            }

            string pattern = @"^[a-zA-Z0-9]+(\.[a-zA-Z0-9]+)*@gmail\.com$";

            if (!Regex.IsMatch(identifier, pattern, RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Please enter a valid Gmail address.", "Invalid Email",MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT u.UserID, u.LoginIdentifier, u.PasswordHash, u.Role, r.ResidentID, r.FullName FROM dbo.Users AS u
                LEFT JOIN dbo.Residents AS r ON r.UserID = u.UserID
                WHERE u.LoginIdentifier = @LoginIdentifier
                AND u.IsActive = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LoginIdentifier", identifier);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read() && reader.GetString(2) == password)
                            {
                                int userID = reader.GetInt32(0);
                                string loginIdentifier = reader.GetString(1);
                                string role = reader.GetString(3);

                                MainForm main = (MainForm)this.FindForm();

                                if (role == "admin")
                                {
                                    UserSession.SetSession(userID, null,
                                        loginIdentifier, "Administrator", UserRole.Admin);

                                    main.ShowAdminDashboardControl();
                                }
                                else if (role == "resident" && !reader.IsDBNull(4))
                                {
                                    UserSession.SetSession(userID,
                                        reader.GetInt32(4), loginIdentifier,
                                        reader.GetString(5), UserRole.Resident);

                                    main.ShowResidentDashboardControl();
                                }
                                else
                                {
                                    MessageBox.Show("Invalid account.");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Incorrect sign-in details.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to log in. " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.FindForm();
            main.ShowResidentLoginControl();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {

            MainForm main = (MainForm)this.FindForm();
            main.ShowResidentRegisterControl();
        }

        private void btnForgot_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.FindForm();
            main.ShowResidentForgotPasswordControl();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked == true)
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '●';
            }
        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
