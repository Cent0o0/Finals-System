using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentEditProfileControl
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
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
            txtUsername = new Guna.UI2.WinForms.Guna2TextBox();
            txtContactNumber = new Guna.UI2.WinForms.Guna2TextBox();
            txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            txtMiddleInitial = new Guna.UI2.WinForms.Guna2TextBox();
            cmbSuffix = new ComboBox();
            txtLastName = new Guna.UI2.WinForms.Guna2TextBox();
            txtFirstName = new Guna.UI2.WinForms.Guna2TextBox();
            btnCancel = new Guna.UI2.WinForms.Guna2Button();
            picProfile = new Guna.UI2.WinForms.Guna2PictureBox();
            btnChoosePicture = new Guna.UI2.WinForms.Guna2Button();
            btnRemovePicture = new Guna.UI2.WinForms.Guna2Button();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlHeader.SuspendLayout();
            ((ISupportInitialize)picProfile).BeginInit();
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
            pnlHeader.Size = new Size(1000, 107);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(31, 17);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(149, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Edit Profile";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(31, 67);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(179, 18);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Edit your personal information. ";
            // 
            // lblUsername
            // 
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(254, 449);
            lblUsername.Margin = new Padding(3, 4, 3, 4);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(70, 17);
            lblUsername.TabIndex = 8;
            lblUsername.Text = "Username";
            // 
            // lblContactNumber
            // 
            lblContactNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblContactNumber.BackColor = Color.Transparent;
            lblContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNumber.Location = new Point(630, 246);
            lblContactNumber.Margin = new Padding(3, 4, 3, 4);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(110, 17);
            lblContactNumber.TabIndex = 6;
            lblContactNumber.Text = "Contact Number";
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(250, 348);
            lblAddress.Margin = new Padding(3, 4, 3, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(56, 17);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // lblMiddleInitial
            // 
            lblMiddleInitial.BackColor = Color.Transparent;
            lblMiddleInitial.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMiddleInitial.Location = new Point(250, 246);
            lblMiddleInitial.Margin = new Padding(3, 4, 3, 4);
            lblMiddleInitial.Name = "lblMiddleInitial";
            lblMiddleInitial.Size = new Size(22, 17);
            lblMiddleInitial.TabIndex = 4;
            lblMiddleInitial.Text = "M.I";
            // 
            // lblSuffix
            // 
            lblSuffix.BackColor = Color.Transparent;
            lblSuffix.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSuffix.Location = new Point(451, 246);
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
            lblLastName.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(631, 150);
            lblLastName.Margin = new Padding(3, 4, 3, 4);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(72, 17);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // lblFirstName
            // 
            lblFirstName.BackColor = Color.Transparent;
            lblFirstName.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstName.Location = new Point(250, 150);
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
            btnSaveChanges.CustomizableEdges = customizableEdges1;
            btnSaveChanges.DisabledState.BorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSaveChanges.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSaveChanges.FillColor = Color.FromArgb(18, 52, 86);
            btnSaveChanges.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(810, 685);
            btnSaveChanges.Margin = new Padding(3, 4, 3, 4);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSaveChanges.Size = new Size(155, 40);
            btnSaveChanges.TabIndex = 10;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // txtUsername
            // 
            txtUsername.BorderColor = Color.Black;
            txtUsername.BorderRadius = 5;
            txtUsername.CustomizableEdges = customizableEdges3;
            txtUsername.DefaultText = "";
            txtUsername.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(250, 478);
            txtUsername.Margin = new Padding(3, 5, 3, 5);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "";
            txtUsername.SelectedText = "";
            txtUsername.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtUsername.Size = new Size(380, 40);
            txtUsername.TabIndex = 9;
            // 
            // txtContactNumber
            // 
            txtContactNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtContactNumber.BorderColor = Color.Black;
            txtContactNumber.BorderRadius = 5;
            txtContactNumber.CustomizableEdges = customizableEdges5;
            txtContactNumber.DefaultText = "";
            txtContactNumber.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNumber.ForeColor = Color.Black;
            txtContactNumber.Location = new Point(630, 275);
            txtContactNumber.Margin = new Padding(3, 5, 3, 5);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "";
            txtContactNumber.SelectedText = "";
            txtContactNumber.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtContactNumber.Size = new Size(335, 40);
            txtContactNumber.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BorderColor = Color.Black;
            txtAddress.BorderRadius = 5;
            txtAddress.CustomizableEdges = customizableEdges7;
            txtAddress.DefaultText = "";
            txtAddress.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.ForeColor = Color.Black;
            txtAddress.Location = new Point(250, 374);
            txtAddress.Margin = new Padding(3, 5, 3, 5);
            txtAddress.MaxLength = 200;
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "";
            txtAddress.SelectedText = "";
            txtAddress.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtAddress.Size = new Size(715, 40);
            txtAddress.TabIndex = 8;
            // 
            // txtMiddleInitial
            // 
            txtMiddleInitial.BorderColor = Color.Black;
            txtMiddleInitial.BorderRadius = 5;
            txtMiddleInitial.CustomizableEdges = customizableEdges9;
            txtMiddleInitial.DefaultText = "";
            txtMiddleInitial.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleInitial.ForeColor = Color.Black;
            txtMiddleInitial.Location = new Point(250, 275);
            txtMiddleInitial.Margin = new Padding(3, 5, 3, 5);
            txtMiddleInitial.MaxLength = 1;
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.PlaceholderText = "";
            txtMiddleInitial.SelectedText = "";
            txtMiddleInitial.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtMiddleInitial.Size = new Size(170, 40);
            txtMiddleInitial.TabIndex = 5;
            // 
            // cmbSuffix
            // 
            cmbSuffix.BackColor = SystemColors.InactiveCaptionText;
            cmbSuffix.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSuffix.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSuffix.FormattingEnabled = true;
            cmbSuffix.Items.AddRange(new object[] { "", "Jr.", "Sr.", "II", "III", "IV" });
            cmbSuffix.Location = new Point(451, 278);
            cmbSuffix.Margin = new Padding(3, 4, 3, 4);
            cmbSuffix.Name = "cmbSuffix";
            cmbSuffix.Size = new Size(115, 24);
            cmbSuffix.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtLastName.BorderColor = Color.Black;
            txtLastName.BorderRadius = 5;
            txtLastName.CustomizableEdges = customizableEdges11;
            txtLastName.DefaultText = "";
            txtLastName.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.ForeColor = Color.Black;
            txtLastName.Location = new Point(631, 179);
            txtLastName.Margin = new Padding(3, 5, 3, 5);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "";
            txtLastName.SelectedText = "";
            txtLastName.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtLastName.Size = new Size(334, 40);
            txtLastName.TabIndex = 3;
            // 
            // txtFirstName
            // 
            txtFirstName.BorderColor = Color.Black;
            txtFirstName.BorderRadius = 5;
            txtFirstName.CustomizableEdges = customizableEdges13;
            txtFirstName.DefaultText = "";
            txtFirstName.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.ForeColor = Color.Black;
            txtFirstName.Location = new Point(250, 179);
            txtFirstName.Margin = new Padding(3, 5, 3, 5);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "";
            txtFirstName.SelectedText = "";
            txtFirstName.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtFirstName.Size = new Size(316, 40);
            txtFirstName.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.Transparent;
            btnCancel.BorderRadius = 5;
            btnCancel.BorderThickness = 1;
            btnCancel.CustomizableEdges = customizableEdges15;
            btnCancel.DisabledState.BorderColor = Color.DarkGray;
            btnCancel.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancel.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancel.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancel.FillColor = Color.Transparent;
            btnCancel.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Black;
            btnCancel.Location = new Point(629, 685);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnCancel.Size = new Size(155, 40);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // picProfile
            // 
            picProfile.BorderStyle = BorderStyle.FixedSingle;
            picProfile.CustomizableEdges = customizableEdges17;
            picProfile.FillColor = Color.DimGray;
            picProfile.ImageRotate = 0F;
            picProfile.Location = new Point(31, 150);
            picProfile.Name = "picProfile";
            picProfile.ShadowDecoration.CustomizableEdges = customizableEdges18;
            picProfile.Size = new Size(194, 199);
            picProfile.TabIndex = 14;
            picProfile.TabStop = false;
            // 
            // btnChoosePicture
            // 
            btnChoosePicture.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnChoosePicture.BackColor = Color.Transparent;
            btnChoosePicture.BorderRadius = 5;
            btnChoosePicture.CustomizableEdges = customizableEdges19;
            btnChoosePicture.DisabledState.BorderColor = Color.DarkGray;
            btnChoosePicture.DisabledState.CustomBorderColor = Color.DarkGray;
            btnChoosePicture.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnChoosePicture.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnChoosePicture.FillColor = Color.FromArgb(18, 52, 86);
            btnChoosePicture.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChoosePicture.ForeColor = Color.White;
            btnChoosePicture.Location = new Point(48, 369);
            btnChoosePicture.Margin = new Padding(3, 4, 3, 4);
            btnChoosePicture.Name = "btnChoosePicture";
            btnChoosePicture.ShadowDecoration.CustomizableEdges = customizableEdges20;
            btnChoosePicture.Size = new Size(155, 40);
            btnChoosePicture.TabIndex = 15;
            btnChoosePicture.Text = "Choose Picture";
            btnChoosePicture.Click += btnChoosePicture_Click;
            // 
            // btnRemovePicture
            // 
            btnRemovePicture.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemovePicture.BackColor = Color.Transparent;
            btnRemovePicture.BorderColor = Color.FromArgb(192, 0, 0);
            btnRemovePicture.BorderRadius = 5;
            btnRemovePicture.BorderThickness = 1;
            btnRemovePicture.CustomizableEdges = customizableEdges21;
            btnRemovePicture.DisabledState.BorderColor = Color.DarkGray;
            btnRemovePicture.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRemovePicture.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRemovePicture.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRemovePicture.FillColor = Color.White;
            btnRemovePicture.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRemovePicture.ForeColor = Color.FromArgb(192, 0, 0);
            btnRemovePicture.Location = new Point(48, 426);
            btnRemovePicture.Margin = new Padding(3, 4, 3, 4);
            btnRemovePicture.Name = "btnRemovePicture";
            btnRemovePicture.ShadowDecoration.CustomizableEdges = customizableEdges22;
            btnRemovePicture.Size = new Size(155, 40);
            btnRemovePicture.TabIndex = 16;
            btnRemovePicture.Text = "Remove Picture";
            btnRemovePicture.Click += btnRemovePicture_Click;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.ForeColor = Color.FromArgb(18, 52, 86);
            guna2HtmlLabel1.Location = new Point(250, 116);
            guna2HtmlLabel1.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(213, 26);
            guna2HtmlLabel1.TabIndex = 2;
            guna2HtmlLabel1.Text = "Personal Information";
            // 
            // ResidentEditProfileControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(guna2HtmlLabel1);
            Controls.Add(btnRemovePicture);
            Controls.Add(btnChoosePicture);
            Controls.Add(picProfile);
            Controls.Add(btnCancel);
            Controls.Add(txtFirstName);
            Controls.Add(txtLastName);
            Controls.Add(txtMiddleInitial);
            Controls.Add(cmbSuffix);
            Controls.Add(pnlHeader);
            Controls.Add(txtContactNumber);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(lblFirstName);
            Controls.Add(lblLastName);
            Controls.Add(lblMiddleInitial);
            Controls.Add(lblSuffix);
            Controls.Add(lblContactNumber);
            Controls.Add(lblUsername);
            Controls.Add(btnSaveChanges);
            Controls.Add(txtUsername);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ResidentEditProfileControl";
            Size = new Size(1000, 761);
            Load += ResidentEditProfileControl_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((ISupportInitialize)picProfile).EndInit();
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
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtContactNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtMiddleInitial;
        private ComboBox cmbSuffix;
        private Guna.UI2.WinForms.Guna2TextBox txtLastName;
        private Guna.UI2.WinForms.Guna2TextBox txtFirstName;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2PictureBox picProfile;
        private Guna.UI2.WinForms.Guna2Button btnChoosePicture;
        private Guna.UI2.WinForms.Guna2Button btnRemovePicture;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
    }
}
