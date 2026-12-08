using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentProfileControl
    {
        private IContainer components = null!;
        private Panel pnlHeader = null!;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle = null!;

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges15 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges16 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges25 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges26 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges27 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges28 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlHeader = new Panel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            lblEmail = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblContactNumber = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblAddress = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblMiddleName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSuffix = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblLastName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblFirstName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnSaveChanges = new Guna.UI2.WinForms.Guna2Button();
            txtEmailValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtContactNumberValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtAddressValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtMiddleNameValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtSuffixValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtLastNameValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtFirstNameValue = new Guna.UI2.WinForms.Guna2TextBox();
            pnlDeleteAccount = new Guna.UI2.WinForms.Guna2Panel();
            btnDeleteAccount = new Guna.UI2.WinForms.Guna2Button();
            lblDeleteAccountDescription = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblDeleteAccountTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            picProfile = new Guna.UI2.WinForms.Guna2PictureBox();
            lblPersonalInformation = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSex = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblDateOfBirth = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSexValue = new Guna.UI2.WinForms.Guna2TextBox();
            txtDateOfBirthValue = new Guna.UI2.WinForms.Guna2TextBox();
            pnlHeader.SuspendLayout();
            pnlDeleteAccount.SuspendLayout();
            ((ISupportInitialize)picProfile).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnBackToDashboard);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 107);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(72, 36);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(88, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Profile";
            // 
            // btnBackToDashboard
            // 
            btnBackToDashboard.AccessibleName = "Back to resident dashboard";
            btnBackToDashboard.BorderRadius = 6;
            btnBackToDashboard.Cursor = Cursors.Hand;
            btnBackToDashboard.CustomizableEdges = customizableEdges1;
            btnBackToDashboard.FillColor = Color.FromArgb(234, 245, 245);
            btnBackToDashboard.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnBackToDashboard.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToDashboard.HoverState.FillColor = Color.Gainsboro;
            btnBackToDashboard.Location = new Point(20, 32);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnBackToDashboard.Size = new Size(42, 42);
            btnBackToDashboard.TabIndex = 1;
            btnBackToDashboard.Text = "<";
            btnBackToDashboard.Click += btnBackToDashboard_Click;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblEmail.Location = new Point(270, 513);
            lblEmail.Margin = new Padding(3, 4, 3, 4);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(40, 17);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            // 
            // lblContactNumber
            // 
            lblContactNumber.BackColor = Color.Transparent;
            lblContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblContactNumber.Location = new Point(270, 339);
            lblContactNumber.Margin = new Padding(3, 4, 3, 4);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(110, 17);
            lblContactNumber.TabIndex = 6;
            lblContactNumber.Text = "Contact Number";
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblAddress.Location = new Point(270, 425);
            lblAddress.Margin = new Padding(3, 4, 3, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(56, 17);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // lblMiddleName
            // 
            lblMiddleName.BackColor = Color.Transparent;
            lblMiddleName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblMiddleName.Location = new Point(270, 245);
            lblMiddleName.Margin = new Padding(3, 4, 3, 4);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(87, 17);
            lblMiddleName.TabIndex = 4;
            lblMiddleName.Text = "Middle Name";
            // 
            // lblSuffix
            // 
            lblSuffix.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSuffix.BackColor = Color.Transparent;
            lblSuffix.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblSuffix.Location = new Point(651, 242);
            lblSuffix.Margin = new Padding(3, 4, 3, 4);
            lblSuffix.Name = "lblSuffix";
            lblSuffix.Size = new Size(39, 17);
            lblSuffix.TabIndex = 11;
            lblSuffix.Text = "Suffix";
            // 
            // lblLastName
            // 
            lblLastName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblLastName.BackColor = Color.Transparent;
            lblLastName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblLastName.Location = new Point(651, 149);
            lblLastName.Margin = new Padding(3, 4, 3, 4);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(72, 17);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // lblFirstName
            // 
            lblFirstName.BackColor = Color.Transparent;
            lblFirstName.Font = new Font("Arial Rounded MT Bold", 9.75F);
            lblFirstName.Location = new Point(270, 149);
            lblFirstName.Margin = new Padding(3, 4, 3, 4);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(74, 17);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // btnSaveChanges
            // 
            btnSaveChanges.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSaveChanges.BackColor = Color.Transparent;
            btnSaveChanges.BorderRadius = 5;
            btnSaveChanges.CustomizableEdges = customizableEdges3;
            btnSaveChanges.DisabledState.BorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSaveChanges.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSaveChanges.FillColor = Color.FromArgb(18, 52, 86);
            btnSaveChanges.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(801, 613);
            btnSaveChanges.Margin = new Padding(3, 4, 3, 4);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnSaveChanges.Size = new Size(150, 40);
            btnSaveChanges.TabIndex = 10;
            btnSaveChanges.Text = "Edit Profile";
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // txtEmailValue
            // 
            txtEmailValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmailValue.BorderRadius = 5;
            txtEmailValue.CustomizableEdges = customizableEdges5;
            txtEmailValue.DefaultText = "";
            txtEmailValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmailValue.ForeColor = Color.Black;
            txtEmailValue.Location = new Point(266, 542);
            txtEmailValue.Name = "txtEmailValue";
            txtEmailValue.PlaceholderText = "";
            txtEmailValue.ReadOnly = true;
            txtEmailValue.SelectedText = "";
            txtEmailValue.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtEmailValue.Size = new Size(685, 40);
            txtEmailValue.TabIndex = 28;
            txtEmailValue.TabStop = false;
            // 
            // txtContactNumberValue
            // 
            txtContactNumberValue.BorderRadius = 5;
            txtContactNumberValue.CustomizableEdges = customizableEdges7;
            txtContactNumberValue.DefaultText = "";
            txtContactNumberValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNumberValue.ForeColor = Color.Black;
            txtContactNumberValue.Location = new Point(270, 368);
            txtContactNumberValue.Name = "txtContactNumberValue";
            txtContactNumberValue.PlaceholderText = "";
            txtContactNumberValue.ReadOnly = true;
            txtContactNumberValue.SelectedText = "";
            txtContactNumberValue.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtContactNumberValue.Size = new Size(296, 40);
            txtContactNumberValue.TabIndex = 25;
            txtContactNumberValue.TabStop = false;
            // 
            // txtAddressValue
            // 
            txtAddressValue.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddressValue.BorderRadius = 5;
            txtAddressValue.CustomizableEdges = customizableEdges9;
            txtAddressValue.DefaultText = "";
            txtAddressValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddressValue.ForeColor = Color.Black;
            txtAddressValue.Location = new Point(270, 451);
            txtAddressValue.Name = "txtAddressValue";
            txtAddressValue.PlaceholderText = "";
            txtAddressValue.ReadOnly = true;
            txtAddressValue.SelectedText = "";
            txtAddressValue.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtAddressValue.Size = new Size(681, 40);
            txtAddressValue.TabIndex = 27;
            txtAddressValue.TabStop = false;
            // 
            // txtMiddleNameValue
            // 
            txtMiddleNameValue.BorderRadius = 5;
            txtMiddleNameValue.CustomizableEdges = customizableEdges11;
            txtMiddleNameValue.DefaultText = "";
            txtMiddleNameValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleNameValue.ForeColor = Color.Black;
            txtMiddleNameValue.Location = new Point(270, 274);
            txtMiddleNameValue.Name = "txtMiddleNameValue";
            txtMiddleNameValue.PlaceholderText = "";
            txtMiddleNameValue.ReadOnly = true;
            txtMiddleNameValue.SelectedText = "";
            txtMiddleNameValue.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtMiddleNameValue.Size = new Size(300, 40);
            txtMiddleNameValue.TabIndex = 22;
            txtMiddleNameValue.TabStop = false;
            // 
            // txtSuffixValue
            // 
            txtSuffixValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSuffixValue.BorderRadius = 5;
            txtSuffixValue.CustomizableEdges = customizableEdges13;
            txtSuffixValue.DefaultText = "";
            txtSuffixValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSuffixValue.ForeColor = Color.Black;
            txtSuffixValue.Location = new Point(651, 274);
            txtSuffixValue.Name = "txtSuffixValue";
            txtSuffixValue.PlaceholderText = "";
            txtSuffixValue.ReadOnly = true;
            txtSuffixValue.SelectedText = "";
            txtSuffixValue.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtSuffixValue.Size = new Size(115, 24);
            txtSuffixValue.TabIndex = 23;
            txtSuffixValue.TabStop = false;
            // 
            // txtLastNameValue
            // 
            txtLastNameValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtLastNameValue.BorderRadius = 5;
            txtLastNameValue.CustomizableEdges = customizableEdges15;
            txtLastNameValue.DefaultText = "";
            txtLastNameValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastNameValue.ForeColor = Color.Black;
            txtLastNameValue.Location = new Point(651, 178);
            txtLastNameValue.Name = "txtLastNameValue";
            txtLastNameValue.PlaceholderText = "";
            txtLastNameValue.ReadOnly = true;
            txtLastNameValue.SelectedText = "";
            txtLastNameValue.ShadowDecoration.CustomizableEdges = customizableEdges16;
            txtLastNameValue.Size = new Size(300, 40);
            txtLastNameValue.TabIndex = 21;
            txtLastNameValue.TabStop = false;
            // 
            // txtFirstNameValue
            // 
            txtFirstNameValue.BorderRadius = 5;
            txtFirstNameValue.CustomizableEdges = customizableEdges17;
            txtFirstNameValue.DefaultText = "";
            txtFirstNameValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstNameValue.ForeColor = Color.Black;
            txtFirstNameValue.Location = new Point(270, 178);
            txtFirstNameValue.Name = "txtFirstNameValue";
            txtFirstNameValue.PlaceholderText = "";
            txtFirstNameValue.ReadOnly = true;
            txtFirstNameValue.SelectedText = "";
            txtFirstNameValue.ShadowDecoration.CustomizableEdges = customizableEdges18;
            txtFirstNameValue.Size = new Size(300, 40);
            txtFirstNameValue.TabIndex = 20;
            txtFirstNameValue.TabStop = false;
            // 
            // pnlDeleteAccount
            // 
            pnlDeleteAccount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlDeleteAccount.BorderColor = Color.Red;
            pnlDeleteAccount.BorderRadius = 5;
            pnlDeleteAccount.BorderThickness = 1;
            pnlDeleteAccount.Controls.Add(btnDeleteAccount);
            pnlDeleteAccount.Controls.Add(lblDeleteAccountDescription);
            pnlDeleteAccount.Controls.Add(lblDeleteAccountTitle);
            pnlDeleteAccount.CustomizableEdges = customizableEdges21;
            pnlDeleteAccount.FillColor = Color.Transparent;
            pnlDeleteAccount.Location = new Point(25, 678);
            pnlDeleteAccount.Margin = new Padding(3, 4, 3, 4);
            pnlDeleteAccount.Name = "pnlDeleteAccount";
            pnlDeleteAccount.ShadowDecoration.CustomizableEdges = customizableEdges22;
            pnlDeleteAccount.Size = new Size(940, 69);
            pnlDeleteAccount.TabIndex = 12;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDeleteAccount.BackColor = Color.Transparent;
            btnDeleteAccount.BorderColor = Color.Red;
            btnDeleteAccount.BorderRadius = 5;
            btnDeleteAccount.BorderThickness = 1;
            btnDeleteAccount.CustomizableEdges = customizableEdges19;
            btnDeleteAccount.DisabledState.BorderColor = Color.DarkGray;
            btnDeleteAccount.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDeleteAccount.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDeleteAccount.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDeleteAccount.FillColor = Color.Transparent;
            btnDeleteAccount.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteAccount.ForeColor = Color.Red;
            btnDeleteAccount.Location = new Point(776, 14);
            btnDeleteAccount.Margin = new Padding(3, 4, 3, 4);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.ShadowDecoration.CustomizableEdges = customizableEdges20;
            btnDeleteAccount.Size = new Size(150, 40);
            btnDeleteAccount.TabIndex = 13;
            btnDeleteAccount.Text = "Deactivate Account";
            btnDeleteAccount.Click += btnDeleteAccount_Click;
            // 
            // lblDeleteAccountDescription
            // 
            lblDeleteAccountDescription.AutoSize = false;
            lblDeleteAccountDescription.BackColor = Color.Transparent;
            lblDeleteAccountDescription.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeleteAccountDescription.Location = new Point(23, 40);
            lblDeleteAccountDescription.Margin = new Padding(3, 4, 3, 4);
            lblDeleteAccountDescription.Name = "lblDeleteAccountDescription";
            lblDeleteAccountDescription.Size = new Size(518, 23);
            lblDeleteAccountDescription.TabIndex = 1;
            lblDeleteAccountDescription.Text = "Permanently delete your account and all related records. This action cannot be undone.";
            // 
            // lblDeleteAccountTitle
            // 
            lblDeleteAccountTitle.BackColor = Color.Transparent;
            lblDeleteAccountTitle.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeleteAccountTitle.Location = new Point(23, 12);
            lblDeleteAccountTitle.Margin = new Padding(3, 4, 3, 4);
            lblDeleteAccountTitle.Name = "lblDeleteAccountTitle";
            lblDeleteAccountTitle.Size = new Size(237, 20);
            lblDeleteAccountTitle.TabIndex = 0;
            lblDeleteAccountTitle.Text = "Deactivate Personal Account";
            // 
            // picProfile
            // 
            picProfile.BorderStyle = BorderStyle.FixedSingle;
            picProfile.CustomizableEdges = customizableEdges23;
            picProfile.FillColor = Color.DimGray;
            picProfile.ImageRotate = 0F;
            picProfile.Location = new Point(31, 150);
            picProfile.Name = "picProfile";
            picProfile.ShadowDecoration.CustomizableEdges = customizableEdges24;
            picProfile.Size = new Size(194, 199);
            picProfile.SizeMode = PictureBoxSizeMode.Zoom;
            picProfile.TabIndex = 13;
            picProfile.TabStop = false;
            // 
            // lblPersonalInformation
            // 
            lblPersonalInformation.BackColor = Color.Transparent;
            lblPersonalInformation.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPersonalInformation.ForeColor = Color.FromArgb(18, 52, 86);
            lblPersonalInformation.Location = new Point(270, 115);
            lblPersonalInformation.Name = "lblPersonalInformation";
            lblPersonalInformation.Size = new Size(192, 24);
            lblPersonalInformation.TabIndex = 30;
            lblPersonalInformation.Text = "Personal Information";
            // 
            // lblSex
            // 
            lblSex.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSex.BackColor = Color.Transparent;
            lblSex.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSex.Location = new Point(836, 242);
            lblSex.Name = "lblSex";
            lblSex.Size = new Size(27, 17);
            lblSex.TabIndex = 31;
            lblSex.Text = "Sex";
            // 
            // lblDateOfBirth
            // 
            lblDateOfBirth.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDateOfBirth.BackColor = Color.Transparent;
            lblDateOfBirth.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDateOfBirth.Location = new Point(651, 339);
            lblDateOfBirth.Name = "lblDateOfBirth";
            lblDateOfBirth.Size = new Size(84, 17);
            lblDateOfBirth.TabIndex = 32;
            lblDateOfBirth.Text = "Date of Birth";
            // 
            // txtSexValue
            // 
            txtSexValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSexValue.BorderRadius = 5;
            txtSexValue.CustomizableEdges = customizableEdges25;
            txtSexValue.DefaultText = "";
            txtSexValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSexValue.ForeColor = Color.Black;
            txtSexValue.Location = new Point(836, 274);
            txtSexValue.Name = "txtSexValue";
            txtSexValue.PlaceholderText = "";
            txtSexValue.ReadOnly = true;
            txtSexValue.SelectedText = "";
            txtSexValue.ShadowDecoration.CustomizableEdges = customizableEdges26;
            txtSexValue.Size = new Size(115, 24);
            txtSexValue.TabIndex = 24;
            txtSexValue.TabStop = false;
            // 
            // txtDateOfBirthValue
            // 
            txtDateOfBirthValue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtDateOfBirthValue.BorderRadius = 5;
            txtDateOfBirthValue.CustomizableEdges = customizableEdges27;
            txtDateOfBirthValue.DefaultText = "";
            txtDateOfBirthValue.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDateOfBirthValue.ForeColor = Color.Black;
            txtDateOfBirthValue.Location = new Point(649, 368);
            txtDateOfBirthValue.Name = "txtDateOfBirthValue";
            txtDateOfBirthValue.PlaceholderText = "";
            txtDateOfBirthValue.ReadOnly = true;
            txtDateOfBirthValue.SelectedText = "";
            txtDateOfBirthValue.ShadowDecoration.CustomizableEdges = customizableEdges28;
            txtDateOfBirthValue.Size = new Size(302, 40);
            txtDateOfBirthValue.TabIndex = 26;
            txtDateOfBirthValue.TabStop = false;
            // 
            // ResidentProfileControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(lblPersonalInformation);
            Controls.Add(lblSex);
            Controls.Add(lblDateOfBirth);
            Controls.Add(txtSexValue);
            Controls.Add(txtDateOfBirthValue);
            Controls.Add(picProfile);
            Controls.Add(pnlDeleteAccount);
            Controls.Add(txtFirstNameValue);
            Controls.Add(txtLastNameValue);
            Controls.Add(txtMiddleNameValue);
            Controls.Add(txtSuffixValue);
            Controls.Add(pnlHeader);
            Controls.Add(txtContactNumberValue);
            Controls.Add(lblAddress);
            Controls.Add(txtAddressValue);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblMiddleName);
            Controls.Add(lblSuffix);
            Controls.Add(lblContactNumber);
            Controls.Add(lblEmail);
            Controls.Add(btnSaveChanges);
            Controls.Add(txtEmailValue);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ResidentProfileControl";
            Size = new Size(1000, 761);
            Load += ResidentProfileControl_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDeleteAccount.ResumeLayout(false);
            pnlDeleteAccount.PerformLayout();
            ((ISupportInitialize)picProfile).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Guna.UI2.WinForms.Guna2HtmlLabel lblEmail;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblContactNumber;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblAddress;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblMiddleName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSuffix;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblLastName;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblFirstName;
        private Guna.UI2.WinForms.Guna2Button btnSaveChanges;
        private Guna.UI2.WinForms.Guna2TextBox txtEmailValue;
        private Guna.UI2.WinForms.Guna2TextBox txtContactNumberValue;
        private Guna.UI2.WinForms.Guna2TextBox txtAddressValue;
        private Guna.UI2.WinForms.Guna2TextBox txtMiddleNameValue;
        private Guna.UI2.WinForms.Guna2TextBox txtSuffixValue;
        private Guna.UI2.WinForms.Guna2TextBox txtLastNameValue;
        private Guna.UI2.WinForms.Guna2TextBox txtFirstNameValue;
        private Guna.UI2.WinForms.Guna2Panel pnlDeleteAccount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDeleteAccountDescription;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDeleteAccountTitle;
        private Guna.UI2.WinForms.Guna2Button btnDeleteAccount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPersonalInformation;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSex;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDateOfBirth;
        private Guna.UI2.WinForms.Guna2TextBox txtSexValue;
        private Guna.UI2.WinForms.Guna2TextBox txtDateOfBirthValue;
        private Guna.UI2.WinForms.Guna2PictureBox picProfile;
    }
}
