using Barangay_E_Service_System.FORMS.Resident;
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    public partial class CertificateForBusinessControl : UserControl
    {
        private int residentID;
        private string editReferenceID = "";
        private int editRequestID;

        private List<string> selectedFiles = new List<string>();
        private List<int> existingDocumentIDs = new List<int>();
        private List<int> removedDocumentIDs = new List<int>();
        public CertificateForBusinessControl()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        public CertificateForBusinessControl(int residentID) : this()
        {
            this.residentID = residentID;
            LoadResidentInformation();
        }

        public CertificateForBusinessControl(int residentID, string referenceID)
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

                    string query = @"SELECT FullName, Address, ContactNumber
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

        private void LoadExistingRequest()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT RequestID, BusinessName,
                             BusinessAddress, BusinessNature,
                             ApplicationType, OwnershipType,
                             AdditionalRemarks
                             FROM dbo.CertificateRequests
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND CertificateType = 'Barangay Business Clearance'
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

                                txtBusinessName.Text = reader["BusinessName"].ToString();

                                txtBusinessAddress.Text = reader["BusinessAddress"].ToString();

                                cmbApplicationType.SelectedItem = reader["ApplicationType"].ToString();

                                string businessNature = reader["BusinessNature"].ToString();

                                if (cmbBusinessNature.Items.Contains(businessNature))
                                {
                                    cmbBusinessNature.SelectedItem = businessNature;
                                }
                                else
                                {
                                    cmbBusinessNature.SelectedItem = "Other";
                                    txtOtherBusinessNature.Text = businessNature;
                                }

                                string ownershipType = reader["OwnershipType"].ToString();

                                if (cmbOwnershipType.Items.Contains(ownershipType))
                                {
                                    cmbOwnershipType.SelectedItem = ownershipType;
                                }
                                else
                                {
                                    cmbOwnershipType.SelectedItem = "Other";
                                    txtOtherOwnershipType.Text = ownershipType;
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

        private void UpdateRequest()
        {
            string businessNature = cmbBusinessNature.Text;
            string ownershipType = cmbOwnershipType.Text;

            if (businessNature == "Other")
            {
                businessNature = txtOtherBusinessNature.Text.Trim();
            }

            if (ownershipType == "Other")
            {
                ownershipType = txtOtherOwnershipType.Text.Trim();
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

                        // Update business information
                        string query = @"UPDATE dbo.CertificateRequests
                                 SET BusinessName = @BusinessName,
                                     BusinessAddress = @BusinessAddress,
                                     BusinessNature = @BusinessNature,
                                     ApplicationType = @ApplicationType,
                                     OwnershipType = @OwnershipType,
                                     AdditionalRemarks = @AdditionalRemarks
                                 WHERE RequestID = @RequestID
                                 AND ReferenceID = @ReferenceID
                                 AND ResidentID = @ResidentID
                                 AND CertificateType = 'Barangay Business Clearance'
                                 AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@BusinessName", txtBusinessName.Text.Trim());
                            command.Parameters.AddWithValue("@BusinessAddress", txtBusinessAddress.Text.Trim());
                            command.Parameters.AddWithValue("@BusinessNature", businessNature);
                            command.Parameters.AddWithValue("@ApplicationType", cmbApplicationType.Text);
                            command.Parameters.AddWithValue("@OwnershipType", ownershipType);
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
                        CertificateDocumentStorage.SaveSupportingDocuments(
                            connection, transaction, editRequestID, selectedFiles);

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

            // Validate business name
            if (string.IsNullOrWhiteSpace(txtBusinessName.Text))
            {
                MessageBox.Show("Please enter your business name.");
                txtBusinessName.Focus();
                return false;
            }

            // Validate business address
            if (string.IsNullOrWhiteSpace(txtBusinessAddress.Text))
            {
                MessageBox.Show("Please enter your business address.");
                txtBusinessAddress.Focus();
                return false;
            }

            // Validate nature of business
            if (cmbBusinessNature.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the nature of your business.");
                cmbBusinessNature.Focus();
                return false;
            }

            if (cmbBusinessNature.Text == "Other" && string.IsNullOrWhiteSpace(txtOtherBusinessNature.Text))
            {
                MessageBox.Show("Please specify the nature of your business.");
                txtOtherBusinessNature.Focus();
                return false;
            }

            // Validate application type
            if (cmbApplicationType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your application type.");
                cmbApplicationType.Focus();
                return false;
            }

            // Validate ownership type
            if (cmbOwnershipType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your ownership type.");
                cmbOwnershipType.Focus();
                return false;
            }

            if (cmbOwnershipType.Text == "Other" && string.IsNullOrWhiteSpace(txtOtherOwnershipType.Text))
            {
                MessageBox.Show("Please specify your ownership type.");
                txtOtherOwnershipType.Focus();
                return false;
            }

            return CertificateDocumentStorage.ValidateDocuments(this, selectedFiles);
        }

        private void ReviewAndSaveRequest()
        {
            if (!ValidateRequest())
                return;

            string certificateType = "Barangay Business Clearance";
            string remarks = txtRemarks.Text.Trim();
            // Prepare request values
            string businessName = txtBusinessName.Text.Trim();
            string businessAddress = txtBusinessAddress.Text.Trim();
            string businessNature = cmbBusinessNature.Text;
            string applicationType = cmbApplicationType.Text;
            string ownershipType = cmbOwnershipType.Text;
            string purpose = "Business Clearance";
            string status = "Pending";

            if (businessNature == "Other")
            {
                businessNature = txtOtherBusinessNature.Text.Trim();
            }

            if (ownershipType == "Other")
            {
                ownershipType = txtOtherOwnershipType.Text.Trim();
            }

            // Validate database field lengths
            if (businessName.Length > 200 ||
                businessAddress.Length > 255 ||
                businessNature.Length > 100 ||
                applicationType.Length > 30 ||
                ownershipType.Length > 100 ||
                remarks.Length > 500)
            {
                MessageBox.Show("One or more fields exceed the allowed character limit.");
                return;
            }

            // Check if editing an existing request
            if (!RequestSubmissionSummaryForm.Review(this, certificateType, editReferenceID,
                ("Full name", txtFullName.Text.Trim()),
                ("Address", txtAddress.Text.Trim()),
                ("Contact number", txtContactNumber.Text.Trim()),
                ("Business name", businessName),
                ("Business address", businessAddress),
                ("Business nature", businessNature),
                ("Application type", applicationType),
                ("Ownership type", ownershipType),
                ("Purpose", purpose),
                ("Remarks", remarks),
                ("Supporting documents", RequestSubmissionSummaryForm.FileNames(lstSupportingDocuments))))
                return;

            if (!ValidateRequest())
                return;

            if (editReferenceID != "")
            {
                UpdateRequest();
                return;
            }

            // Submit a new request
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

                        string insertQuery = @"INSERT INTO dbo.CertificateRequests
                    (ResidentID, CertificateType, DateRequested, Status,
                    Purpose, AdditionalRemarks, BusinessName,
                    BusinessAddress, BusinessNature,
                    ApplicationType, OwnershipType)

                    OUTPUT INSERTED.RequestID

                    SELECT ResidentID, @CertificateType, @DateRequested, @Status,
                    @Purpose, @AdditionalRemarks, @BusinessName,
                    @BusinessAddress, @BusinessNature,
                    @ApplicationType, @OwnershipType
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
                            command.Parameters.AddWithValue("@BusinessName", businessName);
                            command.Parameters.AddWithValue("@BusinessAddress", businessAddress);
                            command.Parameters.AddWithValue("@BusinessNature", businessNature);
                            command.Parameters.AddWithValue("@ApplicationType", applicationType);
                            command.Parameters.AddWithValue("@OwnershipType", ownershipType);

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
                        CertificateDocumentStorage.SaveSupportingDocuments(
                            connection, transaction, requestID, selectedFiles);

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

        private void cmbOwnershipType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOwnershipType.Text == "Other")
            {
                txtOtherOwnershipType.Visible = true;
                lblOtherOwnershipType.Visible = true;
            }
            else
            {
                txtOtherOwnershipType.Visible = false;
                lblOtherOwnershipType.Visible = false;
                txtOtherOwnershipType.Clear();
            }
        }

        private void cmbBusinessNature_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBusinessNature.Text == "Other")
            {
                txtOtherBusinessNature.Visible = true;
                lblOtherBusinessNature.Visible = true;
            }
            else
            {
                txtOtherBusinessNature.Visible = false;
                lblOtherBusinessNature.Visible = false;
                txtOtherBusinessNature.Clear();
            }
        }

        private void btnBrowseDocuments_Click(object sender, EventArgs e)
        {
            CertificateDocumentStorage.SelectDocuments(this, selectedFiles, lstSupportingDocuments);
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.ConfigureCertificate(this, pnlHeader, lblTitle, lblRequiredInstruction, pnlContent, 687, btnRemoveDocument);
        }
    }
}
