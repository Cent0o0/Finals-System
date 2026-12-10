using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class AdminRequestDetailsForm : ResponsiveDialog
    {
        private string referenceID;

        public AdminRequestDetailsForm()
        {
            InitializeComponent();
            ConfigureLayout();

            txtRequestDetails.Visible = false;

            pnlRequestedEquipment.Visible = false;
            pnlSupportingDocuments.Visible = false;

            btnOpenDocument.Click += btnOpenDocument_Click;
            btnDownloadEvidence.Click += btnDownloadEvidence_Click;
            btnGenerateCertificate.Click += btnGenerateCertificate_Click;

            lstDocuments.SelectedIndexChanged += lstDocuments_SelectedIndexChanged;

            dgvRequestedEquipment.AutoGenerateColumns = false;

            lblResidentNameValue.MaximumSize = new Size(440, 0);
            lblResidentAddressValue.MaximumSize = new Size(440, 0);
            lblResidentContactNumberValue.MaximumSize = new Size(440, 0);

            tlpSections.RowStyles.Clear();

            for (int i = 0; i < tlpSections.RowCount; i++)
            {
                tlpSections.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
        }

        public AdminRequestDetailsForm(string referenceID) : this()
        {
            this.referenceID = referenceID;

            lblReferenceID.Text = "Reference ID: " + referenceID;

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
                           C.DateRequested AS [Date Requested],
                           CASE WHEN C.Status = 'Rejected' THEN COALESCE(
                               (SELECT RejectionReason FROM dbo.AllResidentRequests WHERE ReferenceID = @ReferenceID),
                               'No reason was provided.') END AS [Rejection Reason],
                           CASE WHEN C.Status = 'Cancelled' THEN COALESCE(
                               (SELECT CancellationReason FROM dbo.AllResidentRequests WHERE ReferenceID = @ReferenceID),
                               'No reason was provided.') END AS [Cancellation Reason]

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
                           ER.DateRequested AS [Date Requested],
                           CASE WHEN ER.Status = 'Rejected' THEN COALESCE(
                               (SELECT RejectionReason FROM dbo.AllResidentRequests WHERE ReferenceID = @ReferenceID),
                               'No reason was provided.') END AS [Rejection Reason],
                           CASE WHEN ER.Status = 'Cancelled' THEN COALESCE(
                               (SELECT CancellationReason FROM dbo.AllResidentRequests WHERE ReferenceID = @ReferenceID),
                               'No reason was provided.') END AS [Cancellation Reason]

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
                           C.DateSubmitted AS [Date Submitted],
                           CASE WHEN C.Status = 'Rejected' THEN COALESCE(
                               (SELECT RejectionReason FROM dbo.AllResidentRequests WHERE ReferenceID = @ReferenceID),
                               'No reason was provided.') END AS [Rejection Reason],
                           CASE WHEN C.Status = 'Cancelled' THEN COALESCE(
                               (SELECT CancellationReason FROM dbo.AllResidentRequests WHERE ReferenceID = @ReferenceID),
                               'No reason was provided.') END AS [Cancellation Reason]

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

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Request details not found.");

                                return;
                            }

                            // RESIDENT INFORMATION
                            lblResidentNameValue.Text = reader["FullName"].ToString();

                            lblResidentAddressValue.Text = reader["Address"].ToString();

                            lblResidentContactNumberValue.Text = reader["ContactNumber"].ToString();

                            string status = reader["Status"].ToString() ?? "";
                            lblStatus.Text = "Status: " + status;
                            LoadRequestProgress(status);
                            btnGenerateCertificate.Visible = UserSession.Role == UserRole.Admin
                                && referenceID.StartsWith("CRT-")
                                && (status == "Approved" || status == "Ready for Pickup" || status == "Released");

                            // REQUEST INFORMATION
                            DisplayRequestInformation(reader);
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
                    LoadSupportingDocuments(false);
                }
                else if (referenceID.StartsWith("CMP-") && UserSession.Role == UserRole.Admin)
                {
                    lblSupportingDocuments.Text = "Supporting Evidence";
                    lstDocuments.AccessibleName = "Supporting evidence";
                    btnOpenDocument.Text = "View Evidence";
                    btnDownloadEvidence.Visible = true;
                    LoadSupportingDocuments(true);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load request details. Please try again.");
            }
        }

        // DISPLAY REQUEST INFORMATION
        private void DisplayRequestInformation(SqlDataReader reader)
        {
            for (int i = 4; i < reader.FieldCount; i++)
            {
                if (reader.IsDBNull(i))
                {
                    continue;
                }

                string fieldName = reader.GetName(i);
                string value = reader[i].ToString();

                if (string.IsNullOrWhiteSpace(value))
                {
                    continue;
                }

                if (reader[i] is DateTime)
                {
                    DateTime date = Convert.ToDateTime(reader[i]);

                    if (fieldName == "Incident Date")
                    {
                        AddRequestRow("Incident Date",
                            date.ToString("MMMM d, yyyy"));

                        AddRequestRow("Incident Time",
                            date.ToString("hh:mm tt"));

                        continue;
                    }

                    if (fieldName == "Date Requested" ||
                        fieldName == "Date Submitted")
                    {
                        value = date.ToString("MMMM d, yyyy hh:mm tt");
                    }
                    else
                    {
                        value = date.ToString("MMMM d, yyyy");
                    }
                }
                else if (reader[i] is bool)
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

        private void LoadRequestProgress(string status)
        {
            string[] steps;

            if (referenceID.StartsWith("CRT-"))
            {
                steps = new string[] { "Pending", "Approved", "Ready for Pickup", "Released" };
            }
            else if (referenceID.StartsWith("RSV-"))
            {
                steps = new string[] { "Pending", "Approved", "Borrowed", "Returned" };
            }
            else if (referenceID.StartsWith("CMP-"))
            {
                steps = new string[] { "Pending", "In Progress", "Resolved" };
            }
            else
            {
                pnlRequestProgress.Visible = false;
                return;
            }

            Guna2CircleButton[] buttons = { btnStep1, btnStep2, btnStep3, btnStep4 };
            Label[] labels = { lblStep1, lblStep2, lblStep3, lblStep4 };
            Panel[] lines = { pnlLine1, pnlLine2, pnlLine3 };

            Color activeColor = btnStep1.FillColor;
            Color inactiveColor = btnStep2.FillColor;
            Color activeText = btnStep1.ForeColor;
            Color inactiveText = btnStep2.ForeColor;

            int currentStep = Array.IndexOf(steps, status);

            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Visible = i < steps.Length;
                labels[i].Visible = i < steps.Length;

                if (i >= steps.Length)
                {
                    continue;
                }

                labels[i].Text = steps[i];

                if (i <= currentStep)
                {
                    buttons[i].FillColor = activeColor;
                    buttons[i].ForeColor = activeText;
                }
                else
                {
                    buttons[i].FillColor = inactiveColor;
                    buttons[i].ForeColor = inactiveText;
                }

                if (i < currentStep || (currentStep == steps.Length - 1 && i == currentStep))
                {
                    buttons[i].Text = "✓";
                }
                else
                {
                    buttons[i].Text = (i + 1).ToString();
                }
            }

            for (int i = 0; i < lines.Length; i++)
            {
                lines[i].Visible = i < steps.Length - 1;
                lines[i].BackColor = i < currentStep ? activeColor : inactiveColor;
            }

            pnlProgressSteps.Width = lblStep1.Width * steps.Length;
            pnlProgressSteps.Left = (pnlRequestProgress.ClientSize.Width - pnlProgressSteps.Width) / 2;

            if (status == "Pending")
            {
                lblProgressMessage.Text = "This request is pending review.";
            }
            else if (status == "Approved")
            {
                lblProgressMessage.Text = "This request has been approved.";
            }
            else if (status == "Ready for Pickup")
            {
                lblProgressMessage.Text = "The certificate is ready for pickup.";
            }
            else if (status == "Released")
            {
                lblProgressMessage.Text = "The certificate has been released.";
            }
            else if (status == "Borrowed")
            {
                lblProgressMessage.Text = "The reserved equipment has been borrowed.";
            }
            else if (status == "Returned")
            {
                lblProgressMessage.Text = "The borrowed equipment has been returned.";
            }
            else if (status == "In Progress")
            {
                lblProgressMessage.Text = "The complaint is currently being addressed.";
            }
            else if (status == "Resolved")
            {
                lblProgressMessage.Text = "The complaint has been resolved.";
            }
            else if (status == "Rejected")
            {
                lblProgressMessage.Text = "This request has been rejected.";
            }
            else if (status == "Cancelled")
            {
                lblProgressMessage.Text = "This request has been cancelled.";
            }
            else
            {
                lblProgressMessage.Text = "Current status: " + status;
            }
        }

        // ADD LABEL AND VALUE ROW
        private void AddRequestRow(string fieldName, string value)
        {
            int rowIndex = tlpRequestInformation.RowCount;

            tlpRequestInformation.RowCount++;

            tlpRequestInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));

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

            tlpRequestInformation.Controls.Add(lblField, 0, rowIndex);

            tlpRequestInformation.Controls.Add(lblValue, 1, rowIndex);
        }

        // LOAD REQUESTED EQUIPMENT
        private void LoadRequestedEquipment()
        {
            try
            {
                dgvRequestedEquipment.Rows.Clear();

                bool isAdmin = UserSession.Role == UserRole.Admin;
                bool showReturnDetails = false;

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT E.EquipmentName,
                               I.Quantity,
                               CASE WHEN @IsAdmin = 1 AND R.Status = 'Returned'
                                    THEN I.Quantity - I.DamagedQuantity END AS GoodReturned,
                               CASE WHEN @IsAdmin = 1 AND R.Status = 'Returned'
                                    THEN I.DamagedQuantity END AS DamagedReturned,
                               CASE WHEN @IsAdmin = 1 AND R.Status = 'Returned'
                                    THEN I.DamageRemarks END AS DamageRemarks

                        FROM dbo.EquipmentReservationItems I

                        INNER JOIN dbo.Equipment E
                        ON I.EquipmentID = E.EquipmentID

                        INNER JOIN dbo.EquipmentReservations R
                        ON I.ReservationID = R.ReservationID

                        WHERE R.ReferenceID = @ReferenceID

                        ORDER BY E.EquipmentName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);
                        command.Parameters.AddWithValue("@IsAdmin", isAdmin);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int rowIndex = dgvRequestedEquipment.Rows.Add();

                                dgvRequestedEquipment.Rows[rowIndex]
                                    .Cells["colEquipmentName"].Value =
                                    reader["EquipmentName"];

                                dgvRequestedEquipment.Rows[rowIndex].Cells["colQuantity"].Value = reader["Quantity"];

                                if (reader["GoodReturned"] != DBNull.Value)
                                {
                                    showReturnDetails = true;
                                    DataGridViewCellCollection cells = dgvRequestedEquipment.Rows[rowIndex].Cells;
                                    cells["colGoodReturned"].Value = reader["GoodReturned"];
                                    cells["colDamagedReturned"].Value = reader["DamagedReturned"];
                                    string remarks = Convert.ToString(reader["DamageRemarks"]) ?? "";
                                    cells["colDamageRemarks"].Value = remarks;
                                    cells["colDamageRemarks"].ToolTipText = remarks;
                                }
                            }
                        }
                    }
                }

                colGoodReturned.Visible = showReturnDetails;
                colDamagedReturned.Visible = showReturnDetails;
                colDamageRemarks.Visible = showReturnDetails;
                lblRequestedEquipment.Text = showReturnDetails ? "Returned Equipment" : "Requested Equipment";
                if (showReturnDetails)
                {
                    dgvRequestedEquipment.Height = 200;
                    pnlRequestedEquipment.Height = 240;
                    dgvRequestedEquipment.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
                }

                dgvRequestedEquipment.ClearSelection();
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to load equipment. Please try again.");
            }
        }

        // LOAD SUPPORTING DOCUMENTS
        private void LoadSupportingDocuments(bool isComplaint)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = isComplaint ? @"
                        SELECT E.EvidenceID AS DocumentID, E.FileName
                        FROM dbo.ComplaintEvidence E
                        INNER JOIN dbo.Complaints C ON E.ComplaintID = C.ComplaintID
                        WHERE C.ReferenceID = @ReferenceID
                        ORDER BY E.EvidenceID" : @"
                        SELECT D.DocumentID,
                               D.FileName

                        FROM dbo.CertificateSupportingDocuments D

                        INNER JOIN dbo.CertificateRequests C
                        ON D.RequestID = C.RequestID

                        WHERE C.ReferenceID = @ReferenceID

                        ORDER BY D.DocumentID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        DataTable documents = new DataTable();

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(documents);
                        }

                        pnlSupportingDocuments.Visible = documents.Rows.Count > 0;

                        lstDocuments.DisplayMember = "FileName";
                        lstDocuments.ValueMember = "DocumentID";
                        lstDocuments.DataSource = documents;

                        lstDocuments.SelectedIndex = -1;

                        lblNoDocuments.Text = "No supporting documents attached.";

                        lblNoDocuments.Visible = documents.Rows.Count == 0;

                        btnOpenDocument.Enabled = false;
                        btnDownloadEvidence.Enabled = false;
                    }
                }
            }
            catch (Exception)
            {
                btnOpenDocument.Enabled = false;
                btnDownloadEvidence.Enabled = false;

                lblNoDocuments.Text = "Unable to load supporting documents.";

                lblNoDocuments.Visible = true;

                MessageBox.Show("Unable to load supporting documents. Please try again.");
            }
        }

        // SELECT DOCUMENT
        private void lstDocuments_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOpenDocument.Enabled = lstDocuments.SelectedIndex >= 0;
            btnDownloadEvidence.Enabled = btnOpenDocument.Enabled;
        }

        private void btnOpenDocument_Click(object sender, EventArgs e)
        {
            OpenOrDownloadDocument(false);
        }

        private void btnDownloadEvidence_Click(object? sender, EventArgs e)
        {
            OpenOrDownloadDocument(true);
        }

        private void OpenOrDownloadDocument(bool download)
        {
            bool isComplaint = referenceID.StartsWith("CMP-");
            if (isComplaint && UserSession.Role != UserRole.Admin)
            {
                return;
            }

            if (lstDocuments.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a document.");
                return;
            }

            try
            {
                int documentID = Convert.ToInt32(lstDocuments.SelectedValue);
                string fileName = "";
                byte[]? fileData = null;

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = isComplaint ? @"
                        SELECT E.FileName, E.FileData
                        FROM dbo.ComplaintEvidence E
                        INNER JOIN dbo.Complaints C ON E.ComplaintID = C.ComplaintID
                        WHERE E.EvidenceID = @DocumentID
                        AND C.ReferenceID = @ReferenceID" : @"
                        SELECT D.FileName, D.FileData
                        FROM dbo.CertificateSupportingDocuments D
                        INNER JOIN dbo.CertificateRequests C ON D.RequestID = C.RequestID
                        WHERE D.DocumentID = @DocumentID
                        AND C.ReferenceID = @ReferenceID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@DocumentID", documentID);
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fileName = Path.GetFileName(reader["FileName"].ToString()) ?? "";

                                if (reader["FileData"] != DBNull.Value)
                                {
                                    fileData = (byte[])reader["FileData"];
                                }
                            }
                        }
                    }
                }

                if (fileData == null || fileData.Length == 0)
                {
                    MessageBox.Show("Document not found.");
                    return;
                }

                string extension = Path.GetExtension(fileName).ToLowerInvariant();
                if (extension != ".pdf" && extension != ".jpg" && extension != ".jpeg" && extension != ".png")
                {
                    MessageBox.Show("Unsupported file type.");
                    return;
                }

                if (download)
                {
                    SaveEvidenceFile(fileName, extension, fileData);
                    return;
                }

                string folderPath = Path.Combine(Path.GetTempPath(), "BarangayEServices");
                Directory.CreateDirectory(folderPath);

                string filePath = Path.Combine(folderPath, Guid.NewGuid().ToString() + extension);
                using (FileStream stream = new FileStream(filePath, FileMode.CreateNew))
                {
                    stream.Write(fileData, 0, fileData.Length);
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = filePath,
                    UseShellExecute = true
                });
            }
            catch (Exception)
            {
                string action = download ? "download" : "open";
                MessageBox.Show("Unable to " + action + " document. Please try again.");
            }
        }

        private void SaveEvidenceFile(string fileName, string extension, byte[] fileData)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Download Evidence";
                dialog.FileName = fileName;
                dialog.DefaultExt = extension.TrimStart('.');
                dialog.Filter = "Evidence File|*" + extension;

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    if (!string.Equals(Path.GetExtension(dialog.FileName), extension, StringComparison.OrdinalIgnoreCase))
                    {
                        MessageBox.Show("Keep the original " + extension + " file extension.");
                        return;
                    }

                    File.WriteAllBytes(dialog.FileName, fileData);
                }
            }
        }

        private void btnGenerateCertificate_Click(object? sender, EventArgs e)
        {
            if (UserSession.Role != UserRole.Admin)
            {
                return;
            }

            try
            {
                string certificateType;
                string body;
                DateTime issuedDate = DateTime.Today;

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT R.FullName, R.Address, C.CertificateType, C.Purpose, C.ResidencyStart,
                               C.BusinessName, C.BusinessAddress, C.BusinessNature, C.EligibilityConfirmed
                        FROM dbo.CertificateRequests C INNER JOIN dbo.Residents R ON C.ResidentID = R.ResidentID
                        WHERE C.ReferenceID = @ReferenceID
                        AND C.Status IN ('Approved', 'Ready for Pickup', 'Released')";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ReferenceID", referenceID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("This certificate is not available for printing.");
                                return;
                            }

                            certificateType = reader["CertificateType"].ToString() ?? "";
                            body = BuildCertificateBody(reader, issuedDate);
                        }
                    }
                }

                using (PrintDocument document = new PrintDocument())
                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                using (PrintDialog printDialog = new PrintDialog())
                {
                    document.DocumentName = referenceID + " - " + certificateType;
                    document.DefaultPageSettings.Margins = new Margins(60, 60, 60, 60);

                    foreach (PaperSize paper in document.PrinterSettings.PaperSizes)
                    {
                        if (paper.Kind == PaperKind.A4)
                        {
                            document.DefaultPageSettings.PaperSize = paper;
                            break;
                        }
                    }

                    document.PrintPage += (s, args) =>
                    {
                        DrawCertificate(args, certificateType, body, issuedDate);
                    };

                    preview.Document = document;
                    preview.WindowState = FormWindowState.Normal;
                    preview.StartPosition = FormStartPosition.CenterParent;
                    preview.Size = LogicalToDeviceUnits(new Size(900, 700));
                    ResponsiveDialog.FitToOwner(preview, this);
                    preview.MaximizeBox = false;
                    preview.MinimizeBox = false;

                    ToolStrip? toolbar = null;

                    foreach (Control control in preview.Controls)
                    {
                        if (control is ToolStrip strip)
                        {
                            toolbar = strip;
                            break;
                        }
                    }

                    if (toolbar == null || toolbar.Items.Count == 0 || !(toolbar.Items[0] is ToolStripButton))
                    {
                        MessageBox.Show("Unable to configure the print preview toolbar.");
                        return;
                    }

                    toolbar.Items[0].Visible = false;

                    ToolStripButton printButton = new ToolStripButton("Print Certificate");

                    printButton.Click += (s, args) =>
                    {
                        preview.DialogResult = DialogResult.OK;
                        preview.Close();
                    };

                    toolbar.Items.Insert(0, printButton);

                    if (preview.ShowDialog(this) == DialogResult.OK)
                    {
                        printDialog.Document = document;
                        printDialog.UseEXDialog = true;

                        if (printDialog.ShowDialog(this) == DialogResult.OK)
                        {
                            document.Print();

                            DialogResult confirmation = MessageBox.Show(
                                "Was the certificate successfully printed or saved as PDF?",
                                "Confirm Certificate Preparation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                            if (confirmation == DialogResult.Yes)
                            {
                                MarkCertificatePrepared();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Unable to generate certificate. Please try again.");
            }
        }

        private void MarkCertificatePrepared()
        {
            if (UserSession.Role != UserRole.Admin)
            {
                return;
            }

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"UPDATE dbo.CertificateRequests
                    SET PreparedAt = COALESCE(PreparedAt, SYSDATETIME())
                    WHERE ReferenceID = @ReferenceID AND Status IN ('Approved', 'Ready for Pickup', 'Released')";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ReferenceID", referenceID);

                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new Exception("Unable to record certificate preparation.");
                    }
                }
            }

            MessageBox.Show("Certificate preparation recorded successfully.");
        }

        private string BuildCertificateBody(SqlDataReader reader, DateTime issuedDate)
        {
            string certificateType = reader["CertificateType"].ToString() ?? "";
            string fullName = reader["FullName"].ToString() ?? "";
            string address = reader["Address"].ToString() ?? "";
            string purpose = reader["Purpose"].ToString() ?? "";

            string body = "     This is to certify that " + fullName.ToUpper() + " is a resident of " + address + ".";

            if (certificateType == "Barangay Clearance")
            {
                body += "\n\n     This clearance is issued upon the request of the above-named person.";
            }
            else if (certificateType == "Certificate of Residency")
            {
                if (reader["ResidencyStart"] != DBNull.Value)
                {
                    DateTime residencyStart = Convert.ToDateTime(reader["ResidencyStart"]);
                    body += "\n\n     The above-named person has been residing at the stated address since " + residencyStart.ToString("MMMM d, yyyy") + ".";
                }
            }
            else if (certificateType == "Certificate of Indigency")
            {
                body += "\n\n     The above-named person has an approved request for certification of indigency, subject to official verification by the barangay.";
            }
            else if (certificateType == "Certificate of Good Moral Character")
            {
                body += "\n\n     The above-named person has an approved request for certification of good moral character, subject to official verification by the barangay.";
            }
            else if (certificateType == "Barangay Business Clearance")
            {
                string businessName = reader["BusinessName"].ToString() ?? "";
                string businessAddress = reader["BusinessAddress"].ToString() ?? "";
                string businessNature = reader["BusinessNature"].ToString() ?? "";

                body += "\n\n     This clearance pertains to the following business:";
                body += "\n\nBusiness Name: " + businessName;
                body += "\nBusiness Address: " + businessAddress;
                body += "\nNature of Business: " + businessNature;
            }
            else if (certificateType == "Certificate of First-Time Job Seeker")
            {
                if (reader["EligibilityConfirmed"] == DBNull.Value || !Convert.ToBoolean(reader["EligibilityConfirmed"]))
                {
                    throw new InvalidOperationException("First-time job seeker eligibility has not been confirmed.");
                }

                body += "\n\n     The above-named person has declared eligibility as a first-time job seeker.";
                body += "\n\n     This certification is prepared to support the resident's employment application.";
            }
            else
            {
                throw new InvalidOperationException("Unsupported certificate type.");
            }

            if (!string.IsNullOrWhiteSpace(purpose))
            {
                body += "\n\n     This certification is issued for " + purpose.ToUpper() + " purposes.";
            }

            body += "\n\n     Issued on " + issuedDate.ToString("MMMM d, yyyy") + " at Barangay Ragasa, City of Tarlac, Province of Tarlac.";

            return body;
        }

        private void DrawCertificate(PrintPageEventArgs e, string certificateType, string body, DateTime issuedDate)
        {
            Graphics graphics = e.Graphics ?? throw new InvalidOperationException("The print page is unavailable.");
            Rectangle bounds = e.MarginBounds;

            using (Font headerFont = new Font("Times New Roman", 12))
            using (Font boldFont = new Font("Times New Roman", 12, FontStyle.Bold))
            using (Font titleFont = new Font("Times New Roman", 22, FontStyle.Bold))
            using (Font bodyFont = new Font("Times New Roman", 13))
            using (Font footerFont = new Font("Times New Roman", 10))
            using (Font watermarkFont = new Font("Times New Roman", 65, FontStyle.Bold))
            using (StringFormat center = new StringFormat())
            {
                center.Alignment = StringAlignment.Center;

                float x = bounds.Left;
                float y = bounds.Top;
                float width = bounds.Width;

                // DRAW CERTIFICATE HEADER
                string[] headerLines =
                {
                    "Republic of the Philippines",
                    "Province of Tarlac",
                    "City of Tarlac"
                };

                foreach (string header in headerLines)
                {
                    graphics.DrawString(
                        header,
                        headerFont,
                        Brushes.Black,
                        new RectangleF(x, y, width, 25),
                        center);

                    y += 25;
                }

                graphics.DrawString(
                    "BARANGAY RAGASA",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 25),
                    center);
                y += 40;

                graphics.DrawString(
                    "OFFICE OF THE PUNONG BARANGAY",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, 30),
                    center);
                y += 40;

                graphics.DrawLine(Pens.Black, x, y, bounds.Right, y);
                y += 55;

                float titleHeight = Math.Max(
                    55,
                    graphics.MeasureString(certificateType.ToUpper(), titleFont, bounds.Width).Height);
                graphics.DrawString(
                    certificateType.ToUpper(),
                    titleFont,
                    Brushes.Black,
                    new RectangleF(x, y, width, titleHeight + 5),
                    center);
                y += titleHeight + 35;

                graphics.DrawString("TO WHOM IT MAY CONCERN:", boldFont, Brushes.Black, x, y);
                y += 50;

                float bodyHeight = graphics.MeasureString(body, bodyFont, bounds.Width).Height;

                if (y + bodyHeight > bounds.Bottom - 160)
                {
                    throw new InvalidOperationException("The certificate information is too long for one page.");
                }

                float signatureY = bounds.Bottom - 115;
                float signatureX = bounds.Right - 250;

                graphics.DrawString(
                    "SAMPLE",
                    watermarkFont,
                    Brushes.LightGray,
                    new RectangleF(x, signatureY - 110, width, 90),
                    center);
                graphics.DrawString(body, bodyFont, Brushes.Black, new RectangleF(x, y, width, bodyHeight + 10));

                graphics.DrawLine(Pens.Black, signatureX, signatureY, bounds.Right, signatureY);
                graphics.DrawString(
                    "Punong Barangay",
                    boldFont,
                    Brushes.Black,
                    new RectangleF(signatureX, signatureY + 10, 250, 30),
                    center);

                graphics.DrawString("Reference ID: " + referenceID, footerFont, Brushes.Black, x, bounds.Bottom - 40);
                graphics.DrawString(
                    "Date Issued: " + issuedDate.ToString("MMMM d, yyyy"),
                    footerFont,
                    Brushes.Black,
                    x,
                    bounds.Bottom - 20);

                e.HasMorePages = false;
            }
        }
        private void ConfigureLayout()
        {
            ConfigureDialog(816, 375);
        }
    }
}
