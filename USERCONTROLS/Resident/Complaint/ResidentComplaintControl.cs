
using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentComplaintControl : UserControl
    {
        private string residentID;
        private bool isSubmitting;
        private string editReferenceID = "";

        public ResidentComplaintControl()
        {
            InitializeComponent();

            dtpIncidentDate.MaxDate = DateTime.Today;
            dtpIncidentDate.Value = DateTime.Today;

            dtpIncidentTime.Value = DateTime.Now;
        }

        public ResidentComplaintControl(string resident) : this()
        {
            residentID = resident;
        }
        public ResidentComplaintControl(string residentID, string referenceID): this(residentID)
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
                mainForm.ShowResidentDashboardContent(
                    new ResidentHomeContentControl(residentID));
            }
        }

        private void LoadExistingComplaint()
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Category, IncidentLocation,
                                    Description, IncidentDate
                             FROM dbo.Complaints
                             WHERE ReferenceID = @ReferenceID
                             AND ResidentID = @ResidentID
                             AND Status = 'Pending'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", editReferenceID);

                        command.Parameters.AddWithValue(
                            "@ResidentID", Convert.ToInt32(residentID));

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cmbCategory.SelectedItem =
                                    reader["Category"].ToString();

                                txtIncidentLocation.Text =
                                    reader["IncidentLocation"].ToString();

                                txtDescription.Text =
                                    reader["Description"].ToString();

                                DateTime incidentDate =
                                    Convert.ToDateTime(reader["IncidentDate"]);

                                dtpIncidentDate.Value = incidentDate.Date;
                                dtpIncidentTime.Value = incidentDate;
                            }
                            else
                            {
                                btnSubmitComplaint.Enabled = false;

                                MessageBox.Show(
                                    "Only pending complaints can be edited.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                btnSubmitComplaint.Enabled = false;

                MessageBox.Show(
                    "Unable to load complaint: " + ex.Message);
            }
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
                        string query = @"UPDATE dbo.Complaints
                                 SET Category = @Category,
                                     IncidentLocation = @IncidentLocation,
                                     Description = @Description,
                                     IncidentDate = @IncidentDate
                                 WHERE ReferenceID = @ReferenceID
                                 AND ResidentID = @ResidentID
                                 AND Status = 'Pending'";

                        using (SqlCommand command =
                            new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@Category", cmbCategory.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@IncidentLocation", txtIncidentLocation.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@Description", txtDescription.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@IncidentDate", GetIncidentDateTime());

                            command.Parameters.AddWithValue(
                                "@ReferenceID", editReferenceID);

                            command.Parameters.AddWithValue(
                                "@ResidentID", Convert.ToInt32(residentID));

                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "Only pending complaints can be edited.");

                                return;
                            }
                        }

                        // Update complaint category in request tracking
                        string trackingQuery = @"UPDATE dbo.AllResidentRequests
                                         SET RequestType = @RequestType
                                         WHERE ReferenceID = @ReferenceID
                                         AND Status = 'Pending'";

                        using (SqlCommand command =
                            new SqlCommand(trackingQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@RequestType", "Complaint: " + cmbCategory.Text);

                            command.Parameters.AddWithValue(
                                "@ReferenceID", editReferenceID);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                transaction.Rollback();

                                MessageBox.Show("Unable to update request tracking.");
                                return;
                            }
                        }

                        transaction.Commit();
                    }
                }

                btnSubmitComplaint.Enabled = false;

                MessageBox.Show("Complaint updated successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update complaint: " + ex.Message);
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

            if (GetIncidentDateTime() > DateTime.Now)
            {
                MessageBox.Show(
                    "Incident date and time cannot be in the future.");

                return false;
            }

            return true;
        }

        // SUBMIT COMPLAINT
        private void btnSubmitComplaint_Click(object sender, EventArgs e)
        {
            if (isSubmitting)
            {
                return;
            }

            if (!ValidateComplaint())
            {
                return;
            }
            string message = "Are you sure you want to submit this complaint?";

            if (editReferenceID != "")
            {
                message = "Are you sure you want to save these changes?";
            }

            DialogResult confirmation = MessageBox.Show(
                message,
                "Confirm Complaint",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            if (editReferenceID != "")
            {
                UpdateComplaint();
                return;
            }

            isSubmitting = true;
            btnSubmitComplaint.Enabled = false;

            string referenceID = "";

            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlTransaction transaction =
                        connection.BeginTransaction())
                    {
                        // GENERATE REFERENCE ID
                        string referenceQuery = @"
                            SELECT NEXT VALUE FOR
                            dbo.ComplaintReferenceSequence";

                        using (SqlCommand command =
                            new SqlCommand(referenceQuery,
                                connection, transaction))
                        {
                            int nextNumber =
                                Convert.ToInt32(command.ExecuteScalar());

                            referenceID =
                                "CMP-" + nextNumber.ToString("D3");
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
                            VALUES
                            (
                                @ReferenceID,
                                @ResidentID,
                                @Category,
                                @IncidentLocation,
                                @Description,
                                @IncidentDate
                            )";

                        using (SqlCommand command =
                            new SqlCommand(query,
                                connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ReferenceID", referenceID);

                            command.Parameters.AddWithValue(
                                "@ResidentID",
                                Convert.ToInt32(residentID));

                            command.Parameters.AddWithValue(
                                "@Category",
                                cmbCategory.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@IncidentLocation",
                                txtIncidentLocation.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@Description",
                                txtDescription.Text.Trim());

                            command.Parameters.AddWithValue(
                                "@IncidentDate",
                                GetIncidentDateTime());

                            command.ExecuteNonQuery();
                        }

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
                                   'Complaint: ' + Category,
                                   DateSubmitted,
                                   Status
                            FROM dbo.Complaints
                            WHERE ReferenceID = @ReferenceID";

                        using (SqlCommand command =
                            new SqlCommand(trackingQuery,
                                connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ReferenceID", referenceID);

                            command.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show(
                    "Complaint submitted successfully!\nReference ID: "
                    + referenceID,
                    "Complaint Submitted",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to submit complaint: " + ex.Message);
            }
            finally
            {
                isSubmitting = false;
                btnSubmitComplaint.Enabled = true;
            }
        }

        // CLEAR INPUT FIELDS
        private void ClearFields()
        {
            cmbCategory.SelectedIndex = -1;
            txtIncidentLocation.Clear();
            txtDescription.Clear();

            dtpIncidentDate.MaxDate = DateTime.Today;
            dtpIncidentDate.Value = DateTime.Today;
            dtpIncidentTime.Value = DateTime.Now;
        }
    }
}
