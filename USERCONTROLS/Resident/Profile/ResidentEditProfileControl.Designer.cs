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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges17 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges18 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges19 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges20 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges21 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges22 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges23 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges24 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges25 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges26 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges27 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges28 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges29 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges30 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges31 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges32 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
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
            pictureBox1 = new PictureBox();
            pnlHeader.SuspendLayout();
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
            lblTitle.Location = new Point(129, 22);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(182, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Edit Profile";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(129, 72);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(213, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Edit your personal information. ";
            // 
            // lblUsername
            // 
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.Location = new Point(43, 459);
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
            lblContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblContactNumber.Location = new Point(515, 251);
            lblContactNumber.Margin = new Padding(3, 4, 3, 4);
            lblContactNumber.Name = "lblContactNumber";
            lblContactNumber.Size = new Size(134, 20);
            lblContactNumber.TabIndex = 6;
            lblContactNumber.Text = "Contact Number";
            // 
            // lblAddress
            // 
            lblAddress.BackColor = Color.Transparent;
            lblAddress.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAddress.Location = new Point(42, 355);
            lblAddress.Margin = new Padding(3, 4, 3, 4);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(70, 20);
            lblAddress.TabIndex = 10;
            lblAddress.Text = "Address";
            // 
            // lblMiddleInitial
            // 
            lblMiddleInitial.BackColor = Color.Transparent;
            lblMiddleInitial.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMiddleInitial.Location = new Point(45, 251);
            lblMiddleInitial.Margin = new Padding(3, 4, 3, 4);
            lblMiddleInitial.Name = "lblMiddleInitial";
            lblMiddleInitial.Size = new Size(26, 20);
            lblMiddleInitial.TabIndex = 4;
            lblMiddleInitial.Text = "M.I";
            // 
            // lblSuffix
            // 
            lblSuffix.BackColor = Color.Transparent;
            lblSuffix.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            lblLastName.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastName.Location = new Point(518, 147);
            lblLastName.Margin = new Padding(3, 4, 3, 4);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(88, 20);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name";
            // 
            // lblFirstName
            // 
            lblFirstName.BackColor = Color.Transparent;
            lblFirstName.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            btnSaveChanges.CustomizableEdges = customizableEdges17;
            btnSaveChanges.DisabledState.BorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSaveChanges.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSaveChanges.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSaveChanges.FillColor = Color.FromArgb(18, 52, 86);
            btnSaveChanges.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSaveChanges.ForeColor = Color.White;
            btnSaveChanges.Location = new Point(760, 653);
            btnSaveChanges.Margin = new Padding(3, 4, 3, 4);
            btnSaveChanges.Name = "btnSaveChanges";
            btnSaveChanges.ShadowDecoration.CustomizableEdges = customizableEdges18;
            btnSaveChanges.Size = new Size(155, 60);
            btnSaveChanges.TabIndex = 10;
            btnSaveChanges.Text = "Save Changes";
            btnSaveChanges.Click += btnSaveChanges_Click;
            // 
            // txtUsername
            // 
            txtUsername.BorderColor = Color.Black;
            txtUsername.BorderRadius = 5;
            txtUsername.CustomizableEdges = customizableEdges19;
            txtUsername.DefaultText = "";
            txtUsername.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.Black;
            txtUsername.Location = new Point(39, 488);
            txtUsername.Margin = new Padding(3, 5, 3, 5);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "";
            txtUsername.SelectedText = "";
            txtUsername.ShadowDecoration.CustomizableEdges = customizableEdges20;
            txtUsername.Size = new Size(400, 48);
            txtUsername.TabIndex = 9;
            // 
            // txtContactNumber
            // 
            txtContactNumber.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtContactNumber.BorderColor = Color.Black;
            txtContactNumber.BorderRadius = 5;
            txtContactNumber.CustomizableEdges = customizableEdges21;
            txtContactNumber.DefaultText = "";
            txtContactNumber.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtContactNumber.ForeColor = Color.Black;
            txtContactNumber.Location = new Point(515, 280);
            txtContactNumber.Margin = new Padding(3, 5, 3, 5);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.PlaceholderText = "";
            txtContactNumber.SelectedText = "";
            txtContactNumber.ShadowDecoration.CustomizableEdges = customizableEdges22;
            txtContactNumber.Size = new Size(400, 48);
            txtContactNumber.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BorderColor = Color.Black;
            txtAddress.BorderRadius = 5;
            txtAddress.CustomizableEdges = customizableEdges23;
            txtAddress.DefaultText = "";
            txtAddress.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAddress.ForeColor = Color.Black;
            txtAddress.Location = new Point(39, 384);
            txtAddress.Margin = new Padding(3, 5, 3, 5);
            txtAddress.MaxLength = 200;
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "";
            txtAddress.SelectedText = "";
            txtAddress.ShadowDecoration.CustomizableEdges = customizableEdges24;
            txtAddress.Size = new Size(690, 48);
            txtAddress.TabIndex = 8;
            // 
            // txtMiddleInitial
            // 
            txtMiddleInitial.BorderColor = Color.Black;
            txtMiddleInitial.BorderRadius = 5;
            txtMiddleInitial.CustomizableEdges = customizableEdges25;
            txtMiddleInitial.DefaultText = "";
            txtMiddleInitial.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMiddleInitial.ForeColor = Color.Black;
            txtMiddleInitial.Location = new Point(39, 280);
            txtMiddleInitial.Margin = new Padding(3, 5, 3, 5);
            txtMiddleInitial.MaxLength = 1;
            txtMiddleInitial.Name = "txtMiddleInitial";
            txtMiddleInitial.PlaceholderText = "";
            txtMiddleInitial.SelectedText = "";
            txtMiddleInitial.ShadowDecoration.CustomizableEdges = customizableEdges26;
            txtMiddleInitial.Size = new Size(183, 48);
            txtMiddleInitial.TabIndex = 5;
            // 
            // cmbSuffix
            // 
            cmbSuffix.BackColor = SystemColors.InactiveCaptionText;
            cmbSuffix.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSuffix.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbSuffix.FormattingEnabled = true;
            cmbSuffix.Items.AddRange(new object[] { "", "Jr.", "Sr.", "II", "III", "IV" });
            cmbSuffix.Location = new Point(240, 288);
            cmbSuffix.Margin = new Padding(3, 4, 3, 4);
            cmbSuffix.Name = "cmbSuffix";
            cmbSuffix.Size = new Size(182, 27);
            cmbSuffix.TabIndex = 6;
            // 
            // txtLastName
            // 
            txtLastName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtLastName.BorderColor = Color.Black;
            txtLastName.BorderRadius = 5;
            txtLastName.CustomizableEdges = customizableEdges27;
            txtLastName.DefaultText = "";
            txtLastName.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLastName.ForeColor = Color.Black;
            txtLastName.Location = new Point(517, 176);
            txtLastName.Margin = new Padding(3, 5, 3, 5);
            txtLastName.Name = "txtLastName";
            txtLastName.PlaceholderText = "";
            txtLastName.SelectedText = "";
            txtLastName.ShadowDecoration.CustomizableEdges = customizableEdges28;
            txtLastName.Size = new Size(400, 48);
            txtLastName.TabIndex = 3;
            // 
            // txtFirstName
            // 
            txtFirstName.BorderColor = Color.Black;
            txtFirstName.BorderRadius = 5;
            txtFirstName.CustomizableEdges = customizableEdges29;
            txtFirstName.DefaultText = "";
            txtFirstName.Font = new Font("Arial", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtFirstName.ForeColor = Color.Black;
            txtFirstName.Location = new Point(39, 176);
            txtFirstName.Margin = new Padding(3, 5, 3, 5);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.PlaceholderText = "";
            txtFirstName.SelectedText = "";
            txtFirstName.ShadowDecoration.CustomizableEdges = customizableEdges30;
            txtFirstName.Size = new Size(400, 48);
            txtFirstName.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.Transparent;
            btnCancel.BorderColor = Color.Red;
            btnCancel.BorderRadius = 5;
            btnCancel.BorderThickness = 1;
            btnCancel.CustomizableEdges = customizableEdges31;
            btnCancel.DisabledState.BorderColor = Color.DarkGray;
            btnCancel.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCancel.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCancel.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCancel.FillColor = Color.Transparent;
            btnCancel.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.ForeColor = Color.Red;
            btnCancel.Location = new Point(574, 653);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.ShadowDecoration.CustomizableEdges = customizableEdges32;
            btnCancel.Size = new Size(155, 60);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = Properties.Resources.download__7_;
            pictureBox1.Location = new Point(14, 9);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(98, 95);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // ResidentEditProfileControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(871, 650);
            BackColor = Color.White;
            BackgroundImage = Properties.Resources._new;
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
            Size = new Size(995, 867);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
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
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtContactNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtMiddleInitial;
        private ComboBox cmbSuffix;
        private Guna.UI2.WinForms.Guna2TextBox txtLastName;
        private Guna.UI2.WinForms.Guna2TextBox txtFirstName;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private PictureBox pictureBox1;
    }
}
