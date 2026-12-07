using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS
{
    partial class RequestStatusPopupForm
    {
        private PictureBox picStatusIcon = null!;
        private Label lblTitle = null!;
        private Guna2Panel pnlMessage = null!;
        private Label lblMessage = null!;
        private Label lblReferenceID = null!;
        private Label lblStatus = null!;
        private Guna2Button btnAcknowledge = null!;

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            picStatusIcon = new PictureBox();
            lblTitle = new Label();
            pnlMessage = new Guna2Panel();
            lblMessage = new Label();
            lblReferenceID = new Label();
            lblStatus = new Label();
            btnAcknowledge = new Guna2Button();
            ((ISupportInitialize)picStatusIcon).BeginInit();
            pnlMessage.SuspendLayout();
            SuspendLayout();
            // 
            // picStatusIcon
            // 
            picStatusIcon.Anchor = AnchorStyles.Top;
            picStatusIcon.Location = new Point(193, 22);
            picStatusIcon.Name = "picStatusIcon";
            picStatusIcon.Size = new Size(48, 48);
            picStatusIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picStatusIcon.TabIndex = 0;
            picStatusIcon.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Arial", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(20, 80);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(394, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Request Status Update";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMessage
            // 
            pnlMessage.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlMessage.AutoScroll = true;
            pnlMessage.Controls.Add(lblMessage);
            pnlMessage.CustomizableEdges = customizableEdges1;
            pnlMessage.Location = new Point(11, 120);
            pnlMessage.Name = "pnlMessage";
            pnlMessage.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlMessage.Size = new Size(412, 96);
            pnlMessage.TabIndex = 0;
            // 
            // lblMessage
            // 
            lblMessage.AccessibleName = "Status message";
            lblMessage.AutoSize = true;
            lblMessage.ForeColor = Color.FromArgb(71, 85, 105);
            lblMessage.Location = new Point(20, 0);
            lblMessage.Margin = new Padding(0);
            lblMessage.MaximumSize = new Size(372, 0);
            lblMessage.MinimumSize = new Size(372, 96);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(372, 96);
            lblMessage.TabIndex = 0;
            lblMessage.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblReferenceID
            // 
            lblReferenceID.AccessibleName = "Request reference ID";
            lblReferenceID.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblReferenceID.ForeColor = Color.FromArgb(71, 85, 105);
            lblReferenceID.Location = new Point(20, 219);
            lblReferenceID.Name = "lblReferenceID";
            lblReferenceID.Size = new Size(394, 24);
            lblReferenceID.TabIndex = 2;
            lblReferenceID.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.AccessibleName = "Current request status";
            lblStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Arial", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(18, 52, 86);
            lblStatus.Location = new Point(20, 243);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(394, 24);
            lblStatus.TabIndex = 3;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnAcknowledge
            // 
            btnAcknowledge.Anchor = AnchorStyles.Bottom;
            btnAcknowledge.BorderRadius = 8;
            btnAcknowledge.CustomizableEdges = customizableEdges3;
            btnAcknowledge.DialogResult = DialogResult.OK;
            btnAcknowledge.FillColor = Color.FromArgb(18, 52, 86);
            btnAcknowledge.Font = new Font("Arial", 10F, FontStyle.Bold);
            btnAcknowledge.ForeColor = Color.White;
            btnAcknowledge.Location = new Point(125, 283);
            btnAcknowledge.Name = "btnAcknowledge";
            btnAcknowledge.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAcknowledge.Size = new Size(184, 40);
            btnAcknowledge.TabIndex = 1;
            btnAcknowledge.Text = "OK";
            // 
            // RequestStatusPopupForm
            // 
            AcceptButton = btnAcknowledge;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(434, 341);
            ControlBox = false;
            Controls.Add(picStatusIcon);
            Controls.Add(lblTitle);
            Controls.Add(pnlMessage);
            Controls.Add(lblReferenceID);
            Controls.Add(lblStatus);
            Controls.Add(btnAcknowledge);
            Font = new Font("Arial", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RequestStatusPopupForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Status Update";
            ((ISupportInitialize)picStatusIcon).EndInit();
            pnlMessage.ResumeLayout(false);
            pnlMessage.PerformLayout();
            ResumeLayout(false);
        }
    }
}
