using Barangay_E_Service_System;
using Barangay_E_Service_System.DATA;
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
            ConfigureLayout();
            txtPassword.PasswordChar = '●';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!btnLogin.Enabled)
                return;

            btnLogin.Enabled = false;
            try
            {
                LogIn();
            }
            finally
            {
                if (!IsDisposed)
                    btnLogin.Enabled = true;
            }
        }

        private void LogIn()
        {
            string identifier = txtEmail.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter your email or username and password.");
                return;
            }

            if (identifier.Length > InputValidation.AccountTextLimit || password.Length > InputValidation.AccountTextLimit)
            {
                MessageBox.Show("The sign-in details are too long.");
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int userID;
                    int residentID = 0;
                    string loginIdentifier;
                    string role;
                    string fullName = "";
                    bool isActive;

                    string query = @"SELECT U.UserID, U.LoginIdentifier, U.PasswordHash, U.Role, R.ResidentID, R.FullName, U.IsActive
                        FROM dbo.Users U LEFT JOIN dbo.Residents R ON R.UserID = U.UserID WHERE U.LoginIdentifier = @LoginIdentifier";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@LoginIdentifier", identifier);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read() || reader["PasswordHash"].ToString() != password)
                            {
                                MessageBox.Show("Incorrect sign-in details.");
                                return;
                            }

                            userID = Convert.ToInt32(reader["UserID"]);
                            loginIdentifier = reader["LoginIdentifier"].ToString();
                            role = reader["Role"].ToString();
                            isActive = Convert.ToBoolean(reader["IsActive"]);

                            if (reader["ResidentID"] != DBNull.Value)
                            {
                                residentID = Convert.ToInt32(reader["ResidentID"]);
                                fullName = reader["FullName"].ToString();
                            }
                        }
                    }

                    MainForm main = FindForm() as MainForm;

                    if (main == null)
                    {
                        return;
                    }

                    // Admin login
                    if (role == "admin")
                    {
                        if (!isActive)
                        {
                            MessageBox.Show("This account is inactive.");
                            return;
                        }

                        UserSession.SetSession(userID, null, loginIdentifier, "Administrator", UserRole.Admin);
                        main.ShowAdminDashboardControl();
                        return;
                    }

                    // Validate resident account
                    if (role != "resident" || residentID == 0)
                    {
                        MessageBox.Show("Invalid account.");
                        return;
                    }

                    // Refuse sign-in for inactive accounts
                    if (!isActive)
                    {
                        MessageBox.Show("Your account has been deactivated. Please contact the barangay administrator.","Account Inactive", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return;
                    }

                    // Resident login
                    UserSession.SetSession(userID, residentID, loginIdentifier, fullName, UserRole.Resident);
                    main.ShowResidentDashboardControl();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to log in. Please try again.");
            }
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
        private void ConfigureLayout()
        {
            ResponsiveLayout.CenterCard(this, guna2CustomGradientPanel2, new Size(550, 600));
        }
    }
}
