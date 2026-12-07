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

            string pattern =
                @"^[a-zA-Z0-9]+(\.[a-zA-Z0-9]+)*@gmail\.com$";

            if (!Regex.IsMatch(identifier, pattern, RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Please enter a valid Gmail address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int userID;
                    int residentID = 0;
                    string loginIdentifier;
                    string role;
                    string fullName = "";
                    string deactivatedBy;
                    bool isActive;

                    string query = @"
                SELECT U.UserID,
                       U.LoginIdentifier,
                       U.PasswordHash,
                       U.Role,
                       R.ResidentID,
                       R.FullName,
                       U.IsActive,
                       U.DeactivatedBy
                FROM dbo.Users U
                LEFT JOIN dbo.Residents R
                ON R.UserID = U.UserID
                WHERE U.LoginIdentifier = @LoginIdentifier";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@LoginIdentifier", identifier);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read() ||
                                reader["PasswordHash"].ToString() != password)
                            {
                                MessageBox.Show("Incorrect sign-in details.");
                                return;
                            }

                            userID = Convert.ToInt32(reader["UserID"]);
                            loginIdentifier = reader["LoginIdentifier"].ToString();
                            role = reader["Role"].ToString();
                            isActive = Convert.ToBoolean(reader["IsActive"]);
                            deactivatedBy = reader["DeactivatedBy"].ToString();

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

                    // ADMIN LOGIN
                    if (role == "admin")
                    {
                        if (!isActive)
                        {
                            MessageBox.Show("This account is inactive.");
                            return;
                        }

                        UserSession.SetSession(
                            userID, null, loginIdentifier,
                            "Administrator", UserRole.Admin);

                        main.ShowAdminDashboardControl();
                        return;
                    }

                    // VALIDATE RESIDENT
                    if (role != "resident" || residentID == 0)
                    {
                        MessageBox.Show("Invalid account.");
                        return;
                    }

                    // CHECK DEACTIVATED ACCOUNT
                    if (!isActive)
                    {
                        if (deactivatedBy != "Resident")
                        {
                            MessageBox.Show(
                                "Your account has been deactivated. " +
                                "Please contact the barangay administrator.",
                                "Account Inactive",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        DialogResult confirmation = MessageBox.Show(
                            "Your account is currently deactivated.\n\n" +
                            "Are you sure you want to reactivate your account?",
                            "Reactivate Account",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button2);

                        if (confirmation != DialogResult.Yes)
                        {
                            return;
                        }

                        string reactivateQuery = @"
                    UPDATE dbo.Users
                    SET IsActive = 1,
                        DeactivatedBy = NULL
                    WHERE UserID = @UserID
                    AND Role = 'resident'
                    AND IsActive = 0
                    AND DeactivatedBy = 'Resident'";

                        using (SqlCommand command =
                            new SqlCommand(reactivateQuery, connection))
                        {
                            command.Parameters.AddWithValue(
                                "@UserID", userID);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                MessageBox.Show(
                                    "Unable to reactivate your account. " +
                                    "Please try again.");
                                return;
                            }
                        }

                        MessageBox.Show("Your account has been successfully reactivated.",
                            "Account Reactivated",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    // RESIDENT LOGIN
                    UserSession.SetSession(
                        userID, residentID, loginIdentifier,
                        fullName, UserRole.Resident);

                    main.ShowResidentDashboardControl();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to log in. " + ex.Message);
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
    }
}
