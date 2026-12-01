using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentProfileControl
    {
        private IContainer components = null!;
        private Panel pnlHeader = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle = null!;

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlHeader = new Panel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblUsername = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblContactNumber = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblAddress = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblMiddleInitial = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSuffix = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblLastName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblFirstName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnSaveChanges = new Guna.UI2.WinForms.Guna2Button();
            lblUsernameValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblContactNumberValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblAddressValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblMiddleInitialValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSuffixValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblLastNameValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblFirstNameValue = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlDeleteAccount = new Guna.UI2.WinForms.Guna2Panel();
            btnDeleteAccount = new Guna.UI2.WinForms.Guna2Button();
            lblDeleteAccountDescription = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblDeleteAccountTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pictureBox1 = new PictureBox();
            pnlHeader.SuspendLayout();
            pnlDeleteAccount.SuspendLayout();
            ((ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Controls.Add(pictureBox1);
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
            lblTitle.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(126, 22);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(109, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Profile";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(126, 72);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(476, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View your personal information. Select Edit Profile to make changes.";
            // 
            // lblUsername
            // 
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblUsername.Location = new Point(41, 459);
            lblUsername.Margin = new Padding(3, 4, 3, 4);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(85, 20);
            lblUsername.TabIndex = 8;
            lblUsername.Text = "Username";
            // 
            // lblContactNumber
            // 
            lblContactNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblContactNumber.BackColor = Color.Transparent;
            lblContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblContactNumber.Location = new Point(506, 251);
            lblContactNumber.Margin = new Padding(3, 4, 3, 4);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(134, 20);
            lblContactNumber.TabIndex = 6;
            lblContactNumber.Text = "Contact Number";
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblAddress.Location = new Point(41, 355);
            lblAddress.Margin = new Padding(3, 4, 3, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(70, 20);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // lblMiddleInitial
            // 
            lblMiddleInitial.BackColor = Color.Transparent;
            lblMiddleInitial.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblMiddleInitial.Location = new Point(41, 251);
            lblMiddleInitial.Margin = new Padding(3, 4, 3, 4);
            lblMiddleInitial.Name = "lblMiddleInitial";
            lblMiddleInitial.Size = new Size(26, 20);
            lblMiddleInitial.TabIndex = 4;
            lblMiddleInitial.Text = "M.I";
            // 
            // lblSuffix
            // 
            lblSuffix.BackColor = Color.Transparent;
            lblSuffix.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblSuffix.Location = new Point(240, 251);
            lblSuffix.Margin = new Padding(3, 4, 3, 4);
            lblSuffix.Name = "lblSuffix";
            lblSuffix.Size = new Size(46, 20);
            lblSuffix.TabIndex = 11;
            lblSuffix.Text = "Suffix";
            // 
            // lblLastName
            // 
            lblLastName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastName.BackColor = Color.Transparent;
            lblLastName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblLastName.Location = new Point(506, 147);
            lblLastName.Margin = new Padding(3, 4, 3, 4);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 20);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // lblFirstName
            // 
            lblFirstName.BackColor = Color.Transparent;
            lblFirstName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblFirstName.Location = new Point(41, 147);
            lblFirstName.Margin = new Padding(3, 4, 3, 4);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(89, 20);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveChanges.BackColor = Color.Transparent;
            btnSaveChanges.BorderRadius = 5;
            btnSaveChanges.CustomizableEdges = customizableEdges7;
            btnSaveChanges.DisabledState.BorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSaveChanges.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSaveChanges.FillColor = Color.FromArgb(18, 52, 86);
            btnSaveChanges.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(645, 567);
            btnSaveChanges.Margin = new Padding(3, 4, 3, 4);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnSaveChanges.Size = new Size(257, 60);
            btnSaveChanges.TabIndex = 10;
            btnSaveChanges.Text = "Edit Profile";
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // lblUsernameValue
            // 
            lblUsernameValue.AutoSize = false;
            lblUsernameValue.BackColor = Color.Transparent;
            lblUsernameValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblUsernameValue.ForeColor = Color.Red;
            lblUsernameValue.Location = new Point(41, 488);
            lblUsernameValue.Margin = new Padding(3, 4, 3, 4);
            lblUsernameValue.Name = "lblUsernameValue";
            lblUsernameValue.Size = new Size(400, 48);
            lblUsernameValue.TabIndex = 9;
            lblUsernameValue.Text = null;
            lblUsernameValue.TextAlignment = ContentAlignment.MiddleLeft;
            lblUsernameValue.Click += lblUsernameValue_Click;
            // 
            // lblContactNumberValue
            // 
            lblContactNumberValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblContactNumberValue.AutoSize = false;
            lblContactNumberValue.BackColor = Color.Transparent;
            lblContactNumberValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblContactNumberValue.ForeColor = Color.Red;
            lblContactNumberValue.Location = new Point(506, 280);
            lblContactNumberValue.Margin = new Padding(3, 4, 3, 4);
            lblContactNumberValue.Name = "lblContactNumberValue";
            lblContactNumberValue.Size = new Size(400, 48);
            lblContactNumberValue.TabIndex = 7;
            lblContactNumberValue.Text = null;
            lblContactNumberValue.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // lblAddressValue
            // 
            lblAddressValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAddressValue.AutoSize = false;
            lblAddressValue.BackColor = Color.Transparent;
            lblAddressValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblAddressValue.ForeColor = Color.Red;
            lblAddressValue.Location = new Point(41, 384);
            lblAddressValue.Margin = new Padding(3, 4, 3, 4);
            lblAddressValue.Name = "lblAddressValue";
            lblAddressValue.Size = new Size(864, 48);
            lblAddressValue.TabIndex = 8;
            lblAddressValue.Text = null;
            lblAddressValue.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // lblMiddleInitialValue
            // 
            lblMiddleInitialValue.AutoSize = false;
            lblMiddleInitialValue.BackColor = Color.Transparent;
            lblMiddleInitialValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblMiddleInitialValue.ForeColor = Color.Red;
            lblMiddleInitialValue.Location = new Point(41, 280);
            lblMiddleInitialValue.Margin = new Padding(3, 4, 3, 4);
            lblMiddleInitialValue.Name = "lblMiddleInitialValue";
            lblMiddleInitialValue.Size = new Size(183, 48);
            lblMiddleInitialValue.TabIndex = 5;
            lblMiddleInitialValue.Text = null;
            lblMiddleInitialValue.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // lblSuffixValue
            // 
            lblSuffixValue.AutoSize = false;
            lblSuffixValue.BackColor = Color.Transparent;
            lblSuffixValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblSuffixValue.ForeColor = Color.Red;
            lblSuffixValue.Location = new Point(240, 280);
            lblSuffixValue.Margin = new Padding(3, 4, 3, 4);
            lblSuffixValue.Name = "lblSuffixValue";
            lblSuffixValue.Size = new Size(183, 48);
            lblSuffixValue.TabIndex = 6;
            lblSuffixValue.Text = null;
            lblSuffixValue.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // lblLastNameValue
            // 
            lblLastNameValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastNameValue.AutoSize = false;
            lblLastNameValue.BackColor = Color.Transparent;
            lblLastNameValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblLastNameValue.ForeColor = Color.Red;
            lblLastNameValue.Location = new Point(506, 176);
            lblLastNameValue.Margin = new Padding(3, 4, 3, 4);
            lblLastNameValue.Name = "lblLastNameValue";
            lblLastNameValue.Size = new Size(400, 48);
            lblLastNameValue.TabIndex = 3;
            lblLastNameValue.Text = null;
            lblLastNameValue.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // lblFirstNameValue
            // 
            lblFirstNameValue.AutoSize = false;
            lblFirstNameValue.BackColor = Color.Transparent;
            lblFirstNameValue.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblFirstNameValue.ForeColor = Color.Red;
            lblFirstNameValue.Location = new Point(41, 176);
            lblFirstNameValue.Margin = new Padding(3, 4, 3, 4);
            lblFirstNameValue.Name = "lblFirstNameValue";
            lblFirstNameValue.Size = new Size(400, 48);
            lblFirstNameValue.TabIndex = 1;
            lblFirstNameValue.Text = null;
            lblFirstNameValue.TextAlignment = ContentAlignment.MiddleLeft;
            // 
            // pnlDeleteAccount
            // 
            pnlDeleteAccount.BorderColor = Color.Red;
            pnlDeleteAccount.BorderRadius = 5;
            pnlDeleteAccount.BorderThickness = 1;
            pnlDeleteAccount.Controls.Add(btnDeleteAccount);
            pnlDeleteAccount.Controls.Add(lblDeleteAccountDescription);
            pnlDeleteAccount.Controls.Add(lblDeleteAccountTitle);
            pnlDeleteAccount.CustomizableEdges = customizableEdges11;
            pnlDeleteAccount.FillColor = Color.White;
            pnlDeleteAccount.Location = new Point(23, 655);
            pnlDeleteAccount.Margin = new Padding(3, 4, 3, 4);
            pnlDeleteAccount.Name = "pnlDeleteAccount";
            pnlDeleteAccount.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlDeleteAccount.Size = new Size(949, 183);
            pnlDeleteAccount.TabIndex = 12;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteAccount.BackColor = Color.Transparent;
            btnDeleteAccount.BorderRadius = 5;
            btnDeleteAccount.CustomizableEdges = customizableEdges9;
            btnDeleteAccount.DisabledState.BorderColor = Color.DarkGray;
            btnDeleteAccount.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDeleteAccount.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDeleteAccount.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDeleteAccount.FillColor = Color.Red;
            btnDeleteAccount.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteAccount.ForeColor = Color.White;
            btnDeleteAccount.Location = new Point(625, 109);
            btnDeleteAccount.Margin = new Padding(3, 4, 3, 4);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnDeleteAccount.Size = new Size(257, 60);
            btnDeleteAccount.TabIndex = 13;
            btnDeleteAccount.Text = "Delete Account";
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // lblDeleteAccountDescription
            // 
            lblDeleteAccountDescription.AutoSize = false;
            lblDeleteAccountDescription.BackColor = Color.Transparent;
            lblDeleteAccountDescription.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeleteAccountDescription.Location = new Point(23, 79);
            lblDeleteAccountDescription.Margin = new Padding(3, 4, 3, 4);
            lblDeleteAccountDescription.Name = "lblDeleteAccountDescription";
            lblDeleteAccountDescription.Size = new Size(994, 23);
            lblDeleteAccountDescription.TabIndex = 1;
            lblDeleteAccountDescription.Text = "Permanently delete your account and all related records. This action cannot be undone.";
            // 
            // lblDeleteAccountTitle
            // 
            lblDeleteAccountTitle.BackColor = Color.Transparent;
            lblDeleteAccountTitle.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeleteAccountTitle.Location = new Point(23, 24);
            lblDeleteAccountTitle.Margin = new Padding(3, 4, 3, 4);
            lblDeleteAccountTitle.Name = "lblDeleteAccountTitle";
            lblDeleteAccountTitle.Size = new Size(243, 25);
            lblDeleteAccountTitle.TabIndex = 0;
            lblDeleteAccountTitle.Text = "Delete Personal Account";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = Properties.Resources.download__7_;
            pictureBox1.Location = new Point(13, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 95);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // ResidentProfileControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(871, 650);
            BackColor = Color.White;
            Controls.Add(pnlDeleteAccount);
            Controls.Add(lblFirstNameValue);
            Controls.Add(lblLastNameValue);
            Controls.Add(lblMiddleInitialValue);
            Controls.Add(lblSuffixValue);
            Controls.Add(pnlHeader);
            Controls.Add(lblContactNumberValue);
            Controls.Add(lblAddress);
            Controls.Add(lblAddressValue);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblMiddleInitial);
            Controls.Add(lblSuffix);
            Controls.Add(lblContactNumber);
            Controls.Add(lblUsername);
            Controls.Add(btnSaveChanges);
            Controls.Add(lblUsernameValue);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ResidentProfileControl";
            Size = new Size(995, 867);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDeleteAccount.ResumeLayout(false);
            pnlDeleteAccount.PerformLayout();
            ((ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Guna.UI2.WinForms.Guna2HtmlLabel lblUsername;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblContactNumber;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAddress;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblMiddleInitial;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSuffix;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLastName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFirstName;
        private Guna.UI2.WinForms.Guna2Button btnSaveChanges;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblUsernameValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblContactNumberValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAddressValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblMiddleInitialValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSuffixValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLastNameValue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFirstNameValue;
        private Guna.UI2.WinForms.Guna2Panel pnlDeleteAccount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDeleteAccountDescription;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDeleteAccountTitle;
        private Guna.UI2.WinForms.Guna2Button btnDeleteAccount;
        private PictureBox pictureBox1;
    }
}
