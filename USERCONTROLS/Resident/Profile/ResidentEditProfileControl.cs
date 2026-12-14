using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentEditProfileControl : UserControl
    {
        private string residentID;
        private ResidentDashboardControl? dashboardControl;
        private bool profileLoaded;
        private string originalFirstName = "";
        private string originalLastName = "";
        private string originalMiddleName = "";
        private string originalSuffix = "";
        private string originalAddress = "";
        private string originalContactNumber = "";
        private string originalEmail = "";
        private string originalSex = "";
        private DateTime originalDateOfBirth;
        private bool originalDateOfBirthChecked;
        private byte[]? selectedProfilePicture;
        private bool profilePictureChanged = false;
        public ResidentEditProfileControl(string residentID, ResidentDashboardControl dashboardControl)
        {
            InitializeComponent();
            ConfigureLayout();
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            dtpDateOfBirth.MaxDate = DateTime.Today;
            this.residentID = residentID;
            this.dashboardControl = dashboardControl;
            LoadProfile();
        }

        private void LoadProfile()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    const string query = @"SELECT r.FirstName, r.LastName, 
    r.MiddleName, r.Suffix, r.Address, r.ContactNumber,
    u.LoginIdentifier AS Email, r.FullName, 
    r.ProfilePicture, r.DateOfBirth, r.Sex
    FROM dbo.Residents AS r
    JOIN dbo.Users AS u ON u.UserID = r.UserID
    WHERE r.ResidentID = @ResidentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstName.Text = reader["FirstName"].ToString();
                                txtLastName.Text = reader["LastName"].ToString();
                                txtMiddleName.Text = Convert.ToString(reader["MiddleName"]);
                                string suffix = reader["Suffix"].ToString();
                                if (!cmbSuffix.Items.Contains(suffix))
                                {
                                    cmbSuffix.Items.Add(suffix);
                                }
                                cmbSuffix.SelectedItem = suffix;
                                txtAddress.Text = reader["Address"].ToString();
                                txtContactNumber.Text = reader["ContactNumber"].ToString();
                                txtEmail.Text = reader["Email"].ToString();
                                cmbSex.SelectedItem = reader["Sex"].ToString();
                                if (reader["DateOfBirth"] is DateTime birthDate &&
                                    birthDate >= dtpDateOfBirth.MinDate && birthDate <= dtpDateOfBirth.MaxDate)
                                {
                                    dtpDateOfBirth.Value = birthDate;
                                    dtpDateOfBirth.Checked = true;
                                    dtpDateOfBirth.Enabled = false;
                                    dtpDateOfBirth.TabStop = false;
                                    guna2HtmlLabel3.Text = "Date of Birth (read-only)";
                                }
                                else
                                {
                                    dtpDateOfBirth.Checked = false;
                                }
                                if (reader["ProfilePicture"] is byte[] imageData)
                                    picProfile.Image = UploadValidation.TryDecodePicture(imageData);

                                if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                                    string.IsNullOrWhiteSpace(txtLastName.Text))
                                {
                                    string fullName = "";
                                    int fullNameColumn = reader.GetOrdinal("FullName");
                                    if (!reader.IsDBNull(fullNameColumn))
                                    {
                                        fullName = reader.GetString(fullNameColumn);
                                    }
                                    LoadNameFromFullName(fullName);
                                }

                                StoreOriginalProfileValues();
                                profileLoaded = true;
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load your profile. Please try again.");
            }
        }

        private void LoadNameFromFullName(string fullName)
        {
            string[] nameParts = fullName.Split(' ');

            if (nameParts.Length > 0 && string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                txtFirstName.Text = nameParts[0];
            }

            if (nameParts.Length > 1 && string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                txtLastName.Text = nameParts[nameParts.Length - 1];
            }
        }

        private void StoreOriginalProfileValues()
        {
            originalFirstName = txtFirstName.Text.Trim();
            originalLastName = txtLastName.Text.Trim();
            originalMiddleName = txtMiddleName.Text.Trim();
            originalSuffix = cmbSuffix.Text.Trim();
            originalAddress = txtAddress.Text.Trim();
            originalContactNumber = txtContactNumber.Text.Trim();
            originalEmail = txtEmail.Text.Trim();
            originalSex = cmbSex.Text;
            originalDateOfBirth = dtpDateOfBirth.Value.Date;
            originalDateOfBirthChecked = dtpDateOfBirth.Checked;
        }

        private bool HasProfileChanged()
        {
            if (txtFirstName.Text.Trim() != originalFirstName ||
                txtLastName.Text.Trim() != originalLastName ||
                txtMiddleName.Text.Trim() != originalMiddleName ||
                cmbSuffix.Text.Trim() != originalSuffix ||
                txtAddress.Text.Trim() != originalAddress ||
                txtContactNumber.Text.Trim() != originalContactNumber ||
                txtEmail.Text.Trim() != originalEmail ||
                cmbSex.Text != originalSex ||
                dtpDateOfBirth.Value.Date != originalDateOfBirth ||
                dtpDateOfBirth.Checked != originalDateOfBirthChecked)
            {
                return true;
            }

            return false;
        }

        // GENERATE FULL NAME
        private string GetFullName(string middleName, string suffix)
        {
            string fullName = txtFirstName.Text.Trim();

            if (middleName != "")
            {
                fullName += " " + middleName;
            }

            fullName += " " + txtLastName.Text.Trim();

            if (suffix != "")
            {
                fullName += " " + suffix;
            }

            return fullName;
        }

        // VALIDATE PROFILE INFORMATION
        private bool ValidateProfile(string email, string middleName, string suffix)
        {
            if (!profileLoaded)
            {
                MessageBox.Show("Your profile information has not loaded. Please return and try again.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please complete all required fields.");
                return false;
            }

            if (!InputValidation.IsName(txtFirstName.Text.Trim()) || !InputValidation.IsName(txtLastName.Text.Trim()) ||
                (middleName.Length > 0 && !InputValidation.IsName(middleName)))
            {
                MessageBox.Show("Names may contain up to 50 characters. Use letters, spaces, apostrophes, or hyphens.");
                return false;
            }

            if (!InputValidation.IsEmail(email))
            {
                MessageBox.Show("Please enter a valid email address.");
                txtEmail.Focus();
                return false;
            }

            if (!InputValidation.IsContactNumber(txtContactNumber.Text.Trim()))
            {
                MessageBox.Show("Contact number must contain 11 digits and start with 09.");
                txtContactNumber.Focus();
                return false;
            }

            if (txtAddress.Text.Trim().Length > 200)
            {
                MessageBox.Show("Address must be 200 characters or fewer.");
                txtAddress.Focus();
                return false;
            }


            if (!InputValidation.IsSuffix(suffix) || (suffix.Length > 0 && cmbSuffix.SelectedIndex < 0))
            {
                MessageBox.Show("Please select a valid suffix or leave it blank.");
                cmbSuffix.Focus();
                return false;
            }

            if (cmbSex.SelectedIndex < 0 || cmbSex.Text.Trim().Length > 10)
            {
                MessageBox.Show("Please select your sex.");
                cmbSex.Focus();
                return false;
            }

            if (dtpDateOfBirth.Enabled)
            {
                if (!dtpDateOfBirth.Checked)
                {
                    MessageBox.Show("Please select your date of birth.");
                    dtpDateOfBirth.Focus();
                    return false;
                }

                if (dtpDateOfBirth.Value.Date >= DateTime.Today)
                {
                    MessageBox.Show("Please enter a valid date of birth.");
                    dtpDateOfBirth.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnSaveChanges_Click(object? sender, EventArgs e)
        {
            if (!btnSaveChanges.Enabled)
                return;

            btnSaveChanges.Enabled = false;
            try
            {
                SaveProfile();
            }
            finally
            {
                if (!IsDisposed)
                    btnSaveChanges.Enabled = true;
            }
        }

        private void SaveProfile()
        {
            string email = txtEmail.Text.Trim();
            string middleName = txtMiddleName.Text.Trim();
            string suffix = cmbSuffix.Text.Trim();

            if (!ValidateProfile(email, middleName, suffix))
            {
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Save these changes to your profile?",
                "Confirm Profile Changes",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string fullName;
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, Convert.ToInt32(residentID), transaction))
                            return;

                        const string checkQuery = @"SELECT COUNT(*) FROM dbo.Users WITH (TABLOCKX, HOLDLOCK) WHERE LOWER(LoginIdentifier) = LOWER(@Email)
                            AND UserID <> (SELECT UserID FROM dbo.Residents WHERE ResidentID = @ResidentID)";
                        using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@Email", email);
                            checkCommand.Parameters.AddWithValue("@ResidentID", residentID);

                            int emailCount = (int)checkCommand.ExecuteScalar();
                            if (emailCount > 0)
                            {
                                MessageBox.Show("That email is already in use.");
                                txtEmail.Focus();
                                return;
                            }
                        }

                        string contactCheckQuery = "SELECT COUNT(*) FROM dbo.Residents WHERE LTRIM(RTRIM(ContactNumber)) = @ContactNumber AND ResidentID <> @ResidentID";
                        using (SqlCommand contactCheckCommand = new SqlCommand(
                            contactCheckQuery,
                            connection,
                            transaction))
                        {
                            contactCheckCommand.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                            contactCheckCommand.Parameters.AddWithValue("@ResidentID", residentID);

                            int contactCount = (int)contactCheckCommand.ExecuteScalar();
                            if (contactCount > 0)
                            {
                                MessageBox.Show("That contact number is already in use.");
                                txtContactNumber.Focus();
                                return;
                            }
                        }

                        fullName = GetFullName(middleName, suffix);

                        if (fullName.Length > 100)
                        {
                            MessageBox.Show("The combined full name must be 100 characters or fewer.");
                            return;
                        }

                        const string updateEmail = @"UPDATE dbo.Users SET LoginIdentifier = @Email
                            WHERE Role = 'resident' AND IsActive = 1
                            AND UserID = (SELECT UserID FROM dbo.Residents WHERE ResidentID = @ResidentID)";
                        using (SqlCommand accountCommand = new SqlCommand(updateEmail, connection, transaction))
                        {
                            accountCommand.Parameters.AddWithValue("@Email", email);
                            accountCommand.Parameters.AddWithValue("@ResidentID", residentID);
                            if (accountCommand.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The resident sign-in account could not be found.");
                        }

                        string updateQuery = @"UPDATE dbo.Residents SET
                                                FirstName = @FirstName,
                                                LastName = @LastName,
                                                MiddleName = @MiddleName,
                                                Suffix = @Suffix,
                                                FullName = @FullName,
                                                Address = @Address,
                                                ContactNumber = @ContactNumber,
                                                Sex = @Sex,
                                                DateOfBirth = COALESCE(DateOfBirth, @DateOfBirth),
                                                IsProfileComplete = 1";
                        if (profilePictureChanged)
                        {
                            updateQuery += ", ProfilePicture = @ProfilePicture";
                        }

                        updateQuery += " WHERE ResidentID = @ResidentID";
                        using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection, transaction))
                        {
                            updateCommand.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                            updateCommand.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                            updateCommand.Parameters.AddWithValue("@MiddleName", middleName);
                            updateCommand.Parameters.AddWithValue("@Suffix", suffix);
                            updateCommand.Parameters.AddWithValue("@FullName", fullName);
                            updateCommand.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                            updateCommand.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim());
                            updateCommand.Parameters.AddWithValue("@Sex", cmbSex.Text);
                            updateCommand.Parameters.Add("@DateOfBirth", SqlDbType.Date).Value =
                                dtpDateOfBirth.Enabled ? dtpDateOfBirth.Value.Date : DBNull.Value;
                            if (profilePictureChanged)
                            {
                                if (selectedProfilePicture == null)
                                {
                                    updateCommand.Parameters.AddWithValue("@ProfilePicture", DBNull.Value);
                                }
                                else
                                {
                                    updateCommand.Parameters.AddWithValue("@ProfilePicture", selectedProfilePicture);
                                }
                            }
                            updateCommand.Parameters.AddWithValue("@ResidentID", residentID);
                            if (updateCommand.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("The resident profile could not be found.");
                        }

                        transaction.Commit();
                    }
                    if (dashboardControl != null)
                    {
                        dashboardControl.UpdateResidentInformation(fullName, email);
                    }
                }

                MessageBox.Show("Profile updated successfully.");
                if (dashboardControl != null)
                {
                    dashboardControl.ShowProfileControl();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not update your profile. Please try again.");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (HasProfileChanged() || profilePictureChanged)
            {
                DialogResult result = MessageBox.Show("Discard your unsaved changes?", "Cancel Editing", MessageBoxButtons.YesNo, MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                {
                    return;
                }
            }

            if (dashboardControl != null)
            {
                dashboardControl.ShowProfileControl();
            }
        }

        private void ResidentEditProfileControl_Load(object sender, EventArgs e)
        {
        }

        private void btnChoosePicture_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                byte[] data = UploadValidation.ReadFile(dialog.FileName, pictureOnly: true);
                Image? picture = UploadValidation.TryDecodePicture(data);
                if (picture == null)
                {
                    MessageBox.Show("Choose a valid profile picture.");
                    return;
                }

                picProfile.Image?.Dispose();
                picProfile.Image = picture;
                selectedProfilePicture = data;
                profilePictureChanged = true;
            }
            catch (IOException)
            {
                MessageBox.Show("Choose a readable JPG, PNG, or BMP image of 5 MB or less.");
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("The selected picture could not be opened.");
            }
        }

        private void btnRemovePicture_Click(object sender, EventArgs e)
        {
            picProfile.Image?.Dispose();
            picProfile.Image = null;
            selectedProfilePicture = null;
            profilePictureChanged = true;
        }
        private void ConfigureLayout()
        {
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveChanges.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            int designWidth = pnlContent.Width;
            Panel content = ResponsiveLayout.ScrollContent(pnlContent, 815, 591);
            ResponsiveLayout.ResizeFields(content, designWidth, fixedLeft: designWidth / 4);
        }
    }
}
