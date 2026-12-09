using Barangay_E_Service_System;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ForgotPasswordControl : UserControl
    {
        int otp;
        string residentID = "";
        DateTime otpExpiration;
        int attempts;

        public ForgotPasswordControl()
        {
            InitializeComponent();
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            MainForm main = FindForm() as MainForm;

            if (main != null)
            {
                main.ShowResidentLoginControl();
            }
        }

        private void btnCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your email.");
                return;
            }

            otp = 0;
            residentID = "";

            try
            {
                string accountID = "";

                // CHECK REGISTERED EMAIL
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @" SELECT R.ResidentID  FROM dbo.Residents R INNER JOIN dbo.Users U  ON R.UserID = U.UserID  WHERE U.LoginIdentifier = @Email AND U.Role = 'resident' AND U.IsActive = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Email", email);

                        object result = command.ExecuteScalar();

                        if (result == null)
                        {
                            MessageBox.Show("Email is not registered or account is inactive.");
                            return;
                        }

                        accountID = result.ToString();
                    }
                }

                // GENERATE OTP
                int code = RandomNumberGenerator.GetInt32(100000, 1000000);

                string senderEmail =
                    Environment.GetEnvironmentVariable("SMTP_EMAIL") ?? "";

                string fromPassword =
                    Environment.GetEnvironmentVariable("SMTP_PASSWORD") ?? "";

                var fromAddress = new MailAddress(senderEmail);
                var toAddress = new MailAddress(email);

                const string subject = "OTP Verification";
                string body = code.ToString();

                // SEND OTP
                using var smtp = new SmtpClient
                {
                    Host = "smtp.gmail.com",
                    Port = 587,
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new System.Net.NetworkCredential(fromAddress.Address, fromPassword),
                    Timeout = 20000
                };

                using (var message = new MailMessage(fromAddress, toAddress)
                {
                    Subject = subject,
                    Body = body
                })
                {
                    smtp.Send(message);
                }

                otp = code;
                residentID = accountID;
                otpExpiration = DateTime.UtcNow.AddMinutes(5);
                attempts = 0;

                MessageBox.Show(
                    "OTP sent to your email. Please check your inbox.", "OTP Sent");
            }
            catch (Exception ex)
            {
                MessageBox.Show( "Error sending OTP. " + ex.Message,"Error");
            }
        }

        // VERIFY OTP
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (otp == 0 || DateTime.UtcNow >= otpExpiration)
            {
                MessageBox.Show("Please request a new OTP.");
                return;
            }

            if (otp.ToString().Equals(guna2TextBox1.Text.Trim()))
            {
                otp = 0;

                MainForm main = FindForm() as MainForm;

                if (main != null)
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
                    MessageBox.Show("Too many attempts. Request a new OTP.");
                    return;
                }

                MessageBox.Show( "Invalid OTP. Please try again.","Invalid OTP");
            }
        }
    }
}