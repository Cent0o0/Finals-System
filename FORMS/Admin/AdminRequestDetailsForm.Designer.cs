using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class AdminRequestDetailsForm
    {
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Guna2HtmlLabel();
            lblReferenceID = new Label();
            lblStatus = new Label();
            pnlContent = new Panel();
            txtRequestDetails = new TextBox();
            tlpSections = new TableLayoutPanel();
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
            lblRequestedEquipment = new Label();
            dgvRequestedEquipment = new Guna2DataGridView();
            colEquipmentName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            pnlSupportingDocuments = new Panel();
            lblSupportingDocuments = new Label();
            lstDocuments = new ListBox();
            lblNoDocuments = new Label();
            btnOpenDocument = new Guna2Button();
            pnlFooter = new Panel();
            btnClose = new Guna2Button();

            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            tlpSections.SuspendLayout();
            tlpResidentInformation.SuspendLayout();
            tlpRequestInformation.SuspendLayout();
            pnlRequestedEquipment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequestedEquipment).BeginInit();
            pnlSupportingDocuments.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(834, 99);

            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(28, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Request Details";

            lblReferenceID.AutoSize = true;
            lblReferenceID.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblReferenceID.ForeColor = Color.FromArgb(18, 52, 86);
            lblReferenceID.Location = new Point(28, 62);
            lblReferenceID.Name = "lblReferenceID";
            lblReferenceID.Text = "Reference ID";

            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblStatus.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblStatus.ForeColor = Color.FromArgb(18, 52, 86);
            lblStatus.Location = new Point(514, 62);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(292, 18);
            lblStatus.Text = "Request Status";
            lblStatus.TextAlign = ContentAlignment.TopRight;

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblReferenceID);
            pnlHeader.Controls.Add(lblStatus);

            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMargin = new Size(0, 16);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(28, 20, 28, 0);
            pnlContent.Size = new Size(834, 446);
            pnlContent.TabIndex = 0;

            txtRequestDetails.AccessibleName = "Request details";
            txtRequestDetails.BackColor = Color.White;
            txtRequestDetails.BorderStyle = BorderStyle.FixedSingle;
            txtRequestDetails.Font = new Font("Arial Rounded MT Bold", 10F);
            txtRequestDetails.ForeColor = Color.FromArgb(18, 52, 86);
            txtRequestDetails.Multiline = true;
            txtRequestDetails.Name = "txtRequestDetails";
            txtRequestDetails.ReadOnly = true;
            txtRequestDetails.ScrollBars = ScrollBars.Vertical;
            txtRequestDetails.TabIndex = 0;
            txtRequestDetails.TabStop = false;
            txtRequestDetails.Visible = false;

            tlpSections.AutoSize = true;
            tlpSections.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSections.ColumnCount = 1;
            tlpSections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSections.Dock = DockStyle.Top;
            tlpSections.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tlpSections.Margin = Padding.Empty;
            tlpSections.Name = "tlpSections";
            tlpSections.RowCount = 6;
            tlpSections.TabIndex = 1;

            lblResidentInformation.BackColor = Color.FromArgb(234, 245, 245);
            lblResidentInformation.Dock = DockStyle.Top;
            lblResidentInformation.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular);
            lblResidentInformation.ForeColor = Color.FromArgb(18, 52, 86);
            lblResidentInformation.Height = 32;
            lblResidentInformation.Margin = Padding.Empty;
            lblResidentInformation.Name = "lblResidentInformation";
            lblResidentInformation.Padding = new Padding(10, 0, 0, 0);
            lblResidentInformation.Text = "Resident Information";
            lblResidentInformation.TextAlign = ContentAlignment.MiddleLeft;

            tlpResidentInformation.AutoSize = true;
            tlpResidentInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpResidentInformation.ColumnCount = 2;
            tlpResidentInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpResidentInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpResidentInformation.Dock = DockStyle.Top;
            tlpResidentInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpResidentInformation.ForeColor = Color.FromArgb(18, 52, 86);
            tlpResidentInformation.Margin = new Padding(0, 4, 0, 16);
            tlpResidentInformation.Name = "tlpResidentInformation";
            tlpResidentInformation.RowCount = 3;
            tlpResidentInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidentInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidentInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpResidentInformation.TabIndex = 0;

            lblResidentName.AutoSize = true;
            lblResidentName.Dock = DockStyle.Fill;
            lblResidentName.Margin = new Padding(10, 0, 10, 0);
            lblResidentName.MinimumSize = new Size(0, 28);
            lblResidentName.Name = "lblResidentName";
            lblResidentName.Text = "Full Name";
            lblResidentName.TextAlign = ContentAlignment.MiddleLeft;

            lblResidentNameValue.AutoSize = true;
            lblResidentNameValue.Dock = DockStyle.Fill;
            lblResidentNameValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular);
            lblResidentNameValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentNameValue.MinimumSize = new Size(0, 28);
            lblResidentNameValue.Name = "lblResidentNameValue";
            lblResidentNameValue.TextAlign = ContentAlignment.MiddleLeft;

            lblResidentAddress.AutoSize = true;
            lblResidentAddress.Dock = DockStyle.Fill;
            lblResidentAddress.Margin = new Padding(10, 0, 10, 0);
            lblResidentAddress.MinimumSize = new Size(0, 28);
            lblResidentAddress.Name = "lblResidentAddress";
            lblResidentAddress.Text = "Address";
            lblResidentAddress.TextAlign = ContentAlignment.MiddleLeft;

            lblResidentAddressValue.AutoSize = true;
            lblResidentAddressValue.Dock = DockStyle.Fill;
            lblResidentAddressValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular);
            lblResidentAddressValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentAddressValue.MinimumSize = new Size(0, 28);
            lblResidentAddressValue.Name = "lblResidentAddressValue";
            lblResidentAddressValue.TextAlign = ContentAlignment.MiddleLeft;

            lblResidentContactNumber.AutoSize = true;
            lblResidentContactNumber.Dock = DockStyle.Fill;
            lblResidentContactNumber.Margin = new Padding(10, 0, 10, 0);
            lblResidentContactNumber.MinimumSize = new Size(0, 28);
            lblResidentContactNumber.Name = "lblResidentContactNumber";
            lblResidentContactNumber.Text = "Contact Number";
            lblResidentContactNumber.TextAlign = ContentAlignment.MiddleLeft;

            lblResidentContactNumberValue.AutoSize = true;
            lblResidentContactNumberValue.Dock = DockStyle.Fill;
            lblResidentContactNumberValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular);
            lblResidentContactNumberValue.Margin = new Padding(0, 0, 10, 0);
            lblResidentContactNumberValue.MinimumSize = new Size(0, 28);
            lblResidentContactNumberValue.Name = "lblResidentContactNumberValue";
            lblResidentContactNumberValue.TextAlign = ContentAlignment.MiddleLeft;

            tlpResidentInformation.Controls.Add(lblResidentName, 0, 0);
            tlpResidentInformation.Controls.Add(lblResidentNameValue, 1, 0);
            tlpResidentInformation.Controls.Add(lblResidentAddress, 0, 1);
            tlpResidentInformation.Controls.Add(lblResidentAddressValue, 1, 1);
            tlpResidentInformation.Controls.Add(lblResidentContactNumber, 0, 2);
            tlpResidentInformation.Controls.Add(lblResidentContactNumberValue, 1, 2);

            lblRequestInformation.BackColor = Color.FromArgb(234, 245, 245);
            lblRequestInformation.Dock = DockStyle.Top;
            lblRequestInformation.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular);
            lblRequestInformation.ForeColor = Color.FromArgb(18, 52, 86);
            lblRequestInformation.Height = 32;
            lblRequestInformation.Margin = Padding.Empty;
            lblRequestInformation.Name = "lblRequestInformation";
            lblRequestInformation.Padding = new Padding(10, 0, 0, 0);
            lblRequestInformation.Text = "Request Information";
            lblRequestInformation.TextAlign = ContentAlignment.MiddleLeft;

            tlpRequestInformation.AutoSize = true;
            tlpRequestInformation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpRequestInformation.ColumnCount = 2;
            tlpRequestInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpRequestInformation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpRequestInformation.Dock = DockStyle.Top;
            tlpRequestInformation.Font = new Font("Arial Rounded MT Bold", 10F);
            tlpRequestInformation.ForeColor = Color.FromArgb(18, 52, 86);
            tlpRequestInformation.GrowStyle = TableLayoutPanelGrowStyle.AddRows;
            tlpRequestInformation.Margin = new Padding(0, 4, 0, 16);
            tlpRequestInformation.Name = "tlpRequestInformation";
            tlpRequestInformation.RowCount = 1;
            tlpRequestInformation.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRequestInformation.TabIndex = 1;

            lblRequestField.AutoSize = true;
            lblRequestField.Dock = DockStyle.Fill;
            lblRequestField.Margin = new Padding(10, 0, 10, 0);
            lblRequestField.MinimumSize = new Size(0, 28);
            lblRequestField.Name = "lblRequestField";
            lblRequestField.TextAlign = ContentAlignment.MiddleLeft;

            lblRequestValue.AutoSize = true;
            lblRequestValue.Dock = DockStyle.Fill;
            lblRequestValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular);
            lblRequestValue.Margin = new Padding(0, 0, 10, 0);
            lblRequestValue.MinimumSize = new Size(0, 28);
            lblRequestValue.Name = "lblRequestValue";
            lblRequestValue.TextAlign = ContentAlignment.MiddleLeft;

            tlpRequestInformation.Controls.Add(lblRequestField, 0, 0);
            tlpRequestInformation.Controls.Add(lblRequestValue, 1, 0);

            pnlRequestedEquipment.Dock = DockStyle.Top;
            pnlRequestedEquipment.Margin = new Padding(0, 0, 0, 16);
            pnlRequestedEquipment.Name = "pnlRequestedEquipment";
            pnlRequestedEquipment.Size = new Size(778, 150);
            pnlRequestedEquipment.TabIndex = 2;

            lblRequestedEquipment.BackColor = Color.FromArgb(234, 245, 245);
            lblRequestedEquipment.Dock = DockStyle.Top;
            lblRequestedEquipment.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular);
            lblRequestedEquipment.ForeColor = Color.FromArgb(18, 52, 86);
            lblRequestedEquipment.Height = 32;
            lblRequestedEquipment.Name = "lblRequestedEquipment";
            lblRequestedEquipment.Padding = new Padding(10, 0, 0, 0);
            lblRequestedEquipment.Text = "Requested Equipment";
            lblRequestedEquipment.TextAlign = ContentAlignment.MiddleLeft;

            dgvRequestedEquipment.AllowUserToAddRows = false;
            dgvRequestedEquipment.AllowUserToDeleteRows = false;
            dgvRequestedEquipment.AllowUserToResizeRows = false;
            dgvRequestedEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvRequestedEquipment.BackgroundColor = Color.Gainsboro;
            dgvRequestedEquipment.BorderStyle = BorderStyle.FixedSingle;
            dgvRequestedEquipment.ColumnHeadersHeight = 32;
            dgvRequestedEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRequestedEquipment.EnableHeadersVisualStyles = false;
            dgvRequestedEquipment.Location = new Point(0, 40);
            dgvRequestedEquipment.MultiSelect = false;
            dgvRequestedEquipment.AllowUserToOrderColumns = false;
            dgvRequestedEquipment.AllowUserToResizeColumns = false;
            dgvRequestedEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvRequestedEquipment.Name = "dgvRequestedEquipment";
            dgvRequestedEquipment.ReadOnly = true;
            dgvRequestedEquipment.RowHeadersVisible = false;
            dgvRequestedEquipment.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequestedEquipment.Size = new Size(778, 110);
            dgvRequestedEquipment.TabIndex = 0;
            dgvRequestedEquipment.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvRequestedEquipment.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvRequestedEquipment.DefaultCellStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvRequestedEquipment.GridColor = Color.FromArgb(223, 231, 239);
            dgvRequestedEquipment.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvRequestedEquipment.ThemeStyle.BackColor = Color.Gainsboro;
            dgvRequestedEquipment.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRequestedEquipment.ThemeStyle.HeaderStyle.Height = 32;
            dgvRequestedEquipment.ThemeStyle.ReadOnly = true;
            dgvRequestedEquipment.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 10F);
            dgvRequestedEquipment.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(18, 52, 86);
            dgvRequestedEquipment.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvRequestedEquipment.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);

            colEquipmentName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEquipmentName.FillWeight = 100F;
            colEquipmentName.MinimumWidth = 180;
            colEquipmentName.HeaderText = "Equipment";
            colEquipmentName.Resizable = DataGridViewTriState.False;
            colEquipmentName.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentName.Name = "colEquipmentName";
            colEquipmentName.ReadOnly = true;

            colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQuantity.Width = 105;
            colQuantity.HeaderText = "Quantity";
            colQuantity.Resizable = DataGridViewTriState.False;
            colQuantity.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;

            dgvRequestedEquipment.Columns.AddRange(new DataGridViewColumn[] { colEquipmentName, colQuantity });
            pnlRequestedEquipment.Controls.Add(dgvRequestedEquipment);
            pnlRequestedEquipment.Controls.Add(lblRequestedEquipment);

            pnlSupportingDocuments.Dock = DockStyle.Top;
            pnlSupportingDocuments.Margin = Padding.Empty;
            pnlSupportingDocuments.Name = "pnlSupportingDocuments";
            pnlSupportingDocuments.Size = new Size(778, 184);
            pnlSupportingDocuments.TabIndex = 3;

            lblSupportingDocuments.BackColor = Color.FromArgb(234, 245, 245);
            lblSupportingDocuments.Dock = DockStyle.Top;
            lblSupportingDocuments.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular);
            lblSupportingDocuments.ForeColor = Color.FromArgb(18, 52, 86);
            lblSupportingDocuments.Height = 32;
            lblSupportingDocuments.Name = "lblSupportingDocuments";
            lblSupportingDocuments.Padding = new Padding(10, 0, 0, 0);
            lblSupportingDocuments.Text = "Supporting Documents";
            lblSupportingDocuments.TextAlign = ContentAlignment.MiddleLeft;

            lstDocuments.AccessibleName = "Supporting documents";
            lstDocuments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lstDocuments.BorderStyle = BorderStyle.FixedSingle;
            lstDocuments.Font = new Font("Arial Rounded MT Bold", 10F);
            lstDocuments.ForeColor = Color.FromArgb(18, 52, 86);
            lstDocuments.HorizontalScrollbar = true;
            lstDocuments.IntegralHeight = false;
            lstDocuments.Location = new Point(0, 40);
            lstDocuments.Name = "lstDocuments";
            lstDocuments.Size = new Size(778, 91);
            lstDocuments.TabIndex = 0;

            lblNoDocuments.AutoSize = true;
            lblNoDocuments.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblNoDocuments.ForeColor = Color.FromArgb(71, 85, 105);
            lblNoDocuments.Location = new Point(0, 151);
            lblNoDocuments.Name = "lblNoDocuments";
            lblNoDocuments.Text = "No supporting documents attached.";

            btnOpenDocument.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnOpenDocument.BorderRadius = 5;
            btnOpenDocument.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            btnOpenDocument.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
            btnOpenDocument.Enabled = false;
            btnOpenDocument.FillColor = Color.FromArgb(18, 52, 86);
            btnOpenDocument.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnOpenDocument.ForeColor = Color.White;
            btnOpenDocument.Location = new Point(618, 139);
            btnOpenDocument.Name = "btnOpenDocument";
            btnOpenDocument.Size = new Size(160, 40);
            btnOpenDocument.TabIndex = 1;
            btnOpenDocument.Text = "Save and Open";

            pnlSupportingDocuments.Controls.Add(lstDocuments);
            pnlSupportingDocuments.Controls.Add(lblNoDocuments);
            pnlSupportingDocuments.Controls.Add(btnOpenDocument);
            pnlSupportingDocuments.Controls.Add(lblSupportingDocuments);

            tlpSections.Controls.Add(lblResidentInformation, 0, 0);
            tlpSections.Controls.Add(tlpResidentInformation, 0, 1);
            tlpSections.Controls.Add(lblRequestInformation, 0, 2);
            tlpSections.Controls.Add(tlpRequestInformation, 0, 3);
            tlpSections.Controls.Add(pnlRequestedEquipment, 0, 4);
            tlpSections.Controls.Add(pnlSupportingDocuments, 0, 5);
            pnlContent.Controls.Add(txtRequestDetails);
            pnlContent.Controls.Add(tlpSections);

            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(834, 66);
            pnlFooter.TabIndex = 1;

            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BorderColor = Color.FromArgb(18, 52, 86);
            btnClose.BorderRadius = 5;
            btnClose.BorderThickness = 1;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FillColor = Color.White;
            btnClose.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnClose.ForeColor = Color.FromArgb(18, 52, 86);
            btnClose.Location = new Point(702, 11);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(104, 40);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            pnlFooter.Controls.Add(btnClose);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnClose;
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminRequestDetailsForm";
            ShowInTaskbar = false;
            Size = new Size(850, 650);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Details";

            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);

            pnlSupportingDocuments.ResumeLayout(false);
            pnlSupportingDocuments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequestedEquipment).EndInit();
            pnlRequestedEquipment.ResumeLayout(false);
            tlpRequestInformation.ResumeLayout(false);
            tlpRequestInformation.PerformLayout();
            tlpResidentInformation.ResumeLayout(false);
            tlpResidentInformation.PerformLayout();
            tlpSections.ResumeLayout(false);
            tlpSections.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(true);
        }

        private Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Label lblReferenceID;
        private Label lblStatus;
        private Panel pnlContent;
        private TextBox txtRequestDetails;
        private TableLayoutPanel tlpSections;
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
        private Panel pnlSupportingDocuments;
        private Label lblSupportingDocuments;
        private ListBox lstDocuments;
        private Label lblNoDocuments;
        private Guna2Button btnOpenDocument;
        private Panel pnlFooter;
        private Guna2Button btnClose;
    }
}
