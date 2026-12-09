using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    public partial class CertificateOfGoodMoralCharacterControl : UserControl
    {
        private int residentID;
        private string editReferenceID = "";
        private int editRequestID;

        private List<string> selectedFiles = new List<string>();
        private List<int> existingDocumentIDs = new List<int>();
        private List<int> removedDocumentIDs = new List<int>();

        public CertificateOfGoodMoralCharacterControl()
        {
            InitializeComponent();
        }
        public CertificateOfGoodMoralCharacterControl(int residentID) : this()
        {
            this.residentID = residentID;
            LoadResidentInformation();
        }
        public CertificateOfGoodMoralCharacterControl(int residentID, string referenceID) : this(residentID)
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

                    string query = @"SELECT RequestID, Purpose, AdditionalRemarks
                             FROM dbo.CertificateRequests
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND CertificateType = 'Certificate of Good Moral Character'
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
            catch (Exception ex)
            {
                btnSubmit.Enabled = false;
                MessageBox.Show("Unable to load request: " + ex.Message);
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

        private void btnBrowseDocuments_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Supporting Documents|*.pdf;*.jpg;*.jpeg;*.png";
                openFileDialog.Multiselect = true;

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in openFileDialog.FileNames)
                    {
                        string extension = Path.GetExtension(file).ToLower();

                        if (extension != ".pdf" &&
                            extension != ".jpg" &&
                            extension != ".jpeg" &&
                            extension != ".png")
                        {
                            MessageBox.Show("Please select a PDF, JPG, or PNG file.");
                            continue;
                        }

                        FileInfo fileInfo = new FileInfo(file);

                        if (fileInfo.Length > 5 * 1024 * 1024)
                        {
                            MessageBox.Show("Each file must not exceed 5 MB.");
                            continue;
                        }

                        if (!selectedFiles.Contains(file))
                        {
                            selectedFiles.Add(file);

                            lstSupportingDocuments.Items.Add(Path.GetFileName(file));
                        }
                    }
                }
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

        // SAVE SUPPORTING DOCUMENTS
        private void SaveSupportingDocuments(SqlConnection connection,
            SqlTransaction transaction, int requestID)
        {
            string query = @"
                INSERT INTO dbo.CertificateSupportingDocuments
                (RequestID, FileName, FileData)
                VALUES (@RequestID, @FileName, @FileData)";

            foreach (string file in selectedFiles)
            {
                FileInfo fileInfo = new FileInfo(file);

                if (fileInfo.Length > 5 * 1024 * 1024)
                {
                    throw new Exception("Each file must not exceed 5 MB.");
                }

                string fileName = Path.GetFileName(file);
                byte[] fileData = File.ReadAllBytes(file);

                if (fileData.Length > 5 * 1024 * 1024)
                {
                    throw new Exception("Each file must not exceed 5 MB.");
                }

                using (SqlCommand command = new SqlCommand(
                    query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@RequestID", requestID);
                    command.Parameters.AddWithValue("@FileName", fileName);

                    command.Parameters.Add("@FileData",
                        SqlDbType.VarBinary, -1).Value = fileData;

                    command.ExecuteNonQuery();
                }
            }
        }

        private void UpdateRequest(string purpose)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Update request information
                        string query = @"UPDATE dbo.CertificateRequests
                                 SET Purpose = @Purpose,
                                     AdditionalRemarks = @AdditionalRemarks
                                 WHERE RequestID = @RequestID
                                 AND ReferenceID = @ReferenceID
                                 AND ResidentID = @ResidentID
                                 AND CertificateType = 'Certificate of Good Moral Character'
                                 AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@Purpose", purpose);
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

                        MessageBox.Show("Request updated successfully.");

                        ReturnAfterSuccess();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update request: " + ex.Message);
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
            string purpose = cmbPurpose.Text;

            if (purpose == "Other")
            {
                purpose = txtOtherPurpose.Text.Trim();
            }

            // Edit existing request
            if (editReferenceID != "")
            {
                UpdateRequest(purpose);
                return;
            }

            // Prepare new request
            string certificateType = "Certificate of Good Moral Character";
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
                            (ResidentID, CertificateType, DateRequested, Status,
                            Purpose, AdditionalRemarks)

                            OUTPUT INSERTED.RequestID

                            SELECT ResidentID, @CertificateType, @DateRequested,
                            @Status, @Purpose, @AdditionalRemarks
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
    }
}
