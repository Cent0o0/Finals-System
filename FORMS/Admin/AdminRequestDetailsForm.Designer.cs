using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class AdminRequestDetailsForm
    {
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlHeader = new Panel();
            lblTitle = new Guna2HtmlLabel();
            lblReferenceID = new Label();
            lblStatus = new Label();
            pnlContent = new Panel();
            txtRequestDetails = new TextBox();
            tlpSections = new TableLayoutPanel();
            pnlRequestProgress = new Panel();
            pnlProgressSteps = new Panel();
            btnStep1 = new Guna2CircleButton();
            btnStep2 = new Guna2CircleButton();
            btnStep3 = new Guna2CircleButton();
            btnStep4 = new Guna2CircleButton();
            pnlLine1 = new Panel();
            pnlLine2 = new Panel();
            pnlLine3 = new Panel();
            lblStep1 = new Label();
            lblStep2 = new Label();
            lblStep3 = new Label();
            lblStep4 = new Label();
            lblProgressMessage = new Label();
            lblRequestProgress = new Label();
            lblResidentInformation = new Label();
            tlpResidentInformation = new TableLayoutPanel();
            lblResidentName = new Label();
            lblResidentNameValue = new Label();
            lblResidentAddress = new Label();
            lblResidentAddressValue = new Label();
            lblResidentContactNumber = new Label();
            lblResidentContactNumberValue = new Label();
            lblRequestInformation = new Label();
            tlpRequestInformation = new TableLayoutPanel();
            lblRequestField = new Label();
            lblRequestValue = new Label();
            pnlRequestedEquipment = new Panel();
            dgvRequestedEquipment = new Guna2DataGridView();
            colEquipmentName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colGoodReturned = new DataGridViewTextBoxColumn();
            colDamagedReturned = new DataGridViewTextBoxColumn();
            colDamageRemarks = new DataGridViewTextBoxColumn();
            lblRequestedEquipment = new Label();
            pnlSupportingDocuments = new Panel();
            lstDocuments = new ListBox();
            lblNoDocuments = new Label();
            btnOpenDocument = new Guna2Button();
            btnDownloadEvidence = new Guna2Button();
            lblSupportingDocuments = new Label();
            pnlFooter = new Panel();
            btnGenerateCertificate = new Guna2Button();
            btnClose = new Guna2Button();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpSections.SuspendLayout();
            pnlRequestProgress.SuspendLayout();
            pnlProgressSteps.SuspendLayout();
            tlpResidentInformation.SuspendLayout();
            tlpRequestInformation.SuspendLayout();
            pnlRequestedEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequestedEquipment).BeginInit();
            pnlSupportingDocuments.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblReferenceID);
            pnlHeader.Controls.Add(lblStatus);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(834, 99);
            pnlHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(28, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(210, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Request Details";
            // 
            // lblReferenceID
            // 
            lblReferenceID.AutoSize = true;
            lblReferenceID.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblReferenceID.ForeColor = Color.FromArgb(18, 52, 86);
            lblReferenceID.Location = new Point(28, 62);
            lblReferenceID.Name = "lblReferenceID";
            lblReferenceID.Size = new Size(91, 15);
            lblReferenceID.TabIndex = 1;
            lblReferenceID.Text = "Reference ID";
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblStatus.ForeColor = Color.FromArgb(18, 52, 86);
            lblStatus.Location = new Point(514, 62);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(292, 18);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Request Status";
            lblStatus.TextAlign = ContentAlignment.TopRight;
            // 
            // pnlContent
            // 
            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMargin = new Size(0, 16);
            pnlContent.Controls.Add(txtRequestDetails);
            pnlContent.Controls.Add(tlpSections);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 99);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(28, 20, 28, 0);
            pnlContent.Size = new Size(834, 446);
            pnlContent.TabIndex = 0;
            // 
            // txtRequestDetails
            // 
            txtRequestDetails.AccessibleName = "Request details";
            txtRequestDetails.BackColor = Color.White;
            txtRequestDetails.BorderStyle = BorderStyle.FixedSingle;
            txtRequestDetails.Font = new Font("Arial Rounded MT Bold", 10F);
            txtRequestDetails.ForeColor = Color.FromArgb(18, 52, 86);
            txtRequestDetails.Location = new Point(0, 0);
            txtRequestDetails.Multiline = true;
            txtRequestDetails.Name = "txtRequestDetails";
            txtRequestDetails.ReadOnly = true;
            txtRequestDetails.ScrollBars = ScrollBars.Vertical;
            txtRequestDetails.Size = new Size(100, 23);
            txtRequestDetails.TabIndex = 0;
            txtRequestDetails.TabStop = false;
            txtRequestDetails.Visible = false;
            // 
            // tlpSections
            // 
            tlpSections.AutoSize = true;
            tlpSections.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSections.ColumnCount = 1;
            tlpSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSections.Controls.Add(pnlRequestProgress, 0, 0);
            tlpSections.Controls.Add(lblResidentInformation, 0, 1);
            tlpSections.Controls.Add(tlpResidentInformation, 0, 2);
            tlpSections.Controls.Add(lblRequestInformation, 0, 3);
            tlpSections.Controls.Add(tlpRequestInformation, 0, 4);
            tlpSections.Controls.Add(pnlRequestedEquipment, 0, 5);
            tlpSections.Controls.Add(pnlSupportingDocuments, 0, 6);
            tlpSections.Dock = DockStyle.Top;
            tlpSections.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpSections.Location = new Point(28, 20);
            tlpSections.Margin = new Padding(0);
            tlpSections.Name = "tlpSections";
            tlpSections.RowCount = 7;
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.RowStyles.Add(new RowStyle());
            tlpSections.Size = new Size(761, 742);
            tlpSections.TabIndex = 1;
            // 
            // pnlRequestProgress
            // 
            pnlRequestProgress.Controls.Add(pnlProgressSteps);
            pnlRequestProgress.Controls.Add(lblProgressMessage);
            pnlRequestProgress.Controls.Add(lblRequestProgress);
            pnlRequestProgress.Dock = DockStyle.Top;
            pnlRequestProgress.Font = new Font("Arial Rounded MT Bold", 10F);
            pnlRequestProgress.ForeColor = Color.FromArgb(18, 52, 86);
            pnlRequestProgress.Location = new Point(0, 0);
            pnlRequestProgress.Margin = new Padding(0, 0, 0, 16);
            pnlRequestProgress.MinimumSize = new Size(0, 160);
            pnlRequestProgress.Name = "pnlRequestProgress";
            pnlRequestProgress.Size = new Size(761, 160);
            pnlRequestProgress.TabIndex = 0;
            // 
            // pnlProgressSteps
            // 
            pnlProgressSteps.Anchor = AnchorStyles.Top;
            pnlProgressSteps.Controls.Add(btnStep1);
            pnlProgressSteps.Controls.Add(btnStep2);
            pnlProgressSteps.Controls.Add(btnStep3);
            pnlProgressSteps.Controls.Add(btnStep4);
            pnlProgressSteps.Controls.Add(pnlLine1);
            pnlProgressSteps.Controls.Add(pnlLine2);
            pnlProgressSteps.Controls.Add(pnlLine3);
            pnlProgressSteps.Controls.Add(lblStep1);
            pnlProgressSteps.Controls.Add(lblStep2);
            pnlProgressSteps.Controls.Add(lblStep3);
            pnlProgressSteps.Controls.Add(lblStep4);
            pnlProgressSteps.Location = new Point(28, 39);
            pnlProgressSteps.Name = "pnlProgressSteps";
            pnlProgressSteps.Size = new Size(704, 78);
            pnlProgressSteps.TabIndex = 0;
            // 
            // btnStep1
            // 
            btnStep1.FillColor = Color.FromArgb(18, 52, 86);
            btnStep1.Font = new Font("Arial Rounded MT Bold", 11F);
            btnStep1.ForeColor = Color.White;
            btnStep1.Location = new Point(69, 8);
            btnStep1.Name = "btnStep1";
            btnStep1.ShadowDecoration.CustomizableEdges = customizableEdges1;
            btnStep1.Size = new Size(38, 38);
            btnStep1.TabIndex = 0;
            btnStep1.TabStop = false;
            btnStep1.Text = "1";
            // 
            // btnStep2
            // 
            btnStep2.FillColor = Color.FromArgb(226, 232, 240);
            btnStep2.Font = new Font("Arial Rounded MT Bold", 11F);
            btnStep2.ForeColor = Color.FromArgb(18, 52, 86);
            btnStep2.Location = new Point(245, 8);
            btnStep2.Name = "btnStep2";
            btnStep2.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnStep2.Size = new Size(38, 38);
            btnStep2.TabIndex = 1;
            btnStep2.TabStop = false;
            btnStep2.Text = "2";
            // 
            // btnStep3
            // 
            btnStep3.FillColor = Color.FromArgb(226, 232, 240);
            btnStep3.Font = new Font("Arial Rounded MT Bold", 11F);
            btnStep3.ForeColor = Color.FromArgb(18, 52, 86);
            btnStep3.Location = new Point(421, 8);
            btnStep3.Name = "btnStep3";
            btnStep3.ShadowDecoration.CustomizableEdges = customizableEdges3;
            btnStep3.Size = new Size(38, 38);
            btnStep3.TabIndex = 2;
            btnStep3.TabStop = false;
            btnStep3.Text = "3";
            // 
            // btnStep4
            // 
            btnStep4.FillColor = Color.FromArgb(226, 232, 240);
            btnStep4.Font = new Font("Arial Rounded MT Bold", 11F);
            btnStep4.ForeColor = Color.FromArgb(18, 52, 86);
            btnStep4.Location = new Point(597, 8);
            btnStep4.Name = "btnStep4";
            btnStep4.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnStep4.Size = new Size(38, 38);
            btnStep4.TabIndex = 3;
            btnStep4.TabStop = false;
            btnStep4.Text = "4";
            // 
            // pnlLine1
            // 
            pnlLine1.BackColor = Color.FromArgb(226, 232, 240);
            pnlLine1.Location = new Point(106, 26);
            pnlLine1.Name = "pnlLine1";
            pnlLine1.Size = new Size(140, 2);
            pnlLine1.TabIndex = 4;
            // 
            // pnlLine2
            // 
            pnlLine2.BackColor = Color.FromArgb(226, 232, 240);
            pnlLine2.Location = new Point(282, 26);
            pnlLine2.Name = "pnlLine2";
            pnlLine2.Size = new Size(140, 2);
            pnlLine2.TabIndex = 5;
            // 
            // pnlLine3
            // 
            pnlLine3.BackColor = Color.FromArgb(226, 232, 240);
            pnlLine3.Location = new Point(458, 26);
            pnlLine3.Name = "pnlLine3";
            pnlLine3.Size = new Size(140, 2);
            pnlLine3.TabIndex = 6;
            // 
            // lblStep1
            // 
            lblStep1.Location = new Point(0, 52);
            lblStep1.Name = "lblStep1";
            lblStep1.Size = new Size(176, 24);
            lblStep1.TabIndex = 7;
            lblStep1.Text = "Pending";
            lblStep1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStep2
            // 
            lblStep2.Location = new Point(176, 52);
            lblStep2.Name = "lblStep2";
            lblStep2.Size = new Size(176, 24);
            lblStep2.TabIndex = 8;
            lblStep2.Text = "Approved";
            lblStep2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStep3
            // 
            lblStep3.Location = new Point(352, 52);
            lblStep3.Name = "lblStep3";
            lblStep3.Size = new Size(176, 24);
            lblStep3.TabIndex = 9;
            lblStep3.Text = "Ready for Pickup";
            lblStep3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStep4
            // 
            lblStep4.Location = new Point(528, 52);
            lblStep4.Name = "lblStep4";
            lblStep4.Size = new Size(176, 24);
            lblStep4.TabIndex = 10;
            lblStep4.Text = "Released";
            lblStep4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProgressMessage
            // 
            lblProgressMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblProgressMessage.BackColor = Color.FromArgb(240, 245, 250);
            lblProgressMessage.Location = new Point(10, 122);
            lblProgressMessage.Name = "lblProgressMessage";
            lblProgressMessage.Size = new Size(741, 30);
            lblProgressMessage.TabIndex = 1;
            lblProgressMessage.Text = "This request is pending review.";
            lblProgressMessage.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblRequestProgress
            // 
            lblRequestProgress.BackColor = Color.FromArgb(234, 245, 245);
            lblRequestProgress.Dock = DockStyle.Top;
            lblRequestProgress.Font = new Font("Arial Rounded MT Bold", 12F);
            lblRequestProgress.Location = new Point(0, 0);
            lblRequestProgress.MinimumSize = new Size(0, 32);
            lblRequestProgress.Name = "lblRequestProgress";
            lblRequestProgress.Padding = new Padding(10, 0, 0, 0);
            lblRequestProgress.Size = new Size(761, 32);
            lblRequestProgress.TabIndex = 2;
            lblRequestProgress.Text = "Request Progress";
            lblRequestProgress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResidentInformation
            // 
            lblResidentInformation.BackColor = Color.FromArgb(234, 245, 245);
            lblResidentInformation.Dock = DockStyle.Top;
            lblResidentInformation.Font = new Font("Arial Rounded MT Bold", 12F);
            lblResidentInformation.ForeColor = Color.FromArgb(18, 52, 86);
            lblResidentInformation.Location = new Point(0, 176);
            lblResidentInformation.Margin = new Padding(0);
            lblResidentInformation.MinimumSize = new Size(0, 32);
            lblResidentInformation.Name = "lblResidentInformation";
            lblResidentInformation.Padding = new Padding(10, 0, 0, 0);
            lblResidentInformation.Size = new Size(761, 32);
            lblResidentInformation.TabIndex = 1;
            lblResidentInformation.Text = "Resident Information";
            lblResidentInformation.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpResidentInformation
            // 
            tlpResidentInformation.AutoSize = true;
            tlpResidentInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpResidentInformation.ColumnCount = 2;
            tlpResidentInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpResidentInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpResidentInformation.Controls.Add(lblResidentName, 0, 0);
            tlpResidentInformation.Controls.Add(lblResidentNameValue, 1, 0);
            tlpResidentInformation.Controls.Add(lblResidentAddress, 0, 1);
            tlpResidentInformation.Controls.Add(lblResidentAddressValue, 1, 1);
            tlpResidentInformation.Controls.Add(lblResidentContactNumber, 0, 2);
            tlpResidentInformation.Controls.Add(lblResidentContactNumberValue, 1, 2);
            tlpResidentInformation.Dock = DockStyle.Top;
            tlpResidentInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpResidentInformation.ForeColor = Color.FromArgb(18, 52, 86);
            tlpResidentInformation.Location = new Point(0, 212);
            tlpResidentInformation.Margin = new Padding(0, 4, 0, 16);
            tlpResidentInformation.MinimumSize = new Size(0, 84);
            tlpResidentInformation.Name = "tlpResidentInformation";
            tlpResidentInformation.RowCount = 3;
            tlpResidentInformation.RowStyles.Add(new RowStyle());
            tlpResidentInformation.RowStyles.Add(new RowStyle());
            tlpResidentInformation.RowStyles.Add(new RowStyle());
            tlpResidentInformation.Size = new Size(761, 84);
            tlpResidentInformation.TabIndex = 0;
            // 
            // lblResidentName
            // 
            lblResidentName.AutoSize = true;
            lblResidentName.Dock = DockStyle.Fill;
            lblResidentName.Location = new Point(10, 0);
            lblResidentName.Margin = new Padding(10, 0, 10, 0);
            lblResidentName.MinimumSize = new Size(0, 28);
            lblResidentName.Name = "lblResidentName";
            lblResidentName.Size = new Size(246, 28);
            lblResidentName.TabIndex = 0;
            lblResidentName.Text = "Full Name";
            lblResidentName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResidentNameValue
            // 
            lblResidentNameValue.AutoSize = true;
            lblResidentNameValue.Dock = DockStyle.Fill;
            lblResidentNameValue.Font = new Font("Arial Rounded MT Bold", 10F);
            lblResidentNameValue.Location = new Point(266, 0);
            lblResidentNameValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentNameValue.MinimumSize = new Size(0, 28);
            lblResidentNameValue.Name = "lblResidentNameValue";
            lblResidentNameValue.Size = new Size(485, 28);
            lblResidentNameValue.TabIndex = 1;
            lblResidentNameValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResidentAddress
            // 
            lblResidentAddress.AutoSize = true;
            lblResidentAddress.Dock = DockStyle.Fill;
            lblResidentAddress.Location = new Point(10, 28);
            lblResidentAddress.Margin = new Padding(10, 0, 10, 0);
            lblResidentAddress.MinimumSize = new Size(0, 28);
            lblResidentAddress.Name = "lblResidentAddress";
            lblResidentAddress.Size = new Size(246, 28);
            lblResidentAddress.TabIndex = 2;
            lblResidentAddress.Text = "Address";
            lblResidentAddress.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResidentAddressValue
            // 
            lblResidentAddressValue.AutoSize = true;
            lblResidentAddressValue.Dock = DockStyle.Fill;
            lblResidentAddressValue.Font = new Font("Arial Rounded MT Bold", 10F);
            lblResidentAddressValue.Location = new Point(266, 28);
            lblResidentAddressValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentAddressValue.MinimumSize = new Size(0, 28);
            lblResidentAddressValue.Name = "lblResidentAddressValue";
            lblResidentAddressValue.Size = new Size(485, 28);
            lblResidentAddressValue.TabIndex = 3;
            lblResidentAddressValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResidentContactNumber
            // 
            lblResidentContactNumber.AutoSize = true;
            lblResidentContactNumber.Dock = DockStyle.Fill;
            lblResidentContactNumber.Location = new Point(10, 56);
            lblResidentContactNumber.Margin = new Padding(10, 0, 10, 0);
            lblResidentContactNumber.MinimumSize = new Size(0, 28);
            lblResidentContactNumber.Name = "lblResidentContactNumber";
            lblResidentContactNumber.Size = new Size(246, 28);
            lblResidentContactNumber.TabIndex = 4;
            lblResidentContactNumber.Text = "Contact Number";
            lblResidentContactNumber.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblResidentContactNumberValue
            // 
            lblResidentContactNumberValue.AutoSize = true;
            lblResidentContactNumberValue.Dock = DockStyle.Fill;
            lblResidentContactNumberValue.Font = new Font("Arial Rounded MT Bold", 10F);
            lblResidentContactNumberValue.Location = new Point(266, 56);
            lblResidentContactNumberValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentContactNumberValue.MinimumSize = new Size(0, 28);
            lblResidentContactNumberValue.Name = "lblResidentContactNumberValue";
            lblResidentContactNumberValue.Size = new Size(485, 28);
            lblResidentContactNumberValue.TabIndex = 5;
            lblResidentContactNumberValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRequestInformation
            // 
            lblRequestInformation.BackColor = Color.FromArgb(234, 245, 245);
            lblRequestInformation.Dock = DockStyle.Top;
            lblRequestInformation.Font = new Font("Arial Rounded MT Bold", 12F);
            lblRequestInformation.ForeColor = Color.FromArgb(18, 52, 86);
            lblRequestInformation.Location = new Point(0, 312);
            lblRequestInformation.Margin = new Padding(0);
            lblRequestInformation.MinimumSize = new Size(0, 32);
            lblRequestInformation.Name = "lblRequestInformation";
            lblRequestInformation.Padding = new Padding(10, 0, 0, 0);
            lblRequestInformation.Size = new Size(761, 32);
            lblRequestInformation.TabIndex = 2;
            lblRequestInformation.Text = "Request Information";
            lblRequestInformation.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpRequestInformation
            // 
            tlpRequestInformation.AutoSize = true;
            tlpRequestInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpRequestInformation.ColumnCount = 2;
            tlpRequestInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpRequestInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpRequestInformation.Controls.Add(lblRequestField, 0, 0);
            tlpRequestInformation.Controls.Add(lblRequestValue, 1, 0);
            tlpRequestInformation.Dock = DockStyle.Top;
            tlpRequestInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpRequestInformation.ForeColor = Color.FromArgb(18, 52, 86);
            tlpRequestInformation.Location = new Point(0, 348);
            tlpRequestInformation.Margin = new Padding(0, 4, 0, 16);
            tlpRequestInformation.MinimumSize = new Size(0, 28);
            tlpRequestInformation.Name = "tlpRequestInformation";
            tlpRequestInformation.RowCount = 1;
            tlpRequestInformation.RowStyles.Add(new RowStyle());
            tlpRequestInformation.Size = new Size(761, 28);
            tlpRequestInformation.TabIndex = 1;
            // 
            // lblRequestField
            // 
            lblRequestField.AutoSize = true;
            lblRequestField.Dock = DockStyle.Fill;
            lblRequestField.Location = new Point(10, 0);
            lblRequestField.Margin = new Padding(10, 0, 10, 0);
            lblRequestField.MinimumSize = new Size(0, 28);
            lblRequestField.Name = "lblRequestField";
            lblRequestField.Size = new Size(246, 28);
            lblRequestField.TabIndex = 0;
            lblRequestField.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblRequestValue
            // 
            lblRequestValue.AutoSize = true;
            lblRequestValue.Dock = DockStyle.Fill;
            lblRequestValue.Font = new Font("Arial Rounded MT Bold", 10F);
            lblRequestValue.Location = new Point(266, 0);
            lblRequestValue.Margin = new Padding(0, 0, 10, 0);
            lblRequestValue.MinimumSize = new Size(0, 28);
            lblRequestValue.Name = "lblRequestValue";
            lblRequestValue.Size = new Size(485, 28);
            lblRequestValue.TabIndex = 1;
            lblRequestValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlRequestedEquipment
            // 
            pnlRequestedEquipment.Controls.Add(dgvRequestedEquipment);
            pnlRequestedEquipment.Controls.Add(lblRequestedEquipment);
            pnlRequestedEquipment.Dock = DockStyle.Top;
            pnlRequestedEquipment.Location = new Point(0, 392);
            pnlRequestedEquipment.Margin = new Padding(0, 0, 0, 16);
            pnlRequestedEquipment.Name = "pnlRequestedEquipment";
            pnlRequestedEquipment.Size = new Size(761, 150);
            pnlRequestedEquipment.TabIndex = 2;
            // 
            // dgvRequestedEquipment
            // 
            dgvRequestedEquipment.AllowUserToAddRows = false;
            dgvRequestedEquipment.AllowUserToDeleteRows = false;
            dgvRequestedEquipment.AllowUserToResizeColumns = false;
            dgvRequestedEquipment.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvRequestedEquipment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRequestedEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRequestedEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvRequestedEquipment.BackgroundColor = Color.Gainsboro;
            dgvRequestedEquipment.BorderStyle = BorderStyle.FixedSingle;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRequestedEquipment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRequestedEquipment.ColumnHeadersHeight = 32;
            dgvRequestedEquipment.Columns.AddRange(new DataGridViewColumn[] { colEquipmentName, colQuantity, colGoodReturned, colDamagedReturned, colDamageRemarks });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Arial Rounded MT Bold", 10F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvRequestedEquipment.DefaultCellStyle = dataGridViewCellStyle5;
            dgvRequestedEquipment.GridColor = Color.FromArgb(223, 231, 239);
            dgvRequestedEquipment.Location = new Point(0, 40);
            dgvRequestedEquipment.MultiSelect = false;
            dgvRequestedEquipment.Name = "dgvRequestedEquipment";
            dgvRequestedEquipment.ReadOnly = true;
            dgvRequestedEquipment.RowHeadersVisible = false;
            dgvRequestedEquipment.Size = new Size(761, 110);
            dgvRequestedEquipment.TabIndex = 0;
            dgvRequestedEquipment.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvRequestedEquipment.ThemeStyle.BackColor = Color.Gainsboro;
            dgvRequestedEquipment.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9.75F);
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.Height = 32;
            dgvRequestedEquipment.ThemeStyle.ReadOnly = true;
            dgvRequestedEquipment.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 10F);
            dgvRequestedEquipment.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(18, 52, 86);
            dgvRequestedEquipment.ThemeStyle.RowsStyle.Height = 25;
            dgvRequestedEquipment.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvRequestedEquipment.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            // 
            // colEquipmentName
            // 
            colEquipmentName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentName.DefaultCellStyle = dataGridViewCellStyle3;
            colEquipmentName.HeaderText = "Equipment";
            colEquipmentName.MinimumWidth = 180;
            colEquipmentName.Name = "colEquipmentName";
            colEquipmentName.ReadOnly = true;
            colEquipmentName.Resizable = DataGridViewTriState.False;
            // 
            // colQuantity
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQuantity.DefaultCellStyle = dataGridViewCellStyle4;
            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Resizable = DataGridViewTriState.False;
            colQuantity.Width = 105;
            //
            // colGoodReturned
            //
            colGoodReturned.HeaderText = "Good Returned";
            colGoodReturned.DefaultCellStyle = dataGridViewCellStyle4;
            colGoodReturned.Name = "colGoodReturned";
            colGoodReturned.Width = 113;
            colGoodReturned.ReadOnly = true;
            colGoodReturned.Visible = false;
            //
            // colDamagedReturned
            //
            colDamagedReturned.HeaderText = "Damaged";
            colDamagedReturned.DefaultCellStyle = dataGridViewCellStyle4;
            colDamagedReturned.Name = "colDamagedReturned";
            colDamagedReturned.Width = 90;
            colDamagedReturned.ReadOnly = true;
            colDamagedReturned.Visible = false;
            //
            // colDamageRemarks
            //
            colDamageRemarks.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDamageRemarks.FillWeight = 125;
            colDamageRemarks.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colDamageRemarks.HeaderText = "Damage Remarks";
            colDamageRemarks.MinimumWidth = 150;
            colDamageRemarks.Name = "colDamageRemarks";
            colDamageRemarks.ReadOnly = true;
            colDamageRemarks.Visible = false;
            // 
            // lblRequestedEquipment
            // 
            lblRequestedEquipment.BackColor = Color.FromArgb(234, 245, 245);
            lblRequestedEquipment.Dock = DockStyle.Top;
            lblRequestedEquipment.Font = new Font("Arial Rounded MT Bold", 12F);
            lblRequestedEquipment.ForeColor = Color.FromArgb(18, 52, 86);
            lblRequestedEquipment.Location = new Point(0, 0);
            lblRequestedEquipment.MinimumSize = new Size(0, 32);
            lblRequestedEquipment.Name = "lblRequestedEquipment";
            lblRequestedEquipment.Padding = new Padding(10, 0, 0, 0);
            lblRequestedEquipment.Size = new Size(761, 32);
            lblRequestedEquipment.TabIndex = 1;
            lblRequestedEquipment.Text = "Requested Equipment";
            lblRequestedEquipment.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlSupportingDocuments
            // 
            pnlSupportingDocuments.Controls.Add(lstDocuments);
            pnlSupportingDocuments.Controls.Add(lblNoDocuments);
            pnlSupportingDocuments.Controls.Add(btnOpenDocument);
            pnlSupportingDocuments.Controls.Add(btnDownloadEvidence);
            pnlSupportingDocuments.Controls.Add(lblSupportingDocuments);
            pnlSupportingDocuments.Dock = DockStyle.Top;
            pnlSupportingDocuments.Location = new Point(0, 558);
            pnlSupportingDocuments.Margin = new Padding(0);
            pnlSupportingDocuments.Name = "pnlSupportingDocuments";
            pnlSupportingDocuments.Size = new Size(761, 184);
            pnlSupportingDocuments.TabIndex = 3;
            // 
            // lstDocuments
            // 
            lstDocuments.AccessibleName = "Supporting documents";
            lstDocuments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstDocuments.BorderStyle = BorderStyle.FixedSingle;
            lstDocuments.Font = new Font("Arial Rounded MT Bold", 10F);
            lstDocuments.ForeColor = Color.FromArgb(18, 52, 86);
            lstDocuments.HorizontalScrollbar = true;
            lstDocuments.IntegralHeight = false;
            lstDocuments.Location = new Point(0, 40);
            lstDocuments.Name = "lstDocuments";
            lstDocuments.Size = new Size(761, 91);
            lstDocuments.TabIndex = 0;
            // 
            // lblNoDocuments
            // 
            lblNoDocuments.AutoSize = true;
            lblNoDocuments.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblNoDocuments.ForeColor = Color.FromArgb(71, 85, 105);
            lblNoDocuments.Location = new Point(0, 151);
            lblNoDocuments.Name = "lblNoDocuments";
            lblNoDocuments.Size = new Size(238, 15);
            lblNoDocuments.TabIndex = 1;
            lblNoDocuments.Text = "No supporting documents attached.";
            // 
            // btnOpenDocument
            // 
            btnOpenDocument.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenDocument.BorderRadius = 5;
            btnOpenDocument.CustomizableEdges = customizableEdges5;
            btnOpenDocument.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            btnOpenDocument.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
            btnOpenDocument.Enabled = false;
            btnOpenDocument.FillColor = Color.FromArgb(18, 52, 86);
            btnOpenDocument.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnOpenDocument.ForeColor = Color.White;
            btnOpenDocument.Location = new Point(601, 139);
            btnOpenDocument.Name = "btnOpenDocument";
            btnOpenDocument.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnOpenDocument.Size = new Size(160, 40);
            btnOpenDocument.TabIndex = 1;
            btnOpenDocument.Text = "Save and Open";
            //
            // btnDownloadEvidence
            //
            btnDownloadEvidence.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDownloadEvidence.BorderRadius = 5;
            btnDownloadEvidence.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            btnDownloadEvidence.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
            btnDownloadEvidence.Enabled = false;
            btnDownloadEvidence.FillColor = Color.FromArgb(18, 52, 86);
            btnDownloadEvidence.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnDownloadEvidence.ForeColor = Color.White;
            btnDownloadEvidence.Location = new Point(431, 139);
            btnDownloadEvidence.Name = "btnDownloadEvidence";
            btnDownloadEvidence.Size = new Size(160, 40);
            btnDownloadEvidence.TabIndex = 2;
            btnDownloadEvidence.Text = "Download";
            btnDownloadEvidence.Visible = false;
            // 
            // lblSupportingDocuments
            // 
            lblSupportingDocuments.BackColor = Color.FromArgb(234, 245, 245);
            lblSupportingDocuments.Dock = DockStyle.Top;
            lblSupportingDocuments.Font = new Font("Arial Rounded MT Bold", 12F);
            lblSupportingDocuments.ForeColor = Color.FromArgb(18, 52, 86);
            lblSupportingDocuments.Location = new Point(0, 0);
            lblSupportingDocuments.MinimumSize = new Size(0, 32);
            lblSupportingDocuments.Name = "lblSupportingDocuments";
            lblSupportingDocuments.Padding = new Padding(10, 0, 0, 0);
            lblSupportingDocuments.Size = new Size(761, 32);
            lblSupportingDocuments.TabIndex = 2;
            lblSupportingDocuments.Text = "Supporting Documents";
            lblSupportingDocuments.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlFooter
            // 
            pnlFooter.Controls.Add(btnGenerateCertificate);
            pnlFooter.Controls.Add(btnClose);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 545);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(834, 66);
            pnlFooter.TabIndex = 1;
            // 
            // btnGenerateCertificate
            // 
            btnGenerateCertificate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnGenerateCertificate.BorderRadius = 5;
            btnGenerateCertificate.FillColor = Color.FromArgb(18, 52, 86);
            btnGenerateCertificate.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnGenerateCertificate.ForeColor = Color.White;
            btnGenerateCertificate.Location = new Point(506, 11);
            btnGenerateCertificate.Name = "btnGenerateCertificate";
            btnGenerateCertificate.Size = new Size(184, 40);
            btnGenerateCertificate.TabIndex = 1;
            btnGenerateCertificate.Text = "Generate Certificate";
            btnGenerateCertificate.Visible = false;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BorderColor = Color.FromArgb(18, 52, 86);
            btnClose.BorderRadius = 5;
            btnClose.BorderThickness = 1;
            btnClose.CustomizableEdges = customizableEdges7;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FillColor = Color.White;
            btnClose.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnClose.ForeColor = Color.FromArgb(18, 52, 86);
            btnClose.Location = new Point(702, 11);
            btnClose.Name = "btnClose";
            btnClose.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnClose.Size = new Size(104, 40);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            // 
            // AdminRequestDetailsForm
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnClose;
            ClientSize = new Size(834, 611);
            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminRequestDetailsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Details";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            tlpSections.ResumeLayout(false);
            tlpSections.PerformLayout();
            pnlRequestProgress.ResumeLayout(false);
            pnlProgressSteps.ResumeLayout(false);
            tlpResidentInformation.ResumeLayout(false);
            tlpResidentInformation.PerformLayout();
            tlpRequestInformation.ResumeLayout(false);
            tlpRequestInformation.PerformLayout();
            pnlRequestedEquipment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequestedEquipment).EndInit();
            pnlSupportingDocuments.ResumeLayout(false);
            pnlSupportingDocuments.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Label lblReferenceID;
        private Label lblStatus;
        private Panel pnlContent;
        private TextBox txtRequestDetails;
        private TableLayoutPanel tlpSections;
        private Panel pnlRequestProgress;
        private Label lblRequestProgress;
        private Panel pnlProgressSteps;
        private Guna2CircleButton btnStep1;
        private Guna2CircleButton btnStep2;
        private Guna2CircleButton btnStep3;
        private Guna2CircleButton btnStep4;
        private Label lblStep1;
        private Label lblStep2;
        private Label lblStep3;
        private Label lblStep4;
        private Panel pnlLine1;
        private Panel pnlLine2;
        private Panel pnlLine3;
        private Label lblProgressMessage;
        private Label lblResidentInformation;
        private TableLayoutPanel tlpResidentInformation;
        private Label lblResidentName;
        private Label lblResidentNameValue;
        private Label lblResidentAddress;
        private Label lblResidentAddressValue;
        private Label lblResidentContactNumber;
        private Label lblResidentContactNumberValue;
        private Label lblRequestInformation;
        private TableLayoutPanel tlpRequestInformation;
        private Label lblRequestField;
        private Label lblRequestValue;
        private Panel pnlRequestedEquipment;
        private Label lblRequestedEquipment;
        private Guna2DataGridView dgvRequestedEquipment;
        private DataGridViewTextBoxColumn colEquipmentName;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colGoodReturned;
        private DataGridViewTextBoxColumn colDamagedReturned;
        private DataGridViewTextBoxColumn colDamageRemarks;
        private Panel pnlSupportingDocuments;
        private Label lblSupportingDocuments;
        private ListBox lstDocuments;
        private Label lblNoDocuments;
        private Guna2Button btnOpenDocument;
        private Guna2Button btnDownloadEvidence;
        private Panel pnlFooter;
        private Guna2Button btnGenerateCertificate;
        private Guna2Button btnClose;
    }
}
