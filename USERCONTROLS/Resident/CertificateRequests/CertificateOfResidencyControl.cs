using Barangay_E_Service_System.FORMS.Resident;

using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    public partial class CertificateOfResidencyControl : UserControl
    {
        private int residentID;
        private DateTime? birthDate;
        private string editReferenceID = "";

        public CertificateOfResidencyControl()
        {
            InitializeComponent();
            ConfigureLayout();
        }
        public CertificateOfResidencyControl(int residentID, string referenceID) : this(residentID)
        {
            editReferenceID = referenceID;

            btnSubmit.Text = "Save Changes";

            LoadExistingRequest();
        }

        private void LoadExistingRequest()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT ResidencyStart, Purpose, AdditionalRemarks
                             FROM dbo.CertificateRequests
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND CertificateType = 'Certificate of Residency'
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader["ResidencyStart"] is DateTime residencyStart)
                                {
                                    if (residencyStart < dtpResidencyStart.MinDate || residencyStart > dtpResidencyStart.MaxDate)
                                    {
                                        btnSubmit.Enabled = false;
                                        MessageBox.Show("The saved residency date is invalid. Please contact the barangay office.");
                                        return;
                                    }
                                    dtpResidencyStart.Value = residencyStart;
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
            catch (Exception)
            {
                btnSubmit.Enabled = false;
                MessageBox.Show("Unable to load request. Please try again.");
            }
        }

        // UPDATE EXISTING REQUEST
        private void UpdateRequest(DateTime residencyStart,
            string purpose, string remarks)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using var transaction = connection.BeginTransaction();
                    if (!UserSession.CheckActiveResident(this, connection, residentID, transaction))
                        return;

                    string query = @"
                        UPDATE dbo.CertificateRequests
                        SET ResidencyStart = @ResidencyStart,
                            Purpose = @Purpose,
                            AdditionalRemarks = @AdditionalRemarks
                        WHERE ReferenceID = @ReferenceID
                        AND ResidentID = @ResidentID
                        AND CertificateType = 'Certificate of Residency'
                        AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@ResidencyStart", residencyStart);
                        command.Parameters.AddWithValue("@Purpose", purpose);
                        command.Parameters.AddWithValue("@AdditionalRemarks", remarks);
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        int updated = command.ExecuteNonQuery();
                        transaction.Commit();
                        if (updated == 1)
                        {
                            btnSubmit.Enabled = false;

                            RequestSubmissionSummaryForm.ShowSaved(this, editReferenceID, isEdit: true);

                            ReturnAfterSuccess();
                        }
                        else
                        {
                            MessageBox.Show("Only pending requests can be edited.");
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update request. Please try again.");
            }
        }

        public CertificateOfResidencyControl(int residentID) : this()
        {
            this.residentID = residentID;
            LoadResidentInformation();

            dtpResidencyStart_ValueChanged(this, EventArgs.Empty);
        }

        private void LoadResidentInformation()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT FullName, Address, ContactNumber, DateOfBirth
                                     FROM dbo.Residents
                                     WHERE ResidentID = @ResidentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                birthDate = reader["DateOfBirth"] as DateTime?;
                                txtFullName.Text = reader["FullName"].ToString();
                                txtAddress.Text = reader["Address"].ToString();
                                txtContactNumber.Text = reader["ContactNumber"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not load resident information. Please try again.");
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

        private bool isSubmitting;

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (isSubmitting || !btnSubmit.Enabled)
                return;

            isSubmitting = true;
            try
            {
                ReviewAndSaveRequest();
            }
            finally
            {
                isSubmitting = false;
            }
        }

        private bool ValidateRequest()
        {
            if (residentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return false;
            }

            if (txtRemarks.Text.Trim().Length > 1000)
            {
                MessageBox.Show("Remarks must be 1,000 characters or fewer.");
                return false;
            }

            // Validate personal information
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Your name, address, and contact number are required for this certificate.");
                return false;
            }

            // Validate residency date
            if (birthDate == null || birthDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Please save a valid date of birth in your profile before requesting this certificate.");
                return false;
            }

            if (dtpResidencyStart.Value.Date > DateTime.Today || dtpResidencyStart.Value.Date < birthDate.Value.Date)
            {
                MessageBox.Show("Please enter a valid residency start date.");
                dtpResidencyStart.Focus();
                return false;
            }

            // Validate purpose
            if (cmbPurpose.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your purpose of request.");
                cmbPurpose.Focus();
                return false;
            }

            if (cmbPurpose.Text == "Other" && txtOtherPurpose.Text.Trim().Length > 200)
            {
                MessageBox.Show("Purpose must be 200 characters or fewer.");
                txtOtherPurpose.Focus();
                return false;
            }

            if (cmbPurpose.Text == "Other" && string.IsNullOrWhiteSpace(txtOtherPurpose.Text))
            {
                MessageBox.Show("Please specify your purpose of request.");
                txtOtherPurpose.Focus();
                return false;
            }

            return true;
        }

        private void ReviewAndSaveRequest()
        {
            if (!ValidateRequest())
                return;

            string certificateType = "Certificate of Residency";
            string remarks = txtRemarks.Text.Trim();
            // Prepare request values
            DateTime residencyStart = dtpResidencyStart.Value.Date;
            string purpose = cmbPurpose.Text;

            if (purpose == "Other")
            {
                purpose = txtOtherPurpose.Text.Trim();
            }

            // Edit existing request
            if (!RequestSubmissionSummaryForm.Review(this, certificateType, editReferenceID,
                ("Full name", txtFullName.Text.Trim()),
                ("Address", txtAddress.Text.Trim()),
                ("Contact number", txtContactNumber.Text.Trim()),
                ("Resident since", residencyStart.ToString("MMMM d, yyyy")),
                ("Purpose", purpose),
                ("Remarks", remarks)))
                return;

            if (!ValidateRequest())
                return;

            if (editReferenceID != "")
            {
                UpdateRequest(residencyStart, purpose, remarks);
                return;
            }

            // Prepare new request
            string status = "Pending";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, residentID, transaction))
                            return;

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
                            AdditionalRemarks, ResidencyStart)

                            OUTPUT INSERTED.RequestID

                            SELECT ResidentID, @CertificateType, @DateRequested, @Status,
                            @Purpose, @AdditionalRemarks, @ResidencyStart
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
                            command.Parameters.AddWithValue("@ResidencyStart", residencyStart);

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

                        RequestSubmissionSummaryForm.ShowSaved(this, referenceID);

                        ReturnAfterSuccess();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Could not submit request. Please try again.");
            }
        }

        private void dtpResidencyStart_ValueChanged(object sender, EventArgs e)
        {
            DateTime startDate = dtpResidencyStart.Value.Date;
            DateTime today = DateTime.Today;

            if (startDate > today)
            {
                txtLengthOfResidency.Clear();
                return;
            }

            int years = today.Year - startDate.Year;

            if (startDate.AddYears(years) > today)
            {
                years--;
            }

            DateTime anniversary = startDate.AddYears(years);

            int months = (today.Year - anniversary.Year) * 12 + today.Month - anniversary.Month;

            if (anniversary.AddMonths(months) > today)
            {
                months--;
            }

            txtLengthOfResidency.Text = years + " year(s), " + months + " month(s)";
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
        private void ConfigureLayout()
        {
            ResponsiveLayout.ConfigureCertificate(this, pnlHeader, lblTitle, lblRequiredInstruction, pnlContent, 677);
        }
    }
}
