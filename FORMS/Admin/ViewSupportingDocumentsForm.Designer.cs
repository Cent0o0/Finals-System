using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class ViewSupportingDocumentsForm
    {
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Guna2HtmlLabel();
            lblReferenceID = new Label();
            lstDocuments = new ListBox();
            lblNoDocuments = new Label();
            btnOpenDocument = new Guna2Button();
            btnClose = new Guna2Button();

            pnlHeader.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(634, 94);

            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(28, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Supporting Documents";

            lblReferenceID.AutoSize = true;
            lblReferenceID.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblReferenceID.ForeColor = Color.FromArgb(18, 52, 86);
            lblReferenceID.Location = new Point(28, 59);
            lblReferenceID.Name = "lblReferenceID";
            lblReferenceID.Text = "Reference ID:";

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblReferenceID);

            lstDocuments.AccessibleName = "Supporting documents";
            lstDocuments.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstDocuments.BackColor = Color.White;
            lstDocuments.BorderStyle = BorderStyle.FixedSingle;
            lstDocuments.Font = new Font("Arial Rounded MT Bold", 10F);
            lstDocuments.ForeColor = Color.FromArgb(18, 52, 86);
            lstDocuments.HorizontalScrollbar = true;
            lstDocuments.IntegralHeight = false;
            lstDocuments.Location = new Point(28, 114);
            lstDocuments.Name = "lstDocuments";
            lstDocuments.Size = new Size(578, 164);
            lstDocuments.TabIndex = 0;

            lblNoDocuments.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblNoDocuments.AutoSize = true;
            lblNoDocuments.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblNoDocuments.ForeColor = Color.FromArgb(71, 85, 105);
            lblNoDocuments.Location = new Point(28, 288);
            lblNoDocuments.Name = "lblNoDocuments";
            lblNoDocuments.Text = "No supporting documents attached.";

            btnOpenDocument.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOpenDocument.BorderRadius = 5;
            btnOpenDocument.DisabledState.FillColor = Color.FromArgb(226, 232, 240);
            btnOpenDocument.DisabledState.ForeColor = Color.FromArgb(71, 85, 105);
            btnOpenDocument.Enabled = false;
            btnOpenDocument.FillColor = Color.FromArgb(18, 52, 86);
            btnOpenDocument.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnOpenDocument.ForeColor = Color.White;
            btnOpenDocument.Location = new Point(446, 322);
            btnOpenDocument.Name = "btnOpenDocument";
            btnOpenDocument.Size = new Size(160, 40);
            btnOpenDocument.TabIndex = 2;
            btnOpenDocument.Text = "Save and Open";

            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BorderColor = Color.FromArgb(18, 52, 86);
            btnClose.BorderRadius = 5;
            btnClose.BorderThickness = 1;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FillColor = Color.White;
            btnClose.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnClose.ForeColor = Color.FromArgb(18, 52, 86);
            btnClose.Location = new Point(330, 322);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(104, 40);
            btnClose.TabIndex = 1;
            btnClose.Text = "Close";

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnClose;
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ViewSupportingDocumentsForm";
            ShowInTaskbar = false;
            Size = new Size(650, 420);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Supporting Documents";

            Controls.Add(lstDocuments);
            Controls.Add(lblNoDocuments);
            Controls.Add(btnClose);
            Controls.Add(btnOpenDocument);
            Controls.Add(pnlHeader);

            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(true);
        }

        private Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Label lblReferenceID;
        private ListBox lstDocuments;
        private Label lblNoDocuments;
        private Guna2Button btnOpenDocument;
        private Guna2Button btnClose;
    }
}
