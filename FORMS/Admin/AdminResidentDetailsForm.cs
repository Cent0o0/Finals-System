using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class AdminResidentDetailsForm : Form
    {
        private int residentID;
        private bool isActive;

        public AdminResidentDetailsForm()
        {
            InitializeComponent();

            btnToggleAccount.Click += btnToggleAccount_Click;
        }

        public AdminResidentDetailsForm(int residentID) : this()
        {
            this.residentID = residentID;

            LoadResidentDetails();
        }

        // LOAD RESIDENT DETAILS
        private void LoadResidentDetails()
        {
            btnToggleAccount.Enabled = false;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT R.ResidentID,
                               R.FullName,
                               R.DateOfBirth,
                               R.Sex,
                               R.CivilStatus,
                               R.Citizenship,
                               R.Occupation,
                               U.LoginIdentifier AS Email,
                               R.ContactNumber,
                               R.Address,
                               R.Purok,
                               R.ResidencyStart,
                               R.CreatedAt,
                               R.IsProfileComplete,
                               U.IsActive

                        FROM dbo.Residents R

                        INNER JOIN dbo.Users U
                        ON R.UserID = U.UserID

                        WHERE R.ResidentID = @ResidentID
                        AND U.Role = 'Resident'";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ResidentID", residentID);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Resident record not found.");

                                return;
                            }

                            // PERSONAL INFORMATION
                            lblResidentIDValue.Text =
                                reader["ResidentID"].ToString();

                            lblFullNameValue.Text =
                                FormatValue(reader["FullName"]);

                            lblDateOfBirthValue.Text =
                                FormatDate(reader["DateOfBirth"]);

                            lblAgeValue.Text =
                                CalculateAge(reader["DateOfBirth"]);

                            lblSexValue.Text =
                                FormatValue(reader["Sex"]);

                            lblCivilStatusValue.Text =
                                FormatValue(reader["CivilStatus"]);

                            lblCitizenshipValue.Text =
                                FormatValue(reader["Citizenship"]);

                            lblOccupationValue.Text =
                                FormatValue(reader["Occupation"]);

                            // CONTACT AND RESIDENCY INFORMATION
                            lblEmailValue.Text =
                                FormatValue(reader["Email"]);

                            lblContactNumberValue.Text =
                                FormatValue(reader["ContactNumber"]);

                            lblCompleteAddressValue.Text =
                                FormatValue(reader["Address"]);

                            lblPurokValue.Text =
                                FormatValue(reader["Purok"]);

                            lblResidencyStartValue.Text =
                                FormatDate(reader["ResidencyStart"]);

                            // ACCOUNT INFORMATION
                            lblRegistrationDateValue.Text =
                                FormatDate(reader["CreatedAt"]);

                            if (reader["IsProfileComplete"] != DBNull.Value &&
                                Convert.ToBoolean(reader["IsProfileComplete"]))
                            {
                                lblProfileCompletionStatusValue.Text =
                                    "Complete";
                            }
                            else
                            {
                                lblProfileCompletionStatusValue.Text =
                                    "Incomplete";
                            }

                            isActive =
                                Convert.ToBoolean(reader["IsActive"]);

                            UpdateAccountStatusDisplay();
                        }
                    }
                }

                btnToggleAccount.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load resident details: " + ex.Message);
            }
        }

        // FORMAT EMPTY VALUES
        private string FormatValue(object value)
        {
            if (value == DBNull.Value ||
                string.IsNullOrWhiteSpace(value.ToString()))
            {
                return "Not provided";
            }

            return value.ToString();
        }

        // FORMAT DATE VALUES
        private string FormatDate(object value)
        {
            if (value == DBNull.Value)
            {
                return "Not provided";
            }

            return Convert.ToDateTime(value)
                .ToString("MMMM d, yyyy");
        }

        // CALCULATE RESIDENT AGE
        private string CalculateAge(object value)
        {
            if (value == DBNull.Value)
            {
                return "Not provided";
            }

            DateTime birthDate =
                Convert.ToDateTime(value).Date;

            DateTime today = DateTime.Today;

            if (birthDate > today)
            {
                return "Invalid birth date";
            }

            int age = today.Year - birthDate.Year;

            if (birthDate.AddYears(age) > today)
            {
                age--;
            }

            return age.ToString() + " years old";
        }

        // DISPLAY ACCOUNT STATUS
        private void UpdateAccountStatusDisplay()
        {
            if (isActive)
            {
                lblAccountStatusValue.Text = "Active";
                btnToggleAccount.Text = "Deactivate Account";
            }
            else
            {
                lblAccountStatusValue.Text = "Inactive";
                btnToggleAccount.Text = "Activate Account";
            }
        }

        // ACTIVATE OR DEACTIVATE ACCOUNT
        private void btnToggleAccount_Click(
            object sender, EventArgs e)
        {
            bool newStatus = !isActive;

            string action;

            if (isActive)
            {
                action = "Deactivate";
            }
            else
            {
                action = "Activate";
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to " +
                action.ToLower() + " this resident account?",
                "Confirm Account Status",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            btnToggleAccount.Enabled = false;

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        UPDATE U
                        SET IsActive = @NewStatus

                        FROM dbo.Users U

                        INNER JOIN dbo.Residents R
                        ON U.UserID = R.UserID

                        WHERE R.ResidentID = @ResidentID
                        AND U.Role = 'Resident'
                        AND U.IsActive = @CurrentStatus";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@NewStatus", newStatus);

                        command.Parameters.AddWithValue(
                            "@CurrentStatus", isActive);

                        command.Parameters.AddWithValue(
                            "@ResidentID", residentID);

                        int affectedRows =
                            command.ExecuteNonQuery();

                        if (affectedRows != 1)
                        {
                            MessageBox.Show(
                                "Account status could not be updated. " +
                                "The account may have already changed.");

                            LoadResidentDetails();

                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Account status updated successfully.",
                    "Resident Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update account status: " + ex.Message);
            }

            LoadResidentDetails();
        }
    }
}