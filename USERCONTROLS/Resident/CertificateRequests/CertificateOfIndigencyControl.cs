using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    public partial class CertificateOfIndigencyControl : UserControl
    {
        private int residentID;
        private string editReferenceID = "";

        public CertificateOfIndigencyControl()
        {
            InitializeComponent();
        }

        public CertificateOfIndigencyControl(int residentID) : this()
        {
            this.residentID = residentID;
            LoadResidentInformation();
        }

        public CertificateOfIndigencyControl(int residentID, string referenceID)
            : this(residentID)
        {
            editReferenceID = referenceID;

            btnSubmit.Text = "Save Changes";

            LoadExistingRequest();
        }
        private void LoadResidentInformation()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT FullName, DateOfBirth,
                                     Address, ContactNumber
                                     FROM dbo.Residents
                                     WHERE ResidentID = @ResidentID";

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

                                // Calculate age
                                if (reader["DateOfBirth"] != DBNull.Value)
                                {
                                    DateTime birthDate = Convert.ToDateTime(reader["DateOfBirth"]);

                                    int age = DateTime.Today.Year - birthDate.Year;

                                    if (birthDate.Date > DateTime.Today.AddYears(-age))
                                    {
                                        age--;
                                    }

                                    txtAge.Text = age.ToString();
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load resident information: " + ex.Message);
            }
        }
        private void LoadExistingRequest()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT EmploymentStatus, Purpose, AdditionalRemarks
                             FROM dbo.CertificateRequests
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND CertificateType = 'Certificate of Indigency'
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string employmentStatus = reader["EmploymentStatus"].ToString();

                                if (employmentStatus == "")
                                {
                                    cmbEmploymentStatus.SelectedIndex = -1;
                                }
                                else if (cmbEmploymentStatus.Items.Contains(employmentStatus))
                                {
                                    cmbEmploymentStatus.SelectedItem = employmentStatus;
                                }
                                else
                                {
                                    cmbEmploymentStatus.SelectedItem = "Other";
                                    txtOtherEmploymentStatus.Text = employmentStatus;
                                }

                                string purpose = reader["Purpose"].ToString();

                                if (cmbPurpose.Items.Contains(purpose))
                                {
                                    cmbPurpose.SelectedItem = purpose;
                                }
                                else
                                {
                                    cmbPurpose.SelectedItem = "Other";
                                    txtOtherPurpose.Text = purpose;
                                }

                                txtRemarks.Text = reader["AdditionalRemarks"].ToString();
                            }
                            else
                            {
                                btnSubmit.Enabled = false;
                                MessageBox.Show("Pending request not found.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                btnSubmit.Enabled = false;
                MessageBox.Show("Unable to load request: " + ex.Message);
            }
        }
        private void UpdateRequest(string employmentStatus, string purpose)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE dbo.CertificateRequests
                             SET EmploymentStatus = @EmploymentStatus,
                                 Purpose = @Purpose,
                                 AdditionalRemarks = @AdditionalRemarks
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND CertificateType = 'Certificate of Indigency'
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@EmploymentStatus", employmentStatus);
                        command.Parameters.AddWithValue("@Purpose", purpose);
                        command.Parameters.AddWithValue("@AdditionalRemarks", txtRemarks.Text.Trim());
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        if (command.ExecuteNonQuery() == 1)
                        {
                            btnSubmit.Enabled = false;
                            MessageBox.Show("Request updated successfully.");

                            ReturnAfterSuccess();
                        }
                        else
                        {
                            MessageBox.Show("Only pending requests can be edited.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update request: " + ex.Message);
            }
        }
        private void cmbEmploymentStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEmploymentStatus.Text == "Other")
            {
                txtOtherEmploymentStatus.Visible = true;
                lblOtherEmploymentStatus.Visible = true;
            }
            else
            {
                txtOtherEmploymentStatus.Visible = false;
                lblOtherEmploymentStatus.Visible = false;
                txtOtherEmploymentStatus.Clear();
            }
        }

        private void cmbPurpose_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPurpose.Text == "Other")
            {
                txtOtherPurpose.Visible = true;
                lblOtherPurpose.Visible = true;
            }
            else
            {
                txtOtherPurpose.Visible = false;
                lblOtherPurpose.Visible = false;
                txtOtherPurpose.Clear();
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ReturnAfterSuccess();
        }

        private void ReturnAfterSuccess()
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                if (editReferenceID != "")
                {
                    mainForm.ShowResidentDashboardContent(new ResidentHomeContentControl(residentID.ToString()));
                }
                else
                {
                    mainForm.ShowResidentDashboardContent(new ResidentCertificateControl(residentID.ToString()));
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validate personal information
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Your name, address, and contact number are required for this certificate.");
                return;
            }

            // Validate other employment status
            if (cmbEmploymentStatus.Text == "Other" && string.IsNullOrWhiteSpace(txtOtherEmploymentStatus.Text))
            {
                MessageBox.Show("Please specify your employment status.");
                txtOtherEmploymentStatus.Focus();
                return;
            }

            // Validate purpose
            if (cmbPurpose.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your purpose of request.");
                cmbPurpose.Focus();
                return;
            }

            if (cmbPurpose.Text == "Other" && string.IsNullOrWhiteSpace(txtOtherPurpose.Text))
            {
                MessageBox.Show("Please specify your purpose of request.");
                txtOtherPurpose.Focus();
                return;
            }

            // Prepare request values
            string employmentStatus = cmbEmploymentStatus.Text;
            string purpose = cmbPurpose.Text;

            if (employmentStatus == "Other")
            {
                employmentStatus = txtOtherEmploymentStatus.Text.Trim();
            }

            if (purpose == "Other")
            {
                purpose = txtOtherPurpose.Text.Trim();
            }

            // Edit existing request
            if (editReferenceID != "")
            {
                UpdateRequest(employmentStatus, purpose);
                return;
            }

            // Prepare new request
            string certificateType = "Certificate of Indigency";
            string remarks = txtRemarks.Text.Trim();
            string status = "Pending";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        DateTime? dateRequested = CertificateRequestLimit.GetSubmissionTime(
                            connection, transaction, residentID, certificateType);

                        if (!dateRequested.HasValue)
                        {
                            transaction.Rollback();
                            CertificateRequestLimit.ShowLimitWarning(this, certificateType);
                            return;
                        }

                        // Insert certificate request
                        string insertQuery = @"INSERT INTO dbo.CertificateRequests
                            (ResidentID, CertificateType, DateRequested, Status, Purpose,
                            AdditionalRemarks, EmploymentStatus)

                            OUTPUT INSERTED.RequestID

                            SELECT ResidentID, @CertificateType, @DateRequested, @Status,
                            @Purpose, @AdditionalRemarks, @EmploymentStatus
                            FROM dbo.Residents
                            WHERE ResidentID = @ResidentID";

                        int requestID;

                        using (SqlCommand command = new SqlCommand(insertQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ResidentID", residentID);
                            command.Parameters.AddWithValue("@CertificateType", certificateType);
                            command.Parameters.Add("@DateRequested", SqlDbType.DateTime2).Value = dateRequested.Value;
                            command.Parameters.AddWithValue("@Status", status);
                            command.Parameters.AddWithValue("@Purpose", purpose);
                            command.Parameters.AddWithValue("@AdditionalRemarks", remarks);
                            command.Parameters.AddWithValue("@EmploymentStatus", employmentStatus);

                            object result = command.ExecuteScalar();

                            if (result == null)
                            {
                                MessageBox.Show("Resident record not found. Please sign in again.");
                                return;
                            }

                            requestID = Convert.ToInt32(result);
                        }

                        // Generate ReferenceID
                        string referenceID = "CRT-" + requestID.ToString("D5");

                        // Update ReferenceID
                        string updateQuery = @"UPDATE dbo.CertificateRequests
                            SET ReferenceID = @ReferenceID
                            WHERE RequestID = @RequestID";

                        using (SqlCommand command = new SqlCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);
                            command.Parameters.AddWithValue("@RequestID", requestID);

                            command.ExecuteNonQuery();
                        }

                        // Save to request tracking
                        string trackingQuery = @"INSERT INTO dbo.AllResidentRequests
                            (ReferenceID, RequestType, DateSubmitted, Status)

                            SELECT ReferenceID, CertificateType,
                            DateRequested, Status
                            FROM dbo.CertificateRequests
                            WHERE RequestID = @RequestID";

                        using (SqlCommand command = new SqlCommand(trackingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@RequestID", requestID);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        btnSubmit.Enabled = false;

                        MessageBox.Show("Request submitted successfully!\nReference ID: " + referenceID);

                        ReturnAfterSuccess();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not submit request: " + ex.Message);
            }
        }
    }
}

