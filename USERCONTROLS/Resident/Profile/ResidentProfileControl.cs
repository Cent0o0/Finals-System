using Barangay_E_Service_System.DATA;
using Barangay_E_Service_System.DATA.Barangay_E_Service_System.DATA;
using Barangay_E_Service_System;
using System.Drawing;
using System.IO;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentProfileControl : UserControl
    {
        private string residentID;

        private ResidentDashboardControl? dashboardControl;
        public ResidentProfileControl(string residentID, ResidentDashboardControl dashboardControl)
        {
            InitializeComponent();
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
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
                    const string query = @"SELECT r.FirstName, r.LastName, r.MiddleName, r.Suffix,
                        r.Address, r.ContactNumber, u.LoginIdentifier AS Email, r.FullName, r.ProfilePicture,
                        r.Sex, r.DateOfBirth
                        FROM dbo.Residents AS r JOIN dbo.Users AS u ON u.UserID = r.UserID
                        WHERE r.ResidentID = @ResidentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFirstNameValue.Text = Convert.ToString(reader["FirstName"]);
                                txtLastNameValue.Text = Convert.ToString(reader["LastName"]);
                                txtMiddleNameValue.Text = Convert.ToString(reader["MiddleName"]);
                                txtSuffixValue.Text = Convert.ToString(reader["Suffix"]);
                                txtSexValue.Text = Convert.ToString(reader["Sex"]);
                                txtAddressValue.Text = Convert.ToString(reader["Address"]);
                                txtContactNumberValue.Text = Convert.ToString(reader["ContactNumber"]);
                                txtEmailValue.Text = Convert.ToString(reader["Email"]);
                                if (reader["DateOfBirth"] != DBNull.Value)
                                {
                                    txtDateOfBirthValue.Text = Convert.ToDateTime(reader["DateOfBirth"]).ToLongDateString();
                                }
                                if (reader["ProfilePicture"] != DBNull.Value)
                                {
                                    byte[] imageData = (byte[])reader["ProfilePicture"];

                                    MemoryStream stream = new MemoryStream(imageData);
                                    picProfile.Image = Image.FromStream(stream);
                                }
                                else
                                {
                                    picProfile.Image = null;
                                }

                                if (string.IsNullOrWhiteSpace(txtFirstNameValue.Text) ||
                                    string.IsNullOrWhiteSpace(txtLastNameValue.Text))
                                {
                                    string fullName = "";
                                    int fullNameColumn = reader.GetOrdinal("FullName");
                                    if (!reader.IsDBNull(fullNameColumn))
                                    {
                                        fullName = reader.GetString(fullNameColumn);
                                    }
                                    LoadNameFromFullName(fullName);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your profile: " + ex.Message);
            }
        }

        private void LoadNameFromFullName(string fullName)
        {
            string[] nameParts = fullName.Split(' ');

            if (nameParts.Length > 0 && string.IsNullOrWhiteSpace(txtFirstNameValue.Text))
            {
                txtFirstNameValue.Text = nameParts[0];
            }

            if (nameParts.Length > 1 && string.IsNullOrWhiteSpace(txtLastNameValue.Text))
            {
                txtLastNameValue.Text = nameParts[nameParts.Length - 1];
            }
        }

        private void btnSaveChanges_Click(object? sender, EventArgs e)
        {
            if (dashboardControl != null)
            {
                dashboardControl.ShowEditProfileControl();
            }
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            DialogResult confirmation = MessageBox.Show(
                "Delete your account and all related certificate requests, complaints, and equipment reservations? This action cannot be undone.",
                "Confirm Account Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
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

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            string deleteRequestsQuery = "DELETE FROM dbo.CertificateRequests WHERE ResidentID = @ResidentID";
                            using (SqlCommand command = new SqlCommand(deleteRequestsQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ResidentID", residentID);
                                command.ExecuteNonQuery();
                            }

                            string deleteComplaintsQuery = "DELETE FROM dbo.Complaints WHERE ResidentID = @ResidentID";
                            using (SqlCommand command = new SqlCommand(deleteComplaintsQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ResidentID", residentID);
                                command.ExecuteNonQuery();
                            }

                            string deleteReservationsQuery = "DELETE FROM dbo.EquipmentReservations WHERE ResidentID = @ResidentID";
                            using (SqlCommand command = new SqlCommand(deleteReservationsQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ResidentID", residentID);
                                command.ExecuteNonQuery();
                            }

                            string deleteResidentQuery = @"DELETE FROM dbo.Residents
                                OUTPUT DELETED.UserID WHERE ResidentID = @ResidentID";
                            int userID;
                            using (SqlCommand command = new SqlCommand(deleteResidentQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@ResidentID", residentID);
                                object? deletedUserID = command.ExecuteScalar();
                                if (deletedUserID == null || deletedUserID == DBNull.Value)
                                {
                                    throw new InvalidOperationException("The resident account could not be found.");
                                }
                                userID = Convert.ToInt32(deletedUserID);
                            }
                            using (SqlCommand command = new SqlCommand("DELETE FROM dbo.Users WHERE UserID = @UserID AND Role = 'resident'", connection, transaction))
                            {
                                command.Parameters.AddWithValue("@UserID", userID);
                                if (command.ExecuteNonQuery() != 1)
                                    throw new InvalidOperationException("The resident sign-in account could not be found.");
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                MessageBox.Show("Your account and related records have been deleted.", "Account Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UserSession.ClearSession();

                MainForm mainForm = this.FindForm() as MainForm;
                if (mainForm != null)
                {
                    mainForm.ShowResidentLoginControl();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete your account: " + ex.Message, "Account Deletion Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResidentProfileControl_Load(object sender, EventArgs e)
        {

        }
    }
}
