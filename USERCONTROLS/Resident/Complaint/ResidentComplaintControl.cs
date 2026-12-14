
using Barangay_E_Service_System.DATA;
using Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests;
using Microsoft.Data.SqlClient;
using Barangay_E_Service_System.FORMS.Resident;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentComplaintControl : UserControl
    {
        private string residentID = "";
        private readonly List<string> selectedFiles = new List<string>();
        private readonly List<int> existingEvidenceIDs = new List<int>();
        private readonly List<int> removedEvidenceIDs = new List<int>();
        private bool isSubmitting;
        private bool canEditComplaint = true;
        private string editReferenceID = "";

        public ResidentComplaintControl()
        {
            InitializeComponent();
            ConfigureLayout();

            dtpIncidentDate.MaxDate = DateTime.Today;
            dtpIncidentDate.Value = DateTime.Today;

            dtpIncidentTime.Value = DateTime.Now;
        }

        public ResidentComplaintControl(string resident) : this()
        {
            residentID = resident;
        }
        public ResidentComplaintControl(string residentID, string referenceID) : this(residentID)
        {
            editReferenceID = referenceID;

            lblWelcome.Text = "Edit Complaint";
            btnSubmitComplaint.Text = "Save Changes";

            LoadExistingComplaint();
        }
        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new ResidentHomeContentControl(residentID));
            }
        }

        private void LoadExistingComplaint()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    int complaintID;
                    string query = @"SELECT ComplaintID, Category, IncidentLocation,
                                    Description, IncidentDate
                             FROM dbo.Complaints
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", editReferenceID);

                        command.Parameters.AddWithValue("@ResidentID", Convert.ToInt32(residentID));

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                complaintID = reader.GetInt32(0);
                                LoadComplaintCategory(reader.GetString(reader.GetOrdinal("Category")));

                                txtIncidentLocation.Text = reader["IncidentLocation"].ToString();

                                txtDescription.Text = reader["Description"].ToString();

                                DateTime incidentDate = Convert.ToDateTime(reader["IncidentDate"]);

                                if (incidentDate.Date < dtpIncidentDate.MinDate.Date ||
                                    incidentDate.Date > dtpIncidentDate.MaxDate.Date)
                                {
                                    DisableComplaintEditing();
                                    MessageBox.Show("The saved incident date is invalid. Please contact the barangay office.");
                                    return;
                                }
                                dtpIncidentDate.Value = incidentDate.Date;
                                dtpIncidentTime.Value = DateTime.Today.Add(incidentDate.TimeOfDay);
                            }
                            else
                            {
                                DisableComplaintEditing();

                                MessageBox.Show("Only pending complaints can be edited.");
                                return;
                            }
                        }
                    }

                    LoadExistingEvidence(connection, complaintID);
                }
            }
            catch (Exception)
            {
                DisableComplaintEditing();

                MessageBox.Show("Unable to load complaint. Please try again.");
            }
        }

        private bool IsOtherCategorySelected => Equals(cmbCategory.SelectedItem, "Other");

        private void cmbCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool showOther = IsOtherCategorySelected;
            tlpCategory.SetColumnSpan(cmbCategory, showOther ? 1 : 2);
            cmbCategory.Margin = showOther ? new Padding(0, 0, 8, 0) : Padding.Empty;
            lblOtherCategory.Visible = showOther;
            txtOtherCategory.Visible = showOther;
        }

        private void LoadComplaintCategory(string category)
        {
            if (cmbCategory.Items.Contains(category))
            {
                cmbCategory.SelectedItem = category;
                return;
            }

            cmbCategory.SelectedItem = "Other";
            txtOtherCategory.Text = category;
        }

        private string GetComplaintCategory()
        {
            return IsOtherCategorySelected ? txtOtherCategory.Text.Trim() : (string?)cmbCategory.SelectedItem ?? string.Empty;
        }

        private bool HasEvidence => selectedFiles.Count > 0 || existingEvidenceIDs.Count > 0;

        private void UpdateSubmitButton()
        {
            btnSubmitComplaint.Enabled =
                canEditComplaint && !isSubmitting && chkAcknowledgment.Checked && HasEvidence;
        }

        private void chkAcknowledgment_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateSubmitButton();
        }

        private void LoadExistingEvidence(SqlConnection connection, int complaintID)
        {
            string query = @"SELECT EvidenceID, FileName FROM dbo.ComplaintEvidence
                             WHERE ComplaintID = @ComplaintID ORDER BY EvidenceID";

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ComplaintID", complaintID);
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        existingEvidenceIDs.Add(reader.GetInt32(0));
                        lstEvidence.Items.Add(reader.GetString(1));
                    }
                }
            }

            UpdateSubmitButton();
        }

        private void btnAttachEvidence_Click(object sender, EventArgs e)
        {
            CertificateDocumentStorage.SelectDocuments(this, selectedFiles, lstEvidence, evidence: true);
            UpdateSubmitButton();
        }

        private void lstEvidence_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnRemoveEvidence.Enabled = btnAttachEvidence.Enabled && lstEvidence.SelectedIndex >= 0;
        }

        private void btnRemoveEvidence_Click(object sender, EventArgs e)
        {
            int index = lstEvidence.SelectedIndex;
            if (index < 0)
            {
                return;
            }

            if (index < existingEvidenceIDs.Count)
            {
                removedEvidenceIDs.Add(existingEvidenceIDs[index]);
                existingEvidenceIDs.RemoveAt(index);
            }
            else
            {
                selectedFiles.RemoveAt(index - existingEvidenceIDs.Count);
            }

            lstEvidence.Items.RemoveAt(index);
            UpdateSubmitButton();
        }

        private void RemoveMarkedEvidence(SqlConnection connection, SqlTransaction transaction, int complaintID)
        {
            string query = @"DELETE FROM dbo.ComplaintEvidence
                             WHERE ComplaintID = @ComplaintID AND EvidenceID = @EvidenceID";

            foreach (int evidenceID in removedEvidenceIDs)
            {
                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.AddWithValue("@ComplaintID", complaintID);
                    command.Parameters.AddWithValue("@EvidenceID", evidenceID);
                    command.ExecuteNonQuery();
                }
            }
        }

        private void SaveRequiredEvidence(SqlConnection connection, SqlTransaction transaction, int complaintID)
        {
            RemoveMarkedEvidence(connection, transaction, complaintID);
            CertificateDocumentStorage.SaveComplaintEvidence(connection, transaction, complaintID, selectedFiles);

            // Check the rows in this transaction in case another edit changed the saved evidence.
            string query = @"SELECT COUNT(*) FROM dbo.ComplaintEvidence
                             WHERE ComplaintID = @ComplaintID";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@ComplaintID", complaintID);

                int count = (int)command.ExecuteScalar()!;
                if (selectedFiles.Count > 0 && count > CertificateDocumentStorage.MaxEvidenceFiles)
                    throw new IOException("A complaint can include up to 10 evidence files.");

                if (count == 0)
                {
                    throw new InvalidOperationException("Attach at least one supporting evidence file.");
                }
            }
        }

        private void DisableComplaintEditing()
        {
            canEditComplaint = false;
            chkAcknowledgment.Checked = false;
            chkAcknowledgment.Enabled = false;
            btnAttachEvidence.Enabled = false;
            btnRemoveEvidence.Enabled = false;
            UpdateSubmitButton();
        }

        // ADD COMPLAINT PARAMETERS
        private void AddComplaintParameters(SqlCommand command)
        {
            command.Parameters.AddWithValue("@ResidentID", Convert.ToInt32(residentID));
            command.Parameters.AddWithValue("@Category", GetComplaintCategory());
            command.Parameters.AddWithValue("@IncidentLocation", txtIncidentLocation.Text.Trim());
            command.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
            command.Parameters.AddWithValue("@IncidentDate", GetIncidentDateTime());
        }

        private void UpdateComplaint()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, Convert.ToInt32(residentID), transaction))
                            return;

                        string query = @"UPDATE dbo.Complaints
                                 SET Category = @Category,
                                     IncidentLocation = @IncidentLocation,
                                     Description = @Description,
                                     IncidentDate = @IncidentDate
                                 OUTPUT INSERTED.ComplaintID
                                 WHERE ReferenceID = @ReferenceID
                                 AND ResidentID = @ResidentID
                                 AND Status = 'Pending'";

                        int complaintID;
                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", editReferenceID);

                            AddComplaintParameters(command);

                            object? result = command.ExecuteScalar();
                            if (result == null)
                            {
                                transaction.Rollback();
                                DisableComplaintEditing();

                                MessageBox.Show("Only pending complaints can be edited.");
                                return;
                            }

                            complaintID = Convert.ToInt32(result);
                        }

                        // Update complaint category in request tracking
                        string trackingQuery = @"UPDATE dbo.AllResidentRequests
                                         SET RequestType = CAST(@RequestType AS varchar(100))
                                         WHERE ReferenceID = @ReferenceID
                                         AND Status = 'Pending'";

                        using (SqlCommand command = new SqlCommand(trackingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@RequestType", "Complaint: " + GetComplaintCategory());

                            command.Parameters.AddWithValue("@ReferenceID", editReferenceID);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show("Unable to update request tracking.");
                                return;
                            }
                        }

                        SaveRequiredEvidence(connection, transaction, complaintID);

                        transaction.Commit();
                    }
                }

                DisableComplaintEditing();

                RequestSubmissionSummaryForm.ShowSaved(this, editReferenceID, isEdit: true);
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to update complaint. Please try again.");
            }
        }
        // COMBINE INCIDENT DATE AND TIME
        private DateTime GetIncidentDateTime()
        {
            DateTime incidentDate = dtpIncidentDate.Value.Date;

            DateTime incidentDateTime = incidentDate
                .AddHours(dtpIncidentTime.Value.Hour)
                .AddMinutes(dtpIncidentTime.Value.Minute);

            return incidentDateTime;
        }

        // VALIDATE COMPLAINT
        private bool ValidateComplaint()
        {
            if (string.IsNullOrWhiteSpace(residentID))
            {
                MessageBox.Show("Please sign in again.");
                return false;
            }

            if (cmbCategory.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a complaint category.");
                cmbCategory.Focus();
                return false;
            }

            if (IsOtherCategorySelected && string.IsNullOrWhiteSpace(txtOtherCategory.Text))
            {
                MessageBox.Show("Please specify the complaint category.");
                txtOtherCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtIncidentLocation.Text))
            {
                MessageBox.Show("Please enter the incident location.");
                txtIncidentLocation.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Please describe the complaint.");
                txtDescription.Focus();
                return false;
            }

            if (GetComplaintCategory().Length > 89 || txtIncidentLocation.Text.Trim().Length > 200 ||
                txtDescription.Text.Trim().Length > 1000)
            {
                MessageBox.Show("Use up to 89 characters for the category, 200 for the location, and 1,000 for the description.");
                return false;
            }

            if (GetIncidentDateTime() > DateTime.Now)
            {
                MessageBox.Show("Incident date and time cannot be in the future.");

                return false;
            }

            return ValidateSubmissionRequirements();
        }

        private bool ValidateSubmissionRequirements()
        {
            if (!HasEvidence)
            {
                MessageBox.Show("Attach at least one supporting evidence file.");
                btnAttachEvidence.Focus();
                return false;
            }

            if (!chkAcknowledgment.Checked)
            {
                MessageBox.Show("Confirm that your information and evidence are truthful.");
                chkAcknowledgment.Focus();
                return false;
            }

            if (selectedFiles.Count > 0 && lstEvidence.Items.Count > CertificateDocumentStorage.MaxEvidenceFiles)
            {
                MessageBox.Show("You can attach up to 10 evidence files.");
                return false;
            }

            return CertificateDocumentStorage.ValidateDocuments(this, selectedFiles);
        }

        // SUBMIT COMPLAINT
        private void btnSubmitComplaint_Click(object sender, EventArgs e)
        {
            if (!canEditComplaint || isSubmitting)
            {
                return;
            }

            if (!ValidateComplaint())
            {
                return;
            }

            isSubmitting = true;
            UpdateSubmitButton();

            string referenceID = "";

            try
            {
                DateTime incident = GetIncidentDateTime();
                if (!RequestSubmissionSummaryForm.Review(this, "Complaint", editReferenceID,
                    ("Category", GetComplaintCategory()),
                    ("Incident location", txtIncidentLocation.Text),
                    ("Incident date", incident.ToString("MMMM d, yyyy")),
                    ("Incident time", incident.ToString("hh:mm tt")),
                    ("Description", txtDescription.Text),
                    ("Supporting evidence", RequestSubmissionSummaryForm.FileNames(lstEvidence)),
                    ("Truthfulness acknowledgment", chkAcknowledgment.Checked ? "Acknowledged" : "Not acknowledged")) ||
                    !ValidateComplaint())
                {
                    return;
                }

                if (editReferenceID != "")
                {
                    UpdateComplaint();
                    return;
                }

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction = connection.BeginTransaction())
                    {
                        if (!UserSession.CheckActiveResident(this, connection, Convert.ToInt32(residentID), transaction))
                            return;

                        // GENERATE REFERENCE ID
                        string referenceQuery = @"
                            SELECT NEXT VALUE FOR
                            dbo.ComplaintReferenceSequence";

                        using (SqlCommand command = new SqlCommand(referenceQuery, connection, transaction))
                        {
                            int nextNumber = Convert.ToInt32(command.ExecuteScalar());

                            referenceID = "CMP-" + nextNumber.ToString("D3");
                        }

                        // SAVE COMPLAINT
                        string query = @"
                            INSERT INTO dbo.Complaints
                            (
                                ReferenceID,
                                ResidentID,
                                Category,
                                IncidentLocation,
                                Description,
                                IncidentDate
                            )
                            OUTPUT INSERTED.ComplaintID
                            VALUES
                            (
                                @ReferenceID,
                                @ResidentID,
                                @Category,
                                @IncidentLocation,
                                @Description,
                                @IncidentDate
                            )";

                        int complaintID;
                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);

                            AddComplaintParameters(command);

                            complaintID = Convert.ToInt32(command.ExecuteScalar());
                        }

                        SaveRequiredEvidence(connection, transaction, complaintID);

                        // SAVE TO REQUEST TRACKING
                        string trackingQuery = @"
                            INSERT INTO dbo.AllResidentRequests
                            (
                                ReferenceID,
                                RequestType,
                                DateSubmitted,
                                Status
                            )
                            SELECT ReferenceID,
                                   CAST('Complaint: ' + Category AS varchar(100)),
                                   DateSubmitted,
                                   Status
                            FROM dbo.Complaints
                            WHERE ReferenceID = @ReferenceID";

                        using (SqlCommand command = new SqlCommand(trackingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ReferenceID", referenceID);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                RequestSubmissionSummaryForm.ShowSaved(this, referenceID);

                ClearFields();
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to submit complaint. Please try again.");
            }
            finally
            {
                isSubmitting = false;
                UpdateSubmitButton();
            }
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            cmbCategory.SelectedIndex = -1;
            txtOtherCategory.Clear();
            txtIncidentLocation.Clear();
            txtDescription.Clear();
            selectedFiles.Clear();
            lstEvidence.Items.Clear();
            chkAcknowledgment.Checked = false;
            UpdateSubmitButton();

            dtpIncidentDate.MaxDate = DateTime.Today;
            dtpIncidentDate.Value = DateTime.Today;
            dtpIncidentTime.Value = DateTime.Now;
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.ScrollContent(pnlContent, 815, 654);
        }
    }
}
