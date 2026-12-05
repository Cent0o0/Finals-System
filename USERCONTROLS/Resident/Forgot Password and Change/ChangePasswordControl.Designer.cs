using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ChangePasswordControl
    {
        private IContainer components = null!;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlLeft = null!;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlCard = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNewPassword = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblConfirmPassword = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword = null!;
        private Guna.UI2.WinForms.Guna2Button btnSavePassword = null!;
        private Guna.UI2.WinForms.Guna2Button btnBackToLogin = null!;
        private PictureBox pictureBox1 = null!;
        private Label label1 = null!;
        private Label label2 = null!;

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlLeft = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            label1 = new Label();
            pnlCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblNewPassword = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            lblConfirmPassword = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            btnSavePassword = new Guna.UI2.WinForms.Guna2Button();
            btnBackToLogin = new Guna.UI2.WinForms.Guna2Button();
            pnlLeft.SuspendLayout();
            ((ISupportInitialize)pictureBox1).BeginInit();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(pictureBox1);
            pnlLeft.Controls.Add(label2);
            pnlLeft.Controls.Add(label1);
            pnlLeft.CustomizableEdges = customizableEdges1;
            pnlLeft.Dock = DockStyle.Top;
            pnlLeft.FillColor = Color.FromArgb(18, 52, 86);
            pnlLeft.FillColor2 = Color.FromArgb(18, 52, 86);
            pnlLeft.FillColor3 = Color.FromArgb(18, 52, 86);
            pnlLeft.FillColor4 = Color.FromArgb(18, 52, 86);
            pnlLeft.Location = new Point(0, 0);
            pnlLeft.Margin = new Padding(3, 4, 3, 4);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlLeft.Size = new Size(1409, 160);
            pnlLeft.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(18, 52, 86);
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = Properties.Resources.lock__1_1;
            pictureBox1.Location = new Point(27, 19);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(105, 123);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.BackColor = Color.FromArgb(18, 52, 86);
            label2.ForeColor = Color.White;
            label2.Location = new Point(155, 88);
            label2.Name = "label2";
            label2.Size = new Size(1211, 37);
            label2.TabIndex = 1;
            label2.Text = "Keep your account protected with a strong password.";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.BackColor = Color.FromArgb(18, 52, 86);
            label1.Font = new Font("Arial", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(155, 27);
            label1.Name = "label1";
            label1.Size = new Size(1211, 56);
            label1.TabIndex = 0;
            label1.Text = "Secure Your Resident Account Portal";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCard
            // 
            pnlCard.BorderColor = Color.Black;
            pnlCard.BorderRadius = 10;
            pnlCard.BorderThickness = 1;
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblNewPassword);
            pnlCard.Controls.Add(txtNewPassword);
            pnlCard.Controls.Add(lblConfirmPassword);
            pnlCard.Controls.Add(txtConfirmPassword);
            pnlCard.Controls.Add(btnSavePassword);
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.CustomizableEdges = customizableEdges11;
            pnlCard.FillColor2 = SystemColors.ActiveCaption;
            pnlCard.Location = new Point(391, 240);
            pnlCard.Margin = new Padding(3, 5, 3, 5);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlCard.Size = new Size(629, 693);
            pnlCard.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial", 20.25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(57, 60);
            lblTitle.Margin = new Padding(3, 5, 3, 5);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(297, 42);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Change Password";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F);
            lblSubtitle.Location = new Point(57, 123);
            lblSubtitle.Margin = new Padding(3, 5, 3, 5);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(352, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Choose a new password for your resident account.";
            // 
            // lblNewPassword
            // 
            lblNewPassword.BackColor = Color.Transparent;
            lblNewPassword.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNewPassword.Location = new Point(57, 213);
            lblNewPassword.Margin = new Padding(3, 5, 3, 5);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(121, 20);
            lblNewPassword.TabIndex = 2;
            lblNewPassword.Text = "New Password";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderColor = Color.Black;
            txtNewPassword.BorderRadius = 5;
            txtNewPassword.CustomizableEdges = customizableEdges3;
            txtNewPassword.DefaultText = "";
            txtNewPassword.Font = new Font("Arial", 9.75F);
            txtNewPassword.ForeColor = Color.Black;
            txtNewPassword.Location = new Point(57, 245);
            txtNewPassword.Margin = new Padding(3, 7, 3, 7);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '●';
            txtNewPassword.PlaceholderText = "Enter a new password";
            txtNewPassword.SelectedText = "";
            txtNewPassword.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtNewPassword.Size = new Size(514, 51);
            txtNewPassword.TabIndex = 3;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.BackColor = Color.Transparent;
            lblConfirmPassword.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConfirmPassword.Location = new Point(57, 327);
            lblConfirmPassword.Margin = new Padding(3, 5, 3, 5);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(148, 20);
            lblConfirmPassword.TabIndex = 4;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderColor = Color.Black;
            txtConfirmPassword.BorderRadius = 5;
            txtConfirmPassword.CustomizableEdges = customizableEdges5;
            txtConfirmPassword.DefaultText = "";
            txtConfirmPassword.Font = new Font("Arial", 9.75F);
            txtConfirmPassword.ForeColor = Color.Black;
            txtConfirmPassword.Location = new Point(57, 359);
            txtConfirmPassword.Margin = new Padding(3, 7, 3, 7);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.PlaceholderText = "Re-enter your new password";
            txtConfirmPassword.SelectedText = "";
            txtConfirmPassword.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtConfirmPassword.Size = new Size(514, 51);
            txtConfirmPassword.TabIndex = 5;
            // 
            // btnSavePassword
            // 
            btnSavePassword.BorderRadius = 5;
            btnSavePassword.CustomizableEdges = customizableEdges7;
            btnSavePassword.FillColor = Color.FromArgb(18, 52, 86);
            btnSavePassword.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSavePassword.ForeColor = Color.White;
            btnSavePassword.Location = new Point(57, 453);
            btnSavePassword.Margin = new Padding(3, 5, 3, 5);
            btnSavePassword.Name = "btnSavePassword";
            btnSavePassword.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnSavePassword.Size = new Size(514, 60);
            btnSavePassword.TabIndex = 6;
            btnSavePassword.Text = "Change Password";
            btnSavePassword.Click += btnSavePassword_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.BorderRadius = 5;
            btnBackToLogin.CustomizableEdges = customizableEdges9;
            btnBackToLogin.FillColor = Color.Transparent;
            btnBackToLogin.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToLogin.Location = new Point(199, 547);
            btnBackToLogin.Margin = new Padding(3, 5, 3, 5);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnBackToLogin.Size = new Size(231, 51);
            btnBackToLogin.TabIndex = 7;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseTransparentBackground = true;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // ChangePasswordControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlLeft);
            Controls.Add(pnlCard);
            Margin = new Padding(3, 5, 3, 5);
            Name = "ChangePasswordControl";
            Size = new Size(1409, 1015);
            pnlLeft.ResumeLayout(false);
            ((ISupportInitialize)pictureBox1).EndInit();
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }
    }
}
