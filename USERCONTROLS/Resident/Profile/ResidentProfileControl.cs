using Barangay_E_Service_System.DATA;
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

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new ResidentHomeContentControl(residentID));
            }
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

                                // LOAD PROFILE PICTURE
                                if (reader["ProfilePicture"] != DBNull.Value)
                                {
                                    byte[] imageData = (byte[])reader["ProfilePicture"];

                                    using (MemoryStream stream = new MemoryStream(imageData))
                                    {
                                        using (Image image = Image.FromStream(stream))
                                        {
                                            picProfile.Image = new Bitmap(image);
                                        }
                                    }
                                }
                                else
                                {
                                    picProfile.Image = null;
                                }

                                if (string.IsNullOrWhiteSpace(txtFirstNameValue.Text) ||
                                    string.IsNullOrWhiteSpace(txtLastNameValue.Text))
                                {
                                    string fullName = reader["FullName"].ToString() ?? "";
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

        private void ResidentProfileControl_Load(object sender, EventArgs e)
        {
        }
    }
}
