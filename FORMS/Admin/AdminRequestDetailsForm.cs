using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class AdminRequestDetailsForm : Form
    {
        private string referenceID;

        public AdminRequestDetailsForm()
        {
            InitializeComponent();

            txtRequestDetails.Visible = false;

            pnlRequestedEquipment.Visible = false;
            pnlSupportingDocuments.Visible = false;

            btnOpenDocument.Click += btnOpenDocument_Click;

            lstDocuments.SelectedIndexChanged +=
                lstDocuments_SelectedIndexChanged;

            dgvRequestedEquipment.AutoGenerateColumns = false;

            lblResidentNameValue.MaximumSize = new Size(440, 0);
            lblResidentAddressValue.MaximumSize = new Size(440, 0);
            lblResidentContactNumberValue.MaximumSize = new Size(440, 0);

            tlpSections.RowStyles.Clear();

            for (int i = 0; i < tlpSections.RowCount; i++)
            {
                tlpSections.RowStyles.Add(
                    new RowStyle(SizeType.AutoSize));
            }
        }

        public AdminRequestDetailsForm(string referenceID) : this()
        {
            this.referenceID = referenceID;

            lblReferenceID.Text =
                "Reference ID: " + referenceID;

            LoadRequestDetails();
        }

        // LOAD REQUEST DETAILS
        private void LoadRequestDetails()
        {
            string query;

            // CERTIFICATE REQUEST
            if (referenceID.StartsWith("CRT-"))
            {
                query = @"
                    SELECT R.FullName,
                           R.Address,
                           R.ContactNumber,
                           C.Status,
                           C.CertificateType AS [Certificate Type],
                           C.Purpose,
                           C.CivilStatus AS [Civil Status],
                           C.Citizenship,
                           C.Occupation,
                           C.ResidencyStart AS [Residency Start],
                           C.EmploymentStatus AS [Employment Status],
                           C.BusinessName AS [Business Name],
                           C.BusinessAddress AS [Business Address],
                           C.BusinessNature AS [Business Nature],
                           C.ApplicationType AS [Application Type],
                           C.OwnershipType AS [Ownership Type],
                           C.EducationalAttainment AS [Educational Attainment],
                           C.EligibilityConfirmed AS [Eligibility Confirmed],
                           C.AdditionalRemarks AS [Additional Remarks],
                           C.DateRequested AS [Date Requested]

                    FROM dbo.CertificateRequests C

                    INNER JOIN dbo.Residents R
                    ON C.ResidentID = R.ResidentID

                    WHERE C.ReferenceID = @ReferenceID";
            }

            // EQUIPMENT RESERVATION
            else if (referenceID.StartsWith("RSV-"))
            {
                query = @"
                    SELECT R.FullName,
                           R.Address,
                           R.ContactNumber,
                           ER.Status,
                           ER.EventName AS [Event Name],
                           ER.EventLocation AS [Event Location],
                           ER.EventDate AS [Borrowing Date],
                           ER.ReturnDate AS [Return Date],
                           ER.ActualReturnDate AS [Actual Return Date],
                           ER.AdditionalRemarks AS [Additional Remarks],
                           ER.DateRequested AS [Date Requested]

                    FROM dbo.EquipmentReservations ER

                    INNER JOIN dbo.Residents R
                    ON ER.ResidentID = R.ResidentID

                    WHERE ER.ReferenceID = @ReferenceID";
            }

            // COMPLAINT
            else if (referenceID.StartsWith("CMP-"))
            {
                query = @"
                    SELECT R.FullName,
                           R.Address,
                           R.ContactNumber,
                           C.Status,
                           C.Category,
                           C.IncidentLocation AS [Incident Location],
                           C.Description,
                           C.IncidentDate AS [Incident Date],
                           C.DateSubmitted AS [Date Submitted]

                    FROM dbo.Complaints C

                    INNER JOIN dbo.Residents R
                    ON C.ResidentID = R.ResidentID

                    WHERE C.ReferenceID = @ReferenceID";
            }
            else
            {
                MessageBox.Show("Unknown request type.");
                return;
            }

            try
            {
                // REMOVE EMPTY DESIGNER ROW
                tlpRequestInformation.Controls.Clear();
                tlpRequestInformation.RowStyles.Clear();
                tlpRequestInformation.RowCount = 0;

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show(
                                    "Request details not found.");

                                return;
                            }

                            // RESIDENT INFORMATION
                            lblResidentNameValue.Text =
                                reader["FullName"].ToString();

                            lblResidentAddressValue.Text =
                                reader["Address"].ToString();

                            lblResidentContactNumberValue.Text =
                                reader["ContactNumber"].ToString();

                            lblStatus.Text =
                                "Status: " + reader["Status"].ToString();

                            // REQUEST INFORMATION
                            for (int i = 4; i < reader.FieldCount; i++)
                            {
                                if (reader.IsDBNull(i))
                                {
                                    continue;
                                }

                                string fieldName =
                                    reader.GetName(i);

                                string value =
                                    reader[i].ToString();

                                if (string.IsNullOrWhiteSpace(value))
                                {
                                    continue;
                                }

                                // FORMAT DATE VALUES
                                if (reader[i] is DateTime)
                                {
                                    DateTime date =
                                        Convert.ToDateTime(reader[i]);

                                    if (fieldName == "Incident Date")
                                    {
                                        AddRequestRow(
                                            "Incident Date",
                                            date.ToString("MMMM d, yyyy"));

                                        AddRequestRow(
                                            "Incident Time",
                                            date.ToString("hh:mm tt"));

                                        continue;
                                    }

                                    if (fieldName == "Date Requested" ||
                                        fieldName == "Date Submitted")
                                    {
                                        value = date.ToString(
                                            "MMMM d, yyyy hh:mm tt");
                                    }
                                    else
                                    {
                                        value = date.ToString(
                                            "MMMM d, yyyy");
                                    }
                                }

                                // FORMAT YES OR NO VALUES
                                if (reader[i] is bool)
                                {
                                    if (Convert.ToBoolean(reader[i]))
                                    {
                                        value = "Yes";
                                    }
                                    else
                                    {
                                        value = "No";
                                    }
                                }

                                AddRequestRow(fieldName, value);
                            }
                        }
                    }
                }

                // SHOW REQUESTED EQUIPMENT
                if (referenceID.StartsWith("RSV-"))
                {
                    pnlRequestedEquipment.Visible = true;

                    LoadRequestedEquipment();
                }

                // SHOW SUPPORTING DOCUMENTS
                if (referenceID.StartsWith("CRT-"))
                {

                    LoadSupportingDocuments();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load request details: " + ex.Message);
            }
        }

        // ADD LABEL AND VALUE ROW
        private void AddRequestRow(string fieldName, string value)
        {
            int rowIndex = tlpRequestInformation.RowCount;

            tlpRequestInformation.RowCount++;

            tlpRequestInformation.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            // FIELD LABEL
            Label lblField = new Label();

            lblField.Text = fieldName;
            lblField.AutoSize = true;
            lblField.Dock = DockStyle.Fill;
            lblField.Font = tlpRequestInformation.Font;
            lblField.ForeColor = Color.FromArgb(18, 52, 86);
            lblField.TextAlign = ContentAlignment.MiddleLeft;
            lblField.MinimumSize = new Size(0, 28);
            lblField.MaximumSize = new Size(230, 0);
            lblField.Margin = new Padding(10, 4, 10, 4);

            // FIELD VALUE
            Label lblValue = new Label();

            lblValue.Text = value;
            lblValue.AutoSize = true;
            lblValue.Dock = DockStyle.Fill;
            lblValue.Font = lblResidentNameValue.Font;
            lblValue.ForeColor = Color.FromArgb(18, 52, 86);
            lblValue.TextAlign = ContentAlignment.MiddleLeft;
            lblValue.MinimumSize = new Size(0, 28);
            lblValue.MaximumSize = new Size(440, 0);
            lblValue.Margin = new Padding(0, 4, 10, 4);

            tlpRequestInformation.Controls.Add(
                lblField, 0, rowIndex);

            tlpRequestInformation.Controls.Add(
                lblValue, 1, rowIndex);
        }

        // LOAD REQUESTED EQUIPMENT
        private void LoadRequestedEquipment()
        {
            try
            {
                dgvRequestedEquipment.Rows.Clear();

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT E.EquipmentName,
                               I.Quantity

                        FROM dbo.EquipmentReservationItems I

                        INNER JOIN dbo.Equipment E
                        ON I.EquipmentID = E.EquipmentID

                        INNER JOIN dbo.EquipmentReservations R
                        ON I.ReservationID = R.ReservationID

                        WHERE R.ReferenceID = @ReferenceID

                        ORDER BY E.EquipmentName";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int rowIndex =
                                    dgvRequestedEquipment.Rows.Add();

                                dgvRequestedEquipment.Rows[rowIndex]
                                    .Cells["colEquipmentName"].Value =
                                    reader["EquipmentName"];

                                dgvRequestedEquipment.Rows[rowIndex]
                                    .Cells["colQuantity"].Value =
                                    reader["Quantity"];
                            }
                        }
                    }
                }

                dgvRequestedEquipment.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load equipment: " + ex.Message);
            }
        }

        // LOAD SUPPORTING DOCUMENTS
        private void LoadSupportingDocuments()
        {
            try
            {
                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT D.DocumentID,
                               D.FileName

                        FROM dbo.CertificateSupportingDocuments D

                        INNER JOIN dbo.CertificateRequests C
                        ON D.RequestID = C.RequestID

                        WHERE C.ReferenceID = @ReferenceID

                        ORDER BY D.DocumentID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        DataTable documents = new DataTable();

                        using (SqlDataAdapter adapter =
                            new SqlDataAdapter(command))
                        {
                            adapter.Fill(documents);
                        }

                        pnlSupportingDocuments.Visible = documents.Rows.Count > 0;

                        lstDocuments.DisplayMember = "FileName";
                        lstDocuments.ValueMember = "DocumentID";
                        lstDocuments.DataSource = documents;

                        lstDocuments.SelectedIndex = -1;

                        lblNoDocuments.Text =
                            "No supporting documents attached.";

                        lblNoDocuments.Visible =
                            documents.Rows.Count == 0;

                        btnOpenDocument.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                btnOpenDocument.Enabled = false;

                lblNoDocuments.Text =
                    "Unable to load supporting documents.";

                lblNoDocuments.Visible = true;

                MessageBox.Show(
                    "Unable to load supporting documents: "
                    + ex.Message);
            }
        }

        // SELECT DOCUMENT
        private void lstDocuments_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            btnOpenDocument.Enabled =
                lstDocuments.SelectedIndex >= 0;
        }

        // SAVE AND OPEN DOCUMENT
        private void btnOpenDocument_Click(
            object sender, EventArgs e)
        {
            if (lstDocuments.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a document.");
                return;
            }

            try
            {
                int documentID =
                    Convert.ToInt32(lstDocuments.SelectedValue);

                string fileName = "";
                byte[] fileData = null;

                using (SqlConnection connection =
                    DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT D.FileName, D.FileData

                        FROM dbo.CertificateSupportingDocuments D

                        INNER JOIN dbo.CertificateRequests C
                        ON D.RequestID = C.RequestID

                        WHERE D.DocumentID = @DocumentID
                        AND C.ReferenceID = @ReferenceID";

                    using (SqlCommand command =
                        new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@DocumentID", documentID);

                        command.Parameters.AddWithValue(
                            "@ReferenceID", referenceID);

                        using (SqlDataReader reader =
                            command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fileName = Path.GetFileName(
                                    reader["FileName"].ToString());

                                if (reader["FileData"] != DBNull.Value)
                                {
                                    fileData = (byte[])reader["FileData"];
                                }
                            }
                        }
                    }
                }

                if (fileData == null)
                {
                    MessageBox.Show("Document not found.");
                    return;
                }

                string extension =
                    Path.GetExtension(fileName).ToLower();

                if (extension != ".pdf" &&
                    extension != ".jpg" &&
                    extension != ".jpeg" &&
                    extension != ".png")
                {
                    MessageBox.Show("Unsupported file type.");
                    return;
                }

                using (SaveFileDialog saveFileDialog =
                    new SaveFileDialog())
                {
                    saveFileDialog.FileName = fileName;

                    saveFileDialog.Filter =
                        "Document (*" + extension + ")|*"
                        + extension;

                    saveFileDialog.DefaultExt =
                        extension.TrimStart('.');

                    saveFileDialog.AddExtension = true;

                    if (saveFileDialog.ShowDialog(this)
                        == DialogResult.OK)
                    {
                        if (Path.GetExtension(
                            saveFileDialog.FileName).ToLower()
                            != extension)
                        {
                            MessageBox.Show(
                                "Please keep the original file extension.");

                            return;
                        }

                        File.WriteAllBytes(
                            saveFileDialog.FileName, fileData);

                        Process.Start(new ProcessStartInfo
                        {
                            FileName = saveFileDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open document: " + ex.Message);
            }
        }
    }
}