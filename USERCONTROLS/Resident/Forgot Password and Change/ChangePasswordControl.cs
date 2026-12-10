using Barangay_E_Service_System;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ChangePasswordControl : UserControl
    {
        private string residentID = "";

        public ChangePasswordControl(string residentID)
        {
            InitializeComponent();
            ConfigureLayout();
            this.residentID = residentID;
        }
        private void btnSavePassword_Click(object sender, EventArgs e)
        {
            if (!btnSavePassword.Enabled)
                return;

            btnSavePassword.Enabled = false;
            try
            {
                SaveNewPassword();
            }
            finally
            {
                if (!IsDisposed)
                    btnSavePassword.Enabled = true;
            }
        }

        private void SaveNewPassword()
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            string? passwordError = InputValidation.PasswordError(newPassword, confirmPassword);
            if (passwordError != null)
            {
                MessageBox.Show(passwordError, "Invalid Password");
                txtNewPassword.Focus();
                return;
            }

            if (!int.TryParse(residentID, out int accountResidentID) || accountResidentID <= 0)
            {
                MessageBox.Show("Please start password recovery again.");
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    const string query = @"
                        UPDATE u
                        SET PasswordHash = @PasswordHash
                        FROM dbo.Users AS u
                        INNER JOIN dbo.Residents AS r
                            ON r.UserID = u.UserID
                        WHERE r.ResidentID = @ResidentID
                        AND u.Role = 'resident'
                        AND u.IsActive = 1
                        AND u.PasswordHash NOT LIKE 'pbkdf2-sha256$%'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PasswordHash", newPassword);
                        command.Parameters.AddWithValue("@ResidentID", accountResidentID);
                        int updatedAccounts = command.ExecuteNonQuery();

                        if (updatedAccounts != 1)
                        {
                            MessageBox.Show(
                                "The account could not be found. Please start password recovery again.",
                                "Password Reset");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Your password has been changed. You can now log in with your new password.",
                    "Password Changed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                MainForm main = (MainForm)this.FindForm();
                main.ShowResidentLoginControl();
            }
            catch (Exception)
            {
                MessageBox.Show("Could not change your password. Please try again.", "Password Change");
            }
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.FindForm();
            main.ShowResidentLoginControl();
        }

        private void ChangePasswordControl_Load(object sender, EventArgs e)
        {
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtConfirmPassword.PasswordChar = '\0';
            }
            else
            {
                txtConfirmPassword.PasswordChar = '●';
            }
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.CenterCard(this, pnlCard, new Size(550, 650));
        }
    }
}
