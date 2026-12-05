using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Security.Cryptography.Xml;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    public partial class BarangayClearanceControl : UserControl
    {
        private string residentID;
        private string referenceID;
        private bool isSubmitting;
        private bool isEditMode = false;

        public BarangayClearanceControl(string resident)
        {
            InitializeComponent();
            residentID = resident;
            LoadResidentInformation();
        }
        public BarangayClearanceControl(string resident, string reference)
        {
            InitializeComponent();

            residentID = resident;
            referenceID = reference;
            isEditMode = true;

            LoadResidentInformation();
            LoadExistingRequest();
        }

        private void LoadResidentInformation()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT FullName, Address, ContactNumber FROM dbo.Residents WHERE ResidentID = @ResidentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFullName.Text = reader["FullName"].ToString();
                                txtAddress.Text = reader["Address"].ToString();
                                txtContactNumber.Text = reader["ContactNumber"].ToString();
                                btnSubmitRequest.Enabled = true;
                                return;
                            }
                        }
                    }
                }

                MessageBox.Show("Your resident information could not be found. Please sign in again or contact the barangay office.", "Resident Information Not Found");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load your resident information: " + ex.Message, "Clearance Request");
            }
        }
        private void LoadExistingRequest()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Purpose, AdditionalRemarks
                             FROM dbo.CertificateRequests
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cmbPurpose.Text = reader["Purpose"].ToString();
                                txtAdditionalRemarks.Text = reader["AdditionalRemarks"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("Request not found or it is no longer pending.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the existing request: " + ex.Message);
            }
        }
        private void btnSubmitRequest_Click(object sender, EventArgs e)
        {
            if (cmbPurpose.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a purpose for the clearance.", "Purpose Required");
                cmbPurpose.Focus();
                return;
            }

            string purpose = cmbPurpose.Text.Trim();
            string otherPurpose = txtOtherPurpose.Text.Trim();

            if (purpose == "Other" && otherPurpose.Length == 0)
            {
                MessageBox.Show("Please specify the other purpose for the clearance.", "Other Purpose Required");
                txtOtherPurpose.Focus();
                return;
            }

            string remarks = txtAdditionalRemarks.Text.Trim();

            if (purpose == "Other")
            {
                remarks = remarks.Length > 0
                    ? "Other Purpose: " + otherPurpose + Environment.NewLine +
                      "Additional Remarks: " + remarks
                    : "Other Purpose: " + otherPurpose;
            }   
            if (remarks.Length > 1000)
            {
                MessageBox.Show("The purpose details and additional remarks must be 1000 characters or fewer.", "Request Details");
                txtAdditionalRemarks.Focus();
                return;
            }

            if (isSubmitting)
                return;

            isSubmitting = true;
            btnSubmitRequest.Enabled = false;

            try
            {
                string message;

                if (isEditMode)
                {
                    message = "Do you want to save the changes to your Barangay Clearance request?";
                }
                else
                {
                    message = "Do you want to submit this Barangay Clearance request?";
                }

                DialogResult confirmation = MessageBox.Show(message, "Confirm Request", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmation != DialogResult.Yes)
                {
                    return;
                }

                if (isEditMode)
                {
                    using (SqlConnection connection = DatabaseConnection.GetConnection())
                    {
                        connection.Open();

                        string query = @"UPDATE dbo.CertificateRequests
                         SET Purpose = @Purpose,
                             AdditionalRemarks = @AdditionalRemarks
                         WHERE ReferenceID = @ReferenceID
                         AND ResidentID = @ResidentID
                         AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Purpose", purpose);
                            command.Parameters.AddWithValue("@AdditionalRemarks", remarks);
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);
                            command.Parameters.AddWithValue("@ResidentID", residentID);

                            int result = command.ExecuteNonQuery();

                            if (result == 0)
                            {
                                MessageBox.Show("The request could not be updated. It may no longer be pending.");
                                return;
                            }
                        }
                    }
                }
                else
                {
                    string newReferenceID;

                    using (SqlConnection connection = DatabaseConnection.GetConnection())
                    {
                        connection.Open();

                        string referenceQuery = "SELECT NEXT VALUE FOR dbo.CertificateReferenceSequence";

                        int nextNumber;

                        using (SqlCommand referenceCommand = new SqlCommand(referenceQuery, connection))
                        {
                            nextNumber = Convert.ToInt32(referenceCommand.ExecuteScalar());
                        }

                        newReferenceID = "CRT-" + nextNumber.ToString("D3");

                        string query = @"INSERT INTO dbo.CertificateRequests
                         (ReferenceID, ResidentID, CertificateType, Purpose, AdditionalRemarks)
                         VALUES
                         (@ReferenceID, @ResidentID, @CertificateType, @Purpose, @AdditionalRemarks)";

                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", newReferenceID);
                            command.Parameters.AddWithValue("@ResidentID", residentID);
                            command.Parameters.AddWithValue("@CertificateType", "Barangay Clearance");
                            command.Parameters.AddWithValue("@Purpose", purpose);
                            command.Parameters.AddWithValue("@AdditionalRemarks", remarks);

                            command.ExecuteNonQuery();
                        }

                        string dashboardQuery = @"INSERT INTO dbo.AllResidentRequests
                                  (ReferenceID, RequestType, DateSubmitted, Status)
                                  SELECT ReferenceID, CertificateType, DateRequested, Status
                                  FROM dbo.CertificateRequests
                                  WHERE ReferenceID = @ReferenceID";

                        using (SqlCommand dashboardCommand = new SqlCommand(dashboardQuery, connection))
                        {
                            dashboardCommand.Parameters.AddWithValue("@ReferenceID", newReferenceID);
                            dashboardCommand.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Your Barangay Clearance request was submitted successfully.\n\nReference ID: " + newReferenceID);
                }
                Barangay_E_Service_System.MainForm mainForm = FindForm() as Barangay_E_Service_System.MainForm;

                if (mainForm != null)
                {
                    if (isEditMode)
                    {
                        mainForm.ShowResidentDashboardContent(new Barangay_E_Service_System.USERCONTROLS.Resident.TrackReq.TrackRequestControl(residentID));
                    }
                    else
                    {
                        mainForm.ShowResidentDashboardContent(new Barangay_E_Service_System.USERCONTROLS.Resident.ResidentCertificateControl(residentID));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit your clearance request: " + ex.Message,"Clearance Request");
            }
            finally
            {
                isSubmitting = false;
                btnSubmitRequest.Enabled = true;
            }
        }



        private void cmbPurpose_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isOtherPurpose = cmbPurpose.Text == "Other";
            lblOtherPurpose.Visible = isOtherPurpose;
            txtOtherPurpose.Visible = isOtherPurpose;

            if (!isOtherPurpose)
            {
                txtOtherPurpose.Clear();
            }
        }
    }
}
