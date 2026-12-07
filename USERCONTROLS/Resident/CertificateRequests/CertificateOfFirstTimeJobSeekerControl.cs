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
        }

        public CertificateOfFirstTimeJobSeekerControl(int residentID) : this()
        {
            this.residentID = residentID;

            txtPurpose.Text = "First-Time Employment";

            LoadResidentInformation();

            dtpResidencyStart_ValueChanged(this, EventArgs.Empty);
        }
        public CertificateOfFirstTimeJobSeekerControl(int residentID, string referenceID): this(residentID)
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

                                if (reader["ResidencyStart"] != DBNull.Value)
                                {
                                    dtpResidencyStart.Value =
                                        Convert.ToDateTime(reader["ResidencyStart"]);
                                }

                                string education =
                                    reader["EducationalAttainment"].ToString();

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

                                txtRemarks.Text =
                                    reader["AdditionalRemarks"].ToString();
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
                                existingDocumentIDs.Add(
                                    Convert.ToInt32(reader["DocumentID"]));

                                lstSupportingDocuments.Items.Add(
                                    reader["FileName"].ToString());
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
                                     WHERE ResidentID = @ResidentID
                                     AND IsProfileComplete = 1";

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
                                    birthDate = Convert.ToDateTime(reader["DateOfBirth"]);

                                    txtDateOfBirth.Value = birthDate;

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

        private void UpdateRequest()
        {
            string citizenship = cmbCitizenship.Text;
            string education = cmbEducationalAttainment.Text;

            if (citizenship == "Other")
            {
                citizenship = txtOtherCitizenship.Text.Trim();
            }

            if (education == "Other")
            {
                education = txtOtherEducationalAttainment.Text.Trim();
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Update certificate information
                        string query = @"UPDATE dbo.CertificateRequests
                                 SET Citizenship = @Citizenship,
                                     ResidencyStart = @ResidencyStart,
                                     EducationalAttainment = @EducationalAttainment,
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

                            string documentQuery = @"INSERT INTO dbo.CertificateSupportingDocuments
                                            (RequestID, FileName, FileData)
                                            VALUES
                                            (@RequestID, @FileName, @FileData)";

                            using (SqlCommand command = new SqlCommand(documentQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@RequestID", editRequestID);
                                command.Parameters.AddWithValue("@FileName", fileName);

                                command.Parameters.Add(
                                    "@FileData", SqlDbType.VarBinary, -1).Value = fileData;

                                command.ExecuteNonQuery();
                            }
                        }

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
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter =
                        "Supporting Documents|*.pdf;*.jpg;*.jpeg;*.png";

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

                                lstSupportingDocuments.Items.Add(
                                    Path.GetFileName(file));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not select documents: " + ex.Message);
            }
        }


        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validate personal information
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtAge.Text) ||
                birthDate == DateTime.MinValue ||
                birthDate.Date > DateTime.Today ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Resident information is incomplete.");
                return;
            }

            // Validate citizenship
            if (cmbCitizenship.SelectedIndex == -1)
            {
                MessageBox.Show("Please select your citizenship.");
                cmbCitizenship.Focus();
                return;
            }

            if (cmbCitizenship.Text != "Filipino")
            {
                MessageBox.Show("This certificate is available to Filipino citizens.");
                cmbCitizenship.Focus();
                return;
            }

            // Validate residency date
            DateTime residencyStart = dtpResidencyStart.Value.Date;

            if (residencyStart > DateTime.Today ||
                residencyStart < birthDate.Date)
            {
                MessageBox.Show("Please enter a valid residency start date.");
                dtpResidencyStart.Focus();
                return;
            }

            // Check minimum six months of residency
            if (residencyStart.AddMonths(6) > DateTime.Today)
            {
                MessageBox.Show("You must have resided in this barangay for at least six months.");
                return;
            }

            // Validate other educational attainment
            if (cmbEducationalAttainment.Text == "Other" &&
                string.IsNullOrWhiteSpace(txtOtherEducationalAttainment.Text))
            {
                MessageBox.Show("Please specify your educational attainment.");
                txtOtherEducationalAttainment.Focus();
                return;
            }
            // Prepare request values
            string certificateType = "Certificate of First-Time Job Seeker";
            string citizenship = cmbCitizenship.Text;
            string education = cmbEducationalAttainment.Text;
            string purpose = "First-Time Employment";
            string remarks = txtRemarks.Text.Trim();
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
            if (editReferenceID != "")
            {
                UpdateRequest();
                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        // Insert certificate request
                        string insertQuery = @"INSERT INTO dbo.CertificateRequests
                            (ResidentID, CertificateType, Status,
                            Purpose, AdditionalRemarks, Citizenship,
                            ResidencyStart, EducationalAttainment)

                            OUTPUT INSERTED.RequestID

                            SELECT ResidentID, @CertificateType, @Status,
                            @Purpose, @AdditionalRemarks, @Citizenship,
                            @ResidencyStart, @EducationalAttainment
                            FROM dbo.Residents
                            WHERE ResidentID = @ResidentID
                            AND IsProfileComplete = 1";

                        int requestID;

                        using (SqlCommand command = new SqlCommand(insertQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ResidentID", residentID);
                            command.Parameters.AddWithValue("@CertificateType", certificateType);
                            command.Parameters.AddWithValue("@Status", status);
                            command.Parameters.AddWithValue("@Purpose", purpose);
                            command.Parameters.AddWithValue("@AdditionalRemarks", remarks);
                            command.Parameters.AddWithValue("@Citizenship", citizenship);
                            command.Parameters.AddWithValue("@ResidencyStart", residencyStart);
                            command.Parameters.AddWithValue("@EducationalAttainment", education);

                            object result = command.ExecuteScalar();

                            if (result == null)
                            {
                                MessageBox.Show("Please complete your profile first.");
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

                            string documentQuery = @"INSERT INTO dbo.CertificateSupportingDocuments
                                (RequestID, FileName, FileData)
                                VALUES (@RequestID, @FileName, @FileData)";

                            using (SqlCommand command = new SqlCommand(documentQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue("@RequestID", requestID);
                                command.Parameters.AddWithValue("@FileName", fileName);

                                command.Parameters.Add(
                                    "@FileData", SqlDbType.VarBinary, -1).Value = fileData;

                                command.ExecuteNonQuery();
                            }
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
                        btnBrowseDocuments.Enabled = false;
                        btnRemoveDocument.Enabled = false;

                        MessageBox.Show("Request submitted successfully!\nReference ID: "
                                        + referenceID);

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
                    mainForm.ShowResidentDashboardContent(
                        new ResidentHomeContentControl(residentID.ToString()));
                }
                else
                {
                    mainForm.ShowResidentDashboardContent(
                        new ResidentCertificateControl(residentID.ToString()));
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

            int months = (today.Year - anniversary.Year) * 12
                         + today.Month - anniversary.Month;

            if (anniversary.AddMonths(months) > today)
            {
                months--;
            }

            txtLengthOfResidency.Text = years + " year(s), "
                                        + months + " month(s)";
        }
    }
}
