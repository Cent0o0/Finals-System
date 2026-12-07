using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentEditProfileControl
    {
        private IContainer components = null!;
        private Panel pnlHeader = null!;
        private Panel pnlContent = null!;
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlHeader = new Panel();
            pnlContent = new Panel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblEmail = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblContactNumber = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblAddress = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblMiddleName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSuffix = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblLastName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblFirstName = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnSaveChanges = new Guna.UI2.WinForms.Guna2Button();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            txtContactNumber = new Guna.UI2.WinForms.Guna2TextBox();
            txtAddress = new Guna.UI2.WinForms.Guna2TextBox();
            txtMiddleName = new Guna.UI2.WinForms.Guna2TextBox();
            cmbSuffix = new ComboBox();
            txtLastName = new Guna.UI2.WinForms.Guna2TextBox();
            txtFirstName = new Guna.UI2.WinForms.Guna2TextBox();
            btnCancel = new Guna.UI2.WinForms.Guna2Button();
            picProfile = new Guna.UI2.WinForms.Guna2PictureBox();
            btnChoosePicture = new Guna.UI2.WinForms.Guna2Button();
            btnRemovePicture = new Guna.UI2.WinForms.Guna2Button();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            cmbSex = new ComboBox();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dtpDateOfBirth = new Guna.UI2.WinForms.Guna2DateTimePicker();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlHeader.SuspendLayout();
            pnlContent.SuspendLayout();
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
            lblTitle.Location = new Point(23, 27);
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
            lblSubtitle.Location = new Point(25, 72);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(179, 18);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Edit your personal information. ";
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(651, 318);
            lblEmail.Margin = new Padding(3, 4, 3, 4);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(40, 17);
            lblEmail.TabIndex = 8;
            lblEmail.Text = "Email";
            // 
            // lblContactNumber
            // 
            lblContactNumber.BackColor = Color.Transparent;
            lblContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNumber.Location = new Point(270, 232);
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
            lblAddress.Location = new Point(270, 318);
            lblAddress.Margin = new Padding(3, 4, 3, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(56, 17);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // lblMiddleName
            // 
            lblMiddleName.BackColor = Color.Transparent;
            lblMiddleName.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMiddleName.Location = new Point(270, 138);
            lblMiddleName.Margin = new Padding(3, 4, 3, 4);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Size = new Size(87, 17);
            lblMiddleName.TabIndex = 4;
            lblMiddleName.Text = "Middle Name";
            // 
            // lblSuffix
            // 
            lblSuffix.BackColor = Color.Transparent;
            lblSuffix.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSuffix.Location = new Point(651, 135);
            lblSuffix.Margin = new Padding(3, 4, 3, 4);
            lblSuffix.Name = "lblSuffix";
            lblSuffix.Size = new Size(39, 17);
            lblSuffix.TabIndex = 11;
            lblSuffix.Text = "Suffix";
            // 
            // lblLastName
            // 
            lblLastName.BackColor = Color.Transparent;
            lblLastName.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(651, 42);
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
            lblFirstName.Location = new Point(270, 42);
            lblFirstName.Margin = new Padding(3, 4, 3, 4);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(74, 17);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name";
            // 
            // btnSaveChanges
            // 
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
            btnSaveChanges.Location = new Point(810, 422);
            btnSaveChanges.Margin = new Padding(3, 4, 3, 4);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSaveChanges.Size = new Size(155, 42);
            btnSaveChanges.TabIndex = 22;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // txtEmail
            // 
            txtEmail.BorderColor = Color.Black;
            txtEmail.BorderRadius = 5;
            txtEmail.CustomizableEdges = customizableEdges3;
            txtEmail.DefaultText = "";
            txtEmail.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmail.ForeColor = Color.Black;
            txtEmail.Location = new Point(651, 344);
            txtEmail.Margin = new Padding(3, 5, 3, 5);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "";
            txtEmail.ReadOnly = true;
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtEmail.Size = new Size(304, 40);
            txtEmail.TabIndex = 9;
            // 
            // txtContactNumber
            // 
            txtContactNumber.BorderColor = Color.Black;
            txtContactNumber.BorderRadius = 5;
            txtContactNumber.CustomizableEdges = customizableEdges5;
            txtContactNumber.DefaultText = "";
            txtContactNumber.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNumber.ForeColor = Color.Black;
            txtContactNumber.Location = new Point(270, 261);
            txtContactNumber.Margin = new Padding(3, 5, 3, 5);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "";
            txtContactNumber.SelectedText = "";
            txtContactNumber.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtContactNumber.Size = new Size(300, 40);
            txtContactNumber.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.BorderColor = Color.Black;
            txtAddress.BorderRadius = 5;
            txtAddress.CustomizableEdges = customizableEdges7;
            txtAddress.DefaultText = "";
            txtAddress.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.ForeColor = Color.Black;
            txtAddress.Location = new Point(270, 344);
            txtAddress.Margin = new Padding(3, 5, 3, 5);
            txtAddress.MaxLength = 200;
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "";
            txtAddress.ReadOnly = true;
            txtAddress.SelectedText = "";
            txtAddress.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtAddress.Size = new Size(300, 40);
            txtAddress.TabIndex = 8;
            // 
            // txtMiddleName
            // 
            txtMiddleName.BorderColor = Color.Black;
            txtMiddleName.BorderRadius = 5;
            txtMiddleName.CustomizableEdges = customizableEdges9;
            txtMiddleName.DefaultText = "";
            txtMiddleName.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleName.ForeColor = Color.Black;
            txtMiddleName.Location = new Point(270, 167);
            txtMiddleName.Margin = new Padding(3, 5, 3, 5);
            txtMiddleName.MaxLength = 50;
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.PlaceholderText = "";
            txtMiddleName.SelectedText = "";
            txtMiddleName.ShadowDecoration.CustomizableEdges = customizableEdges10;
            txtMiddleName.Size = new Size(300, 40);
            txtMiddleName.TabIndex = 5;
            // 
            // cmbSuffix
            // 
            cmbSuffix.BackColor = Color.White;
            cmbSuffix.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSuffix.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSuffix.FormattingEnabled = true;
            cmbSuffix.Items.AddRange(new object[] { "", "Jr.", "Sr.", "II", "III", "IV" });
            cmbSuffix.Location = new Point(651, 167);
            cmbSuffix.Margin = new Padding(3, 4, 3, 4);
            cmbSuffix.Name = "cmbSuffix";
            cmbSuffix.Size = new Size(115, 24);
            cmbSuffix.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.BorderColor = Color.Black;
            txtLastName.BorderRadius = 5;
            txtLastName.CustomizableEdges = customizableEdges11;
            txtLastName.DefaultText = "";
            txtLastName.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.ForeColor = Color.Black;
            txtLastName.Location = new Point(651, 71);
            txtLastName.Margin = new Padding(3, 5, 3, 5);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "";
            txtLastName.SelectedText = "";
            txtLastName.ShadowDecoration.CustomizableEdges = customizableEdges12;
            txtLastName.Size = new Size(300, 40);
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
            txtFirstName.Location = new Point(270, 71);
            txtFirstName.Margin = new Padding(3, 5, 3, 5);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "";
            txtFirstName.SelectedText = "";
            txtFirstName.ShadowDecoration.CustomizableEdges = customizableEdges14;
            txtFirstName.Size = new Size(300, 40);
            txtFirstName.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Transparent;
            btnCancel.BorderColor = Color.FromArgb(18, 52, 86);
            btnCancel.BorderRadius = 5;
            btnCancel.BorderThickness = 1;
            btnCancel.CustomizableEdges = customizableEdges15;
            btnCancel.DisabledState.BorderColor = Color.DarkGray;
            btnCancel.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancel.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancel.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancel.FillColor = Color.White;
            btnCancel.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.FromArgb(18, 52, 86);
            btnCancel.Location = new Point(34, 422);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.ShadowDecoration.CustomizableEdges = customizableEdges16;
            btnCancel.Size = new Size(155, 42);
            btnCancel.TabIndex = 21;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // picProfile
            // 
            picProfile.BorderStyle = BorderStyle.FixedSingle;
            picProfile.CustomizableEdges = customizableEdges17;
            picProfile.FillColor = Color.DimGray;
            picProfile.ImageRotate = 0F;
            picProfile.Location = new Point(25, 26);
            picProfile.Name = "picProfile";
            picProfile.ShadowDecoration.CustomizableEdges = customizableEdges18;
            picProfile.Size = new Size(207, 199);
            picProfile.TabIndex = 14;
            picProfile.TabStop = false;
            // 
            // btnChoosePicture
            // 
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
            btnChoosePicture.Location = new Point(48, 262);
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
            btnRemovePicture.Location = new Point(49, 344);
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
            guna2HtmlLabel1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.ForeColor = Color.FromArgb(18, 52, 86);
            guna2HtmlLabel1.Location = new Point(270, 8);
            guna2HtmlLabel1.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(162, 21);
            guna2HtmlLabel1.TabIndex = 2;
            guna2HtmlLabel1.Text = "Personal Information";
            // 
            // cmbSex
            // 
            cmbSex.AutoCompleteCustomSource.AddRange(new string[] { "Male, Female" });
            cmbSex.BackColor = Color.White;
            cmbSex.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSex.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSex.FormattingEnabled = true;
            cmbSex.Items.AddRange(new object[] { "", "Jr.", "Sr.", "II", "III", "IV" });
            cmbSex.Location = new Point(836, 167);
            cmbSex.Margin = new Padding(3, 4, 3, 4);
            cmbSex.Name = "cmbSex";
            cmbSex.Size = new Size(115, 24);
            cmbSex.TabIndex = 17;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(836, 135);
            guna2HtmlLabel2.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(27, 17);
            guna2HtmlLabel2.TabIndex = 18;
            guna2HtmlLabel2.Text = "Sex";
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.BackColor = Color.Wheat;
            dtpDateOfBirth.Checked = true;
            dtpDateOfBirth.CustomizableEdges = customizableEdges23;
            dtpDateOfBirth.FillColor = Color.White;
            dtpDateOfBirth.Font = new Font("Segoe UI", 9F);
            dtpDateOfBirth.Format = DateTimePickerFormat.Long;
            dtpDateOfBirth.Location = new Point(649, 261);
            dtpDateOfBirth.MaxDate = new DateTime(9998, 12, 31, 0, 0, 0, 0);
            dtpDateOfBirth.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.ShadowDecoration.CustomizableEdges = customizableEdges24;
            dtpDateOfBirth.Size = new Size(302, 40);
            dtpDateOfBirth.TabIndex = 19;
            dtpDateOfBirth.Value = new DateTime(2026, 12, 7, 5, 38, 26, 60);
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel3.Location = new Point(651, 232);
            guna2HtmlLabel3.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(84, 17);
            guna2HtmlLabel3.TabIndex = 20;
            guna2HtmlLabel3.Text = "Date of Birth";
            // 
            // ResidentEditProfileControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMargin = new Size(0, 28);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 107);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1000, 654);
            pnlContent.TabIndex = 1;
            pnlContent.Controls.Add(guna2HtmlLabel3);
            pnlContent.Controls.Add(dtpDateOfBirth);
            pnlContent.Controls.Add(cmbSex);
            pnlContent.Controls.Add(guna2HtmlLabel2);
            pnlContent.Controls.Add(guna2HtmlLabel1);
            pnlContent.Controls.Add(btnRemovePicture);
            pnlContent.Controls.Add(btnChoosePicture);
            pnlContent.Controls.Add(picProfile);
            pnlContent.Controls.Add(btnCancel);
            pnlContent.Controls.Add(txtFirstName);
            pnlContent.Controls.Add(txtLastName);
            pnlContent.Controls.Add(txtMiddleName);
            pnlContent.Controls.Add(cmbSuffix);
            pnlContent.Controls.Add(txtContactNumber);
            pnlContent.Controls.Add(lblAddress);
            pnlContent.Controls.Add(txtAddress);
            pnlContent.Controls.Add(lblFirstName);
            pnlContent.Controls.Add(lblLastName);
            pnlContent.Controls.Add(lblMiddleName);
            pnlContent.Controls.Add(lblSuffix);
            pnlContent.Controls.Add(lblContactNumber);
            pnlContent.Controls.Add(lblEmail);
            pnlContent.Controls.Add(btnSaveChanges);
            pnlContent.Controls.Add(txtEmail);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ResidentEditProfileControl";
            Size = new Size(1000, 761);
            Load += ResidentEditProfileControl_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((ISupportInitialize)picProfile).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(true);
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
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtContactNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtMiddleName;
        private ComboBox cmbSuffix;
        private Guna.UI2.WinForms.Guna2TextBox txtLastName;
        private Guna.UI2.WinForms.Guna2TextBox txtFirstName;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private Guna.UI2.WinForms.Guna2PictureBox picProfile;
        private Guna.UI2.WinForms.Guna2Button btnChoosePicture;
        private Guna.UI2.WinForms.Guna2Button btnRemovePicture;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private ComboBox cmbSex;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpDateOfBirth;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
    }
}
