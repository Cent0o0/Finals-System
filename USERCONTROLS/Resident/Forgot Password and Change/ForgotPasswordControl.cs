using Barangay_E_Service_System;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ForgotPasswordControl : UserControl
    {
        private int otp;
        private string residentID = "";
        private string verifiedEmail = "";
        private DateTime otpExpiration;
        private DateTime nextSendTime;
        private int attempts;

        public ForgotPasswordControl()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            otp = 0;

            if (FindForm() is MainForm main)
            {
                main.ShowResidentLoginControl();
            }
        }

        // SEND OTP
        private async void btnCode_Click(object sender, EventArgs e)
        {
            if (!btnCode.Enabled)
                return;

            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your email.");
                return;
            }

            if (!InputValidation.IsEmail(email))
            {
                MessageBox.Show("Enter a valid email address.");
                return;
            }

            if (DateTime.UtcNow < nextSendTime)
            {
                MessageBox.Show("Please wait before requesting another OTP.");
                return;
            }

            string senderEmail =
                Environment.GetEnvironmentVariable("SMTP_EMAIL") ?? "";

            string appPassword =
                Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? "";

            appPassword = appPassword.Replace(" ", "");

            if (!InputValidation.IsEmail(senderEmail.Trim()) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                MessageBox.Show("Gmail SMTP is not configured.");
                return;
            }

            otp = 0;
            residentID = "";
            verifiedEmail = "";

            string previousButtonText = btnCode.Text;
            btnCode.Text = "Sending Code...";
            btnCode.Enabled = false;
            btnBackToLogin.Enabled = false;
            guna2Button1.Enabled = false;
            txtEmail.Enabled = false;
            nextSendTime = DateTime.UtcNow.AddSeconds(60);

            try
            {
                string accountID;

                // CHECK REGISTERED EMAIL
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    await connection.OpenAsync();

                    string query = @"
                        SELECT R.ResidentID
                        FROM dbo.Residents R
                        INNER JOIN dbo.Users U
                            ON R.UserID = U.UserID
                        WHERE U.LoginIdentifier = @Email
                        AND U.Role = 'resident'
                        AND U.IsActive = 1";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        object? result = await command.ExecuteScalarAsync();

                        if (result == null || result == DBNull.Value)
                        {
                            MessageBox.Show(
                                "Email is not registered or account is inactive.");
                            return;
                        }

                        accountID = result.ToString()!;
                    }
                }

                // GENERATE SIX-DIGIT OTP
                int code = RandomNumberGenerator.GetInt32(
                    100000, 1000000);

                // EMAIL CONTENT
                string subject = "Barangay E-Service - Password Reset";

                string body =
                    "Your verification code is: " + code +
                    "\n\nThis code will expire in 5 minutes." +
                    "\nDo not share this code with anyone." +
                    "\n\nBarangay E-Service Management System";

                // GMAIL SMTP
                using (SmtpClient smtp =
                    new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.EnableSsl = true;
                    smtp.UseDefaultCredentials = false;

                    smtp.Credentials = new NetworkCredential(
                        senderEmail, appPassword);

                    using (MailMessage message =
                        new MailMessage(senderEmail, email))
                    {
                        message.Subject = subject;
                        message.Body = body;

                        using var timeout = new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(30));
                        await smtp.SendMailAsync(message, timeout.Token);
                    }
                }

                // STORE OTP AFTER SUCCESSFUL DELIVERY
                otp = code;
                residentID = accountID;
                verifiedEmail = email;
                otpExpiration = DateTime.UtcNow.AddMinutes(5);
                attempts = 0;

                guna2TextBox1.Clear();

                MessageBox.Show(
                    "OTP sent successfully. Please check your email.",
                    "OTP Sent");

                guna2TextBox1.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not send your code. Please try again later or contact the barangay office.",
                    "OTP Error");
            }
            finally
            {
                btnCode.Text = previousButtonText;
                btnCode.Enabled = true;
                btnBackToLogin.Enabled = true;
                guna2Button1.Enabled = true;
                txtEmail.Enabled = true;
            }
        }

        // VERIFY OTP
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (otp == 0 || DateTime.UtcNow >= otpExpiration)
            {
                otp = 0;

                MessageBox.Show(
                    "OTP is unavailable or expired. Request a new code.");

                return;
            }

            if (!string.Equals(
                txtEmail.Text.Trim(),
                verifiedEmail,
                StringComparison.OrdinalIgnoreCase))
            {
                otp = 0;

                MessageBox.Show(
                    "Email was changed. Please request a new OTP.");

                return;
            }

            string enteredCode = guna2TextBox1.Text.Trim();

            if (!InputValidation.IsOtp(enteredCode))
            {
                MessageBox.Show("Enter the six digits from your email.");
                return;
            }

            if (enteredCode == otp.ToString(System.Globalization.CultureInfo.InvariantCulture))
            {
                otp = 0;

                MessageBox.Show(
                    "OTP verified successfully.",
                    "Verification Successful");

                if (FindForm() is MainForm main)
                {
                    main.ShowResidentChangePasswordControl(residentID);
                }
            }
            else
            {
                attempts++;

                if (attempts >= 5)
                {
                    otp = 0;

                    MessageBox.Show(
                        "Too many incorrect attempts. Request a new OTP.");

                    return;
                }

                MessageBox.Show(
                    "Invalid OTP. Remaining attempts: " +
                    (5 - attempts));
            }
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.CenterCard(this, pnlCard, new Size(550, 600));
        }
    }
}
