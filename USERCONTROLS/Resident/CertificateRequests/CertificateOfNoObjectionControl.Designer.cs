using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests
{
    partial class CertificateOfNoObjectionControl
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFullName;
        private Guna.UI2.WinForms.Guna2TextBox txtFullName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubjectActivity;
        private Guna.UI2.WinForms.Guna2TextBox txtSubjectActivity;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblQuantity;
        private NumericUpDown nudQuantity;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLocation;
        private Guna.UI2.WinForms.Guna2TextBox txtLocation;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPurpose;
        private Guna.UI2.WinForms.Guna2TextBox txtPurpose;
        private Guna.UI2.WinForms.Guna2Button btnSubmitRequest;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlHeader = new Panel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblFullName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtFullName = new Guna.UI2.WinForms.Guna2TextBox();
            lblAddress = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            lblSubjectActivity = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSubjectActivity = new Guna.UI2.WinForms.Guna2TextBox();
            lblQuantity = new Guna.UI2.WinForms.Guna2HtmlLabel();
            nudQuantity = new NumericUpDown();
            lblLocation = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtLocation = new Guna.UI2.WinForms.Guna2TextBox();
            lblPurpose = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtPurpose = new Guna.UI2.WinForms.Guna2TextBox();
            btnSubmitRequest = new Guna.UI2.WinForms.Guna2Button();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(995, 107);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial", 20.25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(23, 21);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "No Objection Certification";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F);
            lblSubtitle.Location = new Point(25, 71);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(485, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Review your account details and provide information about the activity.";
            // 
            // lblFullName
            // 
            lblFullName.BackColor = Color.Transparent;
            lblFullName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblFullName.Location = new Point(62, 144);
            lblFullName.Margin = new Padding(3, 4, 3, 4);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(81, 20);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "Full Name";
            // 
            // txtFullName
            // 
            txtFullName.BorderColor = Color.Black;
            txtFullName.BorderRadius = 5;
            txtFullName.CustomizableEdges = customizableEdges1;
            txtFullName.DefaultText = "";
            txtFullName.FillColor = Color.FromArgb(245, 245, 245);
            txtFullName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtFullName.ForeColor = Color.Black;
            txtFullName.Location = new Point(65, 173);
            txtFullName.Margin = new Padding(3, 5, 3, 5);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "";
            txtFullName.ReadOnly = true;
            txtFullName.SelectedText = "";
            txtFullName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtFullName.Size = new Size(864, 48);
            txtFullName.TabIndex = 5;
            txtFullName.TabStop = false;
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblAddress.Location = new Point(62, 245);
            lblAddress.Margin = new Padding(3, 4, 3, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(150, 20);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Complete Address";
            // 
            // txtAddress
            // 
            txtAddress.BorderColor = Color.Black;
            txtAddress.BorderRadius = 5;
            txtAddress.CustomizableEdges = customizableEdges3;
            txtAddress.DefaultText = "";
            txtAddress.FillColor = Color.FromArgb(245, 245, 245);
            txtAddress.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtAddress.ForeColor = Color.Black;
            txtAddress.Location = new Point(65, 275);
            txtAddress.Margin = new Padding(3, 5, 3, 5);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "";
            txtAddress.ReadOnly = true;
            txtAddress.SelectedText = "";
            txtAddress.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtAddress.Size = new Size(864, 48);
            txtAddress.TabIndex = 7;
            txtAddress.TabStop = false;
            // 
            // lblSubjectActivity
            // 
            lblSubjectActivity.BackColor = Color.Transparent;
            lblSubjectActivity.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblSubjectActivity.Location = new Point(62, 349);
            lblSubjectActivity.Margin = new Padding(3, 4, 3, 4);
            lblSubjectActivity.Name = "lblSubjectActivity";
            lblSubjectActivity.Size = new Size(136, 20);
            lblSubjectActivity.TabIndex = 8;
            lblSubjectActivity.Text = "Subject / Activity";
            // 
            // txtSubjectActivity
            // 
            txtSubjectActivity.BorderColor = Color.Black;
            txtSubjectActivity.BorderRadius = 5;
            txtSubjectActivity.CustomizableEdges = customizableEdges5;
            txtSubjectActivity.DefaultText = "";
            txtSubjectActivity.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtSubjectActivity.ForeColor = Color.Black;
            txtSubjectActivity.Location = new Point(65, 379);
            txtSubjectActivity.Margin = new Padding(3, 5, 3, 5);
            txtSubjectActivity.MaxLength = 200;
            txtSubjectActivity.Name = "txtSubjectActivity";
            txtSubjectActivity.PlaceholderText = "";
            txtSubjectActivity.SelectedText = "";
            txtSubjectActivity.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtSubjectActivity.Size = new Size(400, 48);
            txtSubjectActivity.TabIndex = 0;
            // 
            // lblQuantity
            // 
            lblQuantity.BackColor = Color.Transparent;
            lblQuantity.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblQuantity.Location = new Point(491, 349);
            lblQuantity.Margin = new Padding(3, 4, 3, 4);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(129, 20);
            lblQuantity.TabIndex = 10;
            lblQuantity.Text = "Quantity (if any)";
            // 
            // nudQuantity
            // 
            nudQuantity.Font = new Font("Arial Rounded MT Bold", 9.75F);
            nudQuantity.Location = new Point(495, 379);
            nudQuantity.Margin = new Padding(3, 4, 3, 4);
            nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(400, 26);
            nudQuantity.TabIndex = 1;
            nudQuantity.ThousandsSeparator = true;
            // 
            // lblLocation
            // 
            lblLocation.BackColor = Color.Transparent;
            lblLocation.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblLocation.Location = new Point(62, 440);
            lblLocation.Margin = new Padding(3, 4, 3, 4);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(156, 20);
            lblLocation.TabIndex = 12;
            lblLocation.Text = "Location of Activity";
            // 
            // txtLocation
            // 
            txtLocation.BorderColor = Color.Black;
            txtLocation.BorderRadius = 5;
            txtLocation.CustomizableEdges = customizableEdges7;
            txtLocation.DefaultText = "";
            txtLocation.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtLocation.ForeColor = Color.Black;
            txtLocation.Location = new Point(65, 469);
            txtLocation.Margin = new Padding(3, 5, 3, 5);
            txtLocation.MaxLength = 200;
            txtLocation.Name = "txtLocation";
            txtLocation.PlaceholderText = "";
            txtLocation.SelectedText = "";
            txtLocation.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtLocation.Size = new Size(864, 48);
            txtLocation.TabIndex = 2;
            // 
            // lblPurpose
            // 
            lblPurpose.BackColor = Color.Transparent;
            lblPurpose.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblPurpose.Location = new Point(62, 531);
            lblPurpose.Margin = new Padding(3, 4, 3, 4);
            lblPurpose.Name = "lblPurpose";
            lblPurpose.Size = new Size(160, 20);
            lblPurpose.TabIndex = 14;
            lblPurpose.Text = "Purpose of Request";
            // 
            // txtPurpose
            // 
            txtPurpose.BorderColor = Color.Black;
            txtPurpose.BorderRadius = 5;
            txtPurpose.CustomizableEdges = customizableEdges9;
            txtPurpose.DefaultText = "";
            txtPurpose.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtPurpose.ForeColor = Color.Black;
            txtPurpose.Location = new Point(65, 560);
            txtPurpose.Margin = new Padding(3, 5, 3, 5);
            txtPurpose.MaxLength = 300;
            txtPurpose.Name = "txtPurpose";
            txtPurpose.PlaceholderText = "";
            txtPurpose.SelectedText = "";
            txtPurpose.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtPurpose.Size = new Size(864, 120);
            txtPurpose.TabIndex = 3;
            // 
            // btnSubmitRequest
            // 
            btnSubmitRequest.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSubmitRequest.BorderRadius = 5;
            btnSubmitRequest.CustomizableEdges = customizableEdges11;
            btnSubmitRequest.FillColor = Color.FromArgb(18, 52, 86);
            btnSubmitRequest.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnSubmitRequest.ForeColor = Color.White;
            btnSubmitRequest.Location = new Point(677, 733);
            btnSubmitRequest.Margin = new Padding(3, 4, 3, 4);
            btnSubmitRequest.Name = "btnSubmitRequest";
            btnSubmitRequest.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnSubmitRequest.Size = new Size(257, 56);
            btnSubmitRequest.TabIndex = 4;
            btnSubmitRequest.Text = "Submit Request";
            btnSubmitRequest.Click += btnSubmitRequest_Click;
            // 
            // CertificateOfNoObjectionControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(871, 550);
            BackColor = Color.White;
            BackgroundImage = Properties.Resources._new;
            Controls.Add(lblFullName);
            Controls.Add(txtFullName);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblSubjectActivity);
            Controls.Add(txtSubjectActivity);
            Controls.Add(lblQuantity);
            Controls.Add(nudQuantity);
            Controls.Add(lblLocation);
            Controls.Add(txtLocation);
            Controls.Add(lblPurpose);
            Controls.Add(txtPurpose);
            Controls.Add(btnSubmitRequest);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "CertificateOfNoObjectionControl";
            Size = new Size(995, 867);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
