using Barangay_E_Service_System.FORMS.Resident;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    public partial class CertificateOfFirstTimeJobSeekerControl : UserControl
    {
        private int residentID;
        private DateTime birthDate;

        private string editReferenceID = "";
        private int editRequestID;

        private List<string> selectedFiles = new List<string>();
        private List<int> existingDocumentIDs = new List<int>();
        private List<int> removedDocumentIDs = new List<int>();
        public CertificateOfFirstTimeJobSeekerControl()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        public CertificateOfFirstTimeJobSeekerControl(int residentID) : this()
        {
            this.residentID = residentID;

            txtPurpose.Text = "First-Time Employment";

            LoadResidentInformation();

            dtpResidencyStart_ValueChanged(this, EventArgs.Empty);
        }
        public CertificateOfFirstTimeJobSeekerControl(int residentID, string referenceID) : this(residentID)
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

                    string query = @"SELECT RequestID, Citizenship,
                             ResidencyStart, EducationalAttainment,
                             AdditionalRemarks
                             FROM dbo.CertificateRequests
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND CertificateType = 'Certificate of First-Time Job Seeker'
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);
                        command.Parameters.AddWithValue("@ResidentID", residentID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                editRequestID = Convert.ToInt32(reader["RequestID"]);

                                string citizenship = reader["Citizenship"].ToString();

                                if (cmbCitizenship.Items.Contains(citizenship))
                                {
                                    cmbCitizenship.SelectedItem = citizenship;
                                }
                                else
                                {
                                    cmbCitizenship.SelectedItem = "Other";
                                    txtOtherCitizenship.Text = citizenship;
                                }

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

                                string education = reader["EducationalAttainment"].ToString();

                                if (education == "")
                                {
                                    cmbEducationalAttainment.SelectedIndex = -1;
                                }
                                else if (cmbEducationalAttainment.Items.Contains(education))
                                {
                                    cmbEducationalAttainment.SelectedItem = education;
                                }
                                else
                                {
                                    cmbEducationalAttainment.SelectedItem = "Other";
                                    txtOtherEducationalAttainment.Text = education;
                                }

                                txtRemarks.Text = reader["AdditionalRemarks"].ToString();
                            }
                            else
                            {
                                btnSubmit.Enabled = false;
                                MessageBox.Show("Pending request not found.");
                                return;
                            }
                        }
                    }

                    // Load existing supporting documents
                    string documentQuery = @"SELECT DocumentID, FileName
                                     FROM dbo.CertificateSupportingDocuments
                                     WHERE RequestID = @RequestID
                                     ORDER BY DocumentID";

                    using (SqlCommand command = new SqlCommand(documentQuery, connection))
                    {
                        command.Parameters.AddWithValue("@RequestID", editRequestID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                existingDocumentIDs.Add(Convert.ToInt32(reader["DocumentID"]));

                                lstSupportingDocuments.Items.Add(reader["FileName"].ToString());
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

                                if (reader["DateOfBirth"] != DBNull.Value)
                                {
                                    SetBirthDate(Convert.ToDateTime(reader["DateOfBirth"]));
                                    txtDateOfBirth.Value = birthDate;
                                }
                                else
                                {
                                    EnableBirthDateEntry();
                                }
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

        private void EnableBirthDateEntry()
        {
            txtDateOfBirth.Value = DateTime.Today;
            txtDateOfBirth.MaxDate = DateTime.Today;
            txtDateOfBirth.CustomFormat = "'Select date of birth'";
            txtDateOfBirth.Format = DateTimePickerFormat.Custom;
            txtDateOfBirth.Enabled = true;
            txtDateOfBirth.TabStop = true;
            txtDateOfBirth.ValueChanged += txtDateOfBirth_ValueChanged;
        }

        private void txtDateOfBirth_ValueChanged(object? sender, EventArgs e)
        {
            txtDateOfBirth.Format = DateTimePickerFormat.Short;
            SetBirthDate(txtDateOfBirth.Value);
            dtpResidencyStart_ValueChanged(this, EventArgs.Empty);
        }

        private void SetBirthDate(DateTime value)
        {
            birthDate = value.Date;
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

            if (birthDate > today.AddYears(-age))
            {
                age--;
            }

            txtAge.Text = age.ToString();
        }

        // SAVE SUPPORTING DOCUMENTS
        private void SaveSupportingDocuments(SqlConnection connection, SqlTransaction transaction, int requestID)
        {
            CertificateDocumentStorage.SaveSupportingDocuments(connection, transaction, requestID, selectedFiles);
        }

        private void UpdateRequest(string citizenship, string education)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, residentID, transaction))
                            return;

                        // Update certificate information
                        string query = @"UPDATE dbo.CertificateRequests
                                 SET Citizenship = @Citizenship,
                                     ResidencyStart = @ResidencyStart,
                                     EducationalAttainment = @EducationalAttainment,
                                     EligibilityConfirmed = 1,
                                     AdditionalRemarks = @AdditionalRemarks
                                 WHERE RequestID = @RequestID
                                 AND ReferenceID = @ReferenceID
                                 AND ResidentID = @ResidentID
                                 AND CertificateType = 'Certificate of First-Time Job Seeker'
                                 AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Citizenship", citizenship);
                            command.Parameters.AddWithValue("@ResidencyStart", dtpResidencyStart.Value.Date);
                            command.Parameters.AddWithValue("@EducationalAttainment", education);
                            command.Parameters.AddWithValue("@AdditionalRemarks", txtRemarks.Text.Trim());
                            command.Parameters.AddWithValue("@RequestID", editRequestID);
                            command.Parameters.AddWithValue("@ReferenceID", editReferenceID);
                            command.Parameters.AddWithValue("@ResidentID", residentID);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show("Only pending requests can be edited.");
                                return;
                            }
                        }

                        // Delete removed supporting documents
                        foreach (int documentID in removedDocumentIDs)
                        {
                            string deleteQuery = @"DELETE FROM dbo.CertificateSupportingDocuments
                                           WHERE DocumentID = @DocumentID
                                           AND RequestID = @RequestID";

                            using (SqlCommand command = new SqlCommand(deleteQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@DocumentID", documentID);
                                command.Parameters.AddWithValue("@RequestID", editRequestID);

                                if (command.ExecuteNonQuery() != 1)
                                {
                                    throw new Exception("Unable to remove the supporting document.");
                                }
                            }
                        }

                        // Save newly selected supporting documents
                        SaveSupportingDocuments(connection, transaction, editRequestID);

                        transaction.Commit();

                        btnSubmit.Enabled = false;
                        btnBrowseDocuments.Enabled = false;
                        btnRemoveDocument.Enabled = false;

                        RequestSubmissionSummaryForm.ShowSaved(this, editReferenceID, isEdit: true);

                        ReturnAfterSuccess();
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update request. Please try again.");
            }
        }

        private void btnRemoveDocument_Click(object sender, EventArgs e)
        {
            int index = lstSupportingDocuments.SelectedIndex;

            if (index == -1)
            {
                return;
            }

            if (index < existingDocumentIDs.Count)
            {
                removedDocumentIDs.Add(existingDocumentIDs[index]);
                existingDocumentIDs.RemoveAt(index);
            }
            else
            {
                selectedFiles.RemoveAt(index - existingDocumentIDs.Count);
            }

            lstSupportingDocuments.Items.RemoveAt(index);
        }
        private void btnBrowseDocuments_Click(object sender, EventArgs e)
        {
            CertificateDocumentStorage.SelectDocuments(this, selectedFiles, lstSupportingDocuments);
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

        private bool ValidateRequest(DateTime residencyStart)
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

            if (birthDate == DateTime.MinValue || birthDate > DateTime.Today)
            {
                MessageBox.Show("Please select a valid date of birth for this request.");
                txtDateOfBirth.Focus();
                return false;
            }

            // Validate citizenship
            if (cmbCitizenship.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your citizenship.");
                cmbCitizenship.Focus();
                return false;
            }

            if (cmbCitizenship.Text != "Filipino")
            {
                MessageBox.Show("This certificate is available to Filipino citizens.");
                cmbCitizenship.Focus();
                return false;
            }

            // Validate residency date

            if (residencyStart > DateTime.Today || residencyStart < birthDate.Date)
            {
                MessageBox.Show("Please enter a valid residency start date.");
                dtpResidencyStart.Focus();
                return false;
            }

            // Check minimum six months of residency
            if (residencyStart.AddMonths(6) > DateTime.Today)
            {
                MessageBox.Show("You must have resided in this barangay for at least six months.");
                return false;
            }

            if (cmbEducationalAttainment.SelectedIndex < 0)
            {
                MessageBox.Show("Please select your educational attainment.");
                cmbEducationalAttainment.Focus();
                return false;
            }

            // Validate other educational attainment
            if (cmbEducationalAttainment.Text == "Other" &&
                string.IsNullOrWhiteSpace(txtOtherEducationalAttainment.Text))
            {
                MessageBox.Show("Please specify your educational attainment.");
                txtOtherEducationalAttainment.Focus();
                return false;
            }

            return CertificateDocumentStorage.ValidateDocuments(this, selectedFiles);
        }

        private void ReviewAndSaveRequest()
        {
            DateTime residencyStart = dtpResidencyStart.Value.Date;
            if (!ValidateRequest(residencyStart))
                return;

            string certificateType = "Certificate of First-Time Job Seeker";
            string remarks = txtRemarks.Text.Trim();
            // Prepare request values
            string citizenship = cmbCitizenship.Text;
            string education = cmbEducationalAttainment.Text;
            string purpose = "First-Time Employment";
            string status = "Pending";

            if (education == "Other")
            {
                education = txtOtherEducationalAttainment.Text.Trim();
            }

            if (education.Length > 100)
            {
                MessageBox.Show("Educational attainment must not exceed 100 characters.");
                return;
            }
            if (!RequestSubmissionSummaryForm.Review(this, certificateType, editReferenceID,
                ("Full name", txtFullName.Text.Trim()),
                ("Address", txtAddress.Text.Trim()),
                ("Contact number", txtContactNumber.Text.Trim()),
                ("Date of birth", birthDate.ToString("MMMM d, yyyy")),
                ("Age", txtAge.Text),
                ("Citizenship", citizenship),
                ("Resident since", residencyStart.ToString("MMMM d, yyyy")),
                ("Educational attainment", education),
                ("Eligibility declaration", "By confirming, I declare that I am actively seeking employment for the first time and have not already used this benefit."),
                ("Purpose", purpose),
                ("Remarks", remarks),
                ("Supporting documents", RequestSubmissionSummaryForm.FileNames(lstSupportingDocuments))))
                return;

            if (!ValidateRequest(residencyStart))
                return;

            if (editReferenceID != "")
            {
                UpdateRequest(citizenship, education);
                return;
            }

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
                            (ResidentID, CertificateType, DateRequested, Status,
                            Purpose, AdditionalRemarks, Citizenship,
                            ResidencyStart, EducationalAttainment, EligibilityConfirmed)

                            OUTPUT INSERTED.RequestID

                            SELECT ResidentID, @CertificateType, @DateRequested, @Status,
                            @Purpose, @AdditionalRemarks, @Citizenship,
                            @ResidencyStart, @EducationalAttainment, 1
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
                            command.Parameters.AddWithValue("@Citizenship", citizenship);
                            command.Parameters.AddWithValue("@ResidencyStart", residencyStart);
                            command.Parameters.AddWithValue("@EducationalAttainment", education);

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

                        // Save supporting documents
                        SaveSupportingDocuments(connection, transaction, requestID);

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
                        btnBrowseDocuments.Enabled = false;
                        btnRemoveDocument.Enabled = false;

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

        private void cmbCitizenship_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCitizenship.Text == "Other")
            {
                txtOtherCitizenship.Visible = true;
                lblOtherCitizenship.Visible = true;
            }
            else
            {
                txtOtherCitizenship.Visible = false;
                lblOtherCitizenship.Visible = false;
                txtOtherCitizenship.Clear();
            }
        }

        private void cmbEducationalAttainment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEducationalAttainment.Text == "Other")
            {
                txtOtherEducationalAttainment.Visible = true;
                lblOtherEducationalAttainment.Visible = true;
            }
            else
            {
                txtOtherEducationalAttainment.Visible = false;
                lblOtherEducationalAttainment.Visible = false;
                txtOtherEducationalAttainment.Clear();
            }
        }

        private void dtpResidencyStart_ValueChanged(object sender, EventArgs e)
        {
            DateTime startDate = dtpResidencyStart.Value.Date;
            DateTime today = DateTime.Today;

            if (startDate > today ||
                (birthDate != DateTime.MinValue && startDate < birthDate.Date))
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
        private void ConfigureLayout()
        {
            ResponsiveLayout.ConfigureCertificate(this, pnlHeader, lblTitle, lblRequiredInstruction, pnlContent, 930);
        }

        private void lblAddress_Click(object sender, EventArgs e)
        {

        }
    }
}
