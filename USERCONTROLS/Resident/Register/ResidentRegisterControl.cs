using Barangay_E_Service_System;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentRegisterControl : UserControl
    {
        public ResidentRegisterControl()
        {
            InitializeComponent();
            ConfigureLayout();

            dtpDateOfBirth.Value = DateTime.Today;
            dtpDateOfBirth.MaxDate = DateTime.Today;
            dtpDateOfBirth.Checked = false;
            txtConfirmPassword.PasswordChar = '●';
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            MainForm main = (MainForm)this.FindForm();
            main.ShowResidentLoginControl();
        }

        private static string? GetBirthDateError(bool dateSelected, DateTime birthDate, DateTime today)
        {
            if (!dateSelected)
            {
                return "Please select your date of birth.";
            }

            if (birthDate > today)
            {
                return "Date of birth cannot be in the future.";
            }

            int age = today.Year - birthDate.Year;
            if (birthDate > today.AddYears(-age))
            {
                age--;
            }

            return age < 18 ? "You must be at least 18 years old to create an account." : null;
        }

        // VALIDATE REGISTRATION
        private bool ValidateRegistration(string firstName,
            string lastName, string middleName, string suffix,
            string email, string contactNumber)
        {
            // Required fields
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(contactNumber) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }

            if (!InputValidation.IsName(firstName) || !InputValidation.IsName(lastName) ||
                (middleName.Length > 0 && !InputValidation.IsName(middleName)))
            {
                MessageBox.Show("Names may contain up to 50 characters. Use letters, spaces, apostrophes, or hyphens.");
                return false;
            }

            // Validate address
            if (cmbPurokStreet.SelectedIndex < 0 || cmbPurokStreet.Text.Trim().Length > 50)
            {
                MessageBox.Show("Please select your Purok / Street.");
                cmbPurokStreet.Focus();
                return false;
            }

            // Validate date of birth and sex
            string? birthDateError = GetBirthDateError(dtpDateOfBirth.Checked, dtpDateOfBirth.Value.Date, DateTime.Today);
            if (birthDateError != null)
            {
                MessageBox.Show(birthDateError, "Registration", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpDateOfBirth.Focus();
                return false;
            }

            if (cmbSex.SelectedIndex < 0 || cmbSex.Text.Trim().Length > 10)
            {
                MessageBox.Show("Please select your sex.");
                cmbSex.Focus();
                return false;
            }

            if (!InputValidation.IsSuffix(suffix) || (suffix.Length > 0 && cmbSuffix.SelectedIndex < 0))
            {
                MessageBox.Show("Please select a valid suffix or leave it blank.");
                cmbSuffix.Focus();
                return false;
            }

            if (!InputValidation.IsEmail(email))
            {
                MessageBox.Show("Enter a valid email address, such as you@example.com.");
                txtEmail.Focus();
                return false;
            }

            if (!InputValidation.IsContactNumber(contactNumber))
            {
                MessageBox.Show("Contact number must contain 11 digits and start with 09.");
                txtContactNumber.Focus();
                return false;
            }

            string? passwordError = InputValidation.PasswordError(txtPassword.Text, txtConfirmPassword.Text);
            if (passwordError != null)
            {
                MessageBox.Show(passwordError);
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!btnRegister.Enabled)
                return;

            btnRegister.Enabled = false;
            try
            {
                RegisterResident();
            }
            finally
            {
                if (!IsDisposed)
                    btnRegister.Enabled = true;
            }
        }

        private void RegisterResident()
        {
            // Prepare registration values
            string firstName = txtFirstName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            string suffix = cmbSuffix.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contactNumber = txtContactNumber.Text.Trim();
            string purok = cmbPurokStreet.Text.Trim();
            string address = purok + ", Barangay Ragasa";

            // Validate registration
            if (!ValidateRegistration(firstName, lastName,
                middleName, suffix, email, contactNumber))
            {
                return;
            }

            DateTime dateOfBirth = dtpDateOfBirth.Value.Date;
            string sex = cmbSex.Text;

            string fullName = firstName + " ";
            if (middleName.Length > 0)
            {
                fullName = fullName + middleName + " ";
            }
            fullName = fullName + lastName;
            if (suffix.Length > 0)
            {
                fullName = fullName + " " + suffix;
            }
            if (fullName.Length > 100)
            {
                MessageBox.Show("The combined full name must be 100 characters or fewer.");
                return;
            }
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Generate UserID
                        string idQuery = "SELECT ISNULL(MAX(UserID), 0) + 1 FROM dbo.Users WITH (TABLOCKX, HOLDLOCK)";

                        int userID;

                        using (SqlCommand command = new SqlCommand(idQuery, connection, transaction))
                        {
                            userID = Convert.ToInt32(command.ExecuteScalar());
                        }

                        // Check duplicate email
                        string emailQuery = "SELECT COUNT(*) FROM dbo.Users WHERE LOWER(LoginIdentifier) = LOWER(@Email)";

                        using (SqlCommand command = new SqlCommand(emailQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Email", email);

                            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("This email address is already registered.");
                                txtEmail.Focus();
                                return;
                            }
                        }

                        // Check duplicate contact number
                        string contactQuery = "SELECT COUNT(*) FROM dbo.Residents WHERE LTRIM(RTRIM(ContactNumber)) = @ContactNumber";

                        using (SqlCommand command = new SqlCommand(contactQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ContactNumber", contactNumber);

                            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                            {
                                MessageBox.Show("This contact number is already registered.");
                                txtContactNumber.Focus();
                                return;
                            }
                        }

                        // Insert into Users table
                        string userQuery = @"INSERT INTO dbo.Users (UserID, LoginIdentifier, PasswordHash, Role, IsActive) VALUES (@UserID, @Email, @PasswordHash, 'resident', 1)";

                        using (SqlCommand command = new SqlCommand(userQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@UserID", userID);
                            command.Parameters.AddWithValue("@Email", email);
                            command.Parameters.AddWithValue("@PasswordHash", txtPassword.Text);
                            command.ExecuteNonQuery();
                        }

                        // Insert into Residents table
                        string residentQuery = @"INSERT INTO dbo.Residents
                            (FullName, Address, ContactNumber, FirstName, LastName, MiddleName, Suffix,
                             UserID, Purok, DateOfBirth, Sex)
                            VALUES
                            (@FullName, @Address, @ContactNumber, @FirstName, @LastName, @MiddleName, @Suffix,
                             @UserID, @Purok, @DateOfBirth, @Sex)";

                        using (SqlCommand command = new SqlCommand(residentQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@FullName", fullName);
                            command.Parameters.AddWithValue("@Address", address);
                            command.Parameters.AddWithValue("@ContactNumber", contactNumber);
                            command.Parameters.AddWithValue("@FirstName", firstName);
                            command.Parameters.AddWithValue("@LastName", lastName);
                            command.Parameters.AddWithValue("@MiddleName", middleName);
                            command.Parameters.AddWithValue("@Suffix", suffix);
                            command.Parameters.AddWithValue("@UserID", userID);
                            command.Parameters.AddWithValue("@Purok", purok);
                            command.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value = dateOfBirth;
                            command.Parameters.Add("@Sex", SqlDbType.VarChar, 10).Value = sex;

                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException("Unable to save resident.");
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show("Account created successfully.");

                MainForm main = (MainForm)this.FindForm();
                main.ShowResidentLoginControl();
            }
            catch (Exception)
            {
                MessageBox.Show("Registration failed. Please try again.");
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked == true)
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
            ResponsiveLayout.CenterCard(this, guna2CustomGradientPanel1, new Size(700, 700));
        }
    }
}
