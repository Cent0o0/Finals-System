using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ForgotPasswordControl : UserControl
    {
        public ForgotPasswordControl()
        {
            InitializeComponent();
            ResponsiveLayout.CenterCard(this, pnlCard, new Size(550, 490));
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            if (FindForm() is MainForm main)
                main.ShowResidentLoginControl();
        }

        private async void btnVerify_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (!InputValidation.IsEmail(email))
            {
                MessageBox.Show("Enter your registered email address.");
                txtEmail.Focus();
                return;
            }

            if (!InputValidation.IsContactNumber(phone))
            {
                MessageBox.Show("Enter your registered 11-digit phone number starting with 09.");
                txtPhone.Focus();
                return;
            }

            pnlCard.Enabled = false;
            string? residentID;
            try
            {
                using var connection = DatabaseConnection.GetConnection();
                using var command = new SqlCommand(@"
                    SELECT R.ResidentID
                    FROM dbo.Residents R
                    INNER JOIN dbo.Users U ON R.UserID = U.UserID
                    WHERE LOWER(U.LoginIdentifier) = LOWER(@Email)
                      AND LTRIM(RTRIM(R.ContactNumber)) = @Phone
                      AND U.Role = 'resident' AND U.IsActive = 1", connection);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Phone", phone);
                await connection.OpenAsync();
                residentID = (await command.ExecuteScalarAsync())?.ToString();
            }
            catch (SqlException)
            {
                MessageBox.Show("Could not verify your details. Please try again later.");
                return;
            }
            finally
            {
                if (!IsDisposed)
                    pnlCard.Enabled = true;
            }

            if (IsDisposed)
                return;

            if (string.IsNullOrEmpty(residentID))
            {
                MessageBox.Show("These details do not match an active resident account.");
                return;
            }

            if (FindForm() is MainForm main)
                main.ShowResidentChangePasswordControl(residentID);
        }
    }
}
