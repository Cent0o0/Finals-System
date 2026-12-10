using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class RejectionReasonForm
    {
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblReferenceID = new Label();
            pnlContent = new Panel();
            lblInstructions = new Label();
            txtRejectionReason = new Guna2TextBox();
            lblCharacterCount = new Label();
            pnlFooter = new Panel();
            btnCancel = new Guna2Button();
            btnConfirmReject = new Guna2Button();

            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(504, 84);
            pnlHeader.TabIndex = 2;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(28, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Reject Request";

            lblReferenceID.AutoSize = true;
            lblReferenceID.ForeColor = Color.FromArgb(18, 52, 86);
            lblReferenceID.Location = new Point(28, 58);
            lblReferenceID.Name = "lblReferenceID";
            lblReferenceID.Text = "Reference ID";

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblReferenceID);

            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(504, 173);
            pnlContent.TabIndex = 0;

            lblInstructions.AutoSize = true;
            lblInstructions.ForeColor = Color.FromArgb(18, 52, 86);
            lblInstructions.Location = new Point(28, 18);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Text = "Provide a reason for rejecting this request.";

            txtRejectionReason.AccessibleName = "Rejection reason";
            txtRejectionReason.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRejectionReason.BorderColor = Color.FromArgb(148, 163, 184);
            txtRejectionReason.BorderRadius = 5;
            txtRejectionReason.DefaultText = "";
            txtRejectionReason.FillColor = Color.White;
            txtRejectionReason.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtRejectionReason.Font = new Font("Arial Rounded MT Bold", 10F);
            txtRejectionReason.ForeColor = Color.FromArgb(18, 52, 86);
            txtRejectionReason.Location = new Point(28, 43);
            txtRejectionReason.MaxLength = MaxReasonLength;
            txtRejectionReason.Multiline = true;
            txtRejectionReason.Name = "txtRejectionReason";
            txtRejectionReason.Size = new Size(448, 99);
            txtRejectionReason.TabIndex = 0;

            lblCharacterCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblCharacterCount.ForeColor = Color.FromArgb(71, 85, 105);
            lblCharacterCount.Location = new Point(28, 147);
            lblCharacterCount.Name = "lblCharacterCount";
            lblCharacterCount.Size = new Size(448, 20);
            lblCharacterCount.Text = "0/500 characters";
            lblCharacterCount.TextAlign = ContentAlignment.MiddleRight;

            pnlContent.Controls.Add(lblInstructions);
            pnlContent.Controls.Add(txtRejectionReason);
            pnlContent.Controls.Add(lblCharacterCount);

            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(504, 64);
            pnlFooter.TabIndex = 1;

            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BorderColor = Color.FromArgb(18, 52, 86);
            btnCancel.BorderRadius = 5;
            btnCancel.BorderThickness = 1;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FillColor = Color.White;
            btnCancel.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnCancel.ForeColor = Color.FromArgb(18, 52, 86);
            btnCancel.Location = new Point(218, 11);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(108, 40);
            btnCancel.TabIndex = 0;
            btnCancel.Text = "Cancel";

            btnConfirmReject.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnConfirmReject.BorderRadius = 5;
            btnConfirmReject.FillColor = Color.FromArgb(18, 52, 86);
            btnConfirmReject.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnConfirmReject.ForeColor = Color.White;
            btnConfirmReject.Location = new Point(338, 11);
            btnConfirmReject.Name = "btnConfirmReject";
            btnConfirmReject.Size = new Size(138, 40);
            btnConfirmReject.TabIndex = 1;
            btnConfirmReject.Text = "Confirm Reject";

            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Controls.Add(btnConfirmReject);

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RejectionReasonForm";
            ShowInTaskbar = false;
            Size = new Size(520, 360);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Reject Request";

            Controls.Add(pnlContent);
            Controls.Add(pnlFooter);
            Controls.Add(pnlHeader);

            pnlFooter.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblReferenceID;
        private Panel pnlContent;
        private Label lblInstructions;
        private Guna2TextBox txtRejectionReason;
        private Label lblCharacterCount;
        private Panel pnlFooter;
        private Guna2Button btnCancel;
        private Guna2Button btnConfirmReject;
    }
}
