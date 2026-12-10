using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ChangePasswordControl
    {
        private IContainer components = null!;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlCard = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNewPassword = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblConfirmPassword = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPassword = null!;
        private Guna.UI2.WinForms.Guna2Button btnSavePassword = null!;
        private Guna.UI2.WinForms.Guna2Button btnBackToLogin = null!;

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            chkShowPassword = new Guna.UI2.WinForms.Guna2CheckBox();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblNewPassword = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            lblConfirmPassword = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtConfirmPassword = new Guna.UI2.WinForms.Guna2TextBox();
            btnSavePassword = new Guna.UI2.WinForms.Guna2Button();
            btnBackToLogin = new Guna.UI2.WinForms.Guna2Button();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BorderColor = Color.Black;
            pnlCard.BorderRadius = 10;
            pnlCard.BorderThickness = 1;
            pnlCard.Controls.Add(chkShowPassword);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblNewPassword);
            pnlCard.Controls.Add(txtNewPassword);
            pnlCard.Controls.Add(lblConfirmPassword);
            pnlCard.Controls.Add(txtConfirmPassword);
            pnlCard.Controls.Add(btnSavePassword);
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.CustomizableEdges = customizableEdges9;
            pnlCard.FillColor2 = SystemColors.ActiveCaption;
            pnlCard.Location = new Point(342, 50);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges10;
            pnlCard.Size = new Size(550, 650);
            pnlCard.TabIndex = 1;
            // 
            // chkShowPassword
            // 
            chkShowPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            chkShowPassword.AutoSize = true;
            chkShowPassword.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            chkShowPassword.CheckedState.BorderRadius = 0;
            chkShowPassword.CheckedState.BorderThickness = 0;
            chkShowPassword.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            chkShowPassword.Font = new Font("Arial Rounded MT Bold", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowPassword.ForeColor = Color.FromArgb(18, 52, 86);
            chkShowPassword.Location = new Point(105, 333);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(111, 16);
            chkShowPassword.TabIndex = 8;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            chkShowPassword.UncheckedState.BorderRadius = 0;
            chkShowPassword.UncheckedState.BorderThickness = 0;
            chkShowPassword.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(550, 144);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Change Password";
            lblTitle.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblNewPassword
            // 
            lblNewPassword.BackColor = Color.Transparent;
            lblNewPassword.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNewPassword.Location = new Point(105, 168);
            lblNewPassword.Margin = new Padding(3, 4, 3, 4);
            lblNewPassword.Name = "lblNewPassword";
            lblNewPassword.Size = new Size(99, 17);
            lblNewPassword.TabIndex = 2;
            lblNewPassword.Text = "New Password";
            // 
            // txtNewPassword
            // 
            txtNewPassword.BorderColor = Color.Black;
            txtNewPassword.BorderRadius = 5;
            txtNewPassword.CustomizableEdges = customizableEdges1;
            txtNewPassword.DefaultText = "";
            txtNewPassword.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtNewPassword.ForeColor = Color.Black;
            txtNewPassword.Location = new Point(105, 192);
            txtNewPassword.Margin = new Padding(3, 5, 3, 5);
            txtNewPassword.MaxLength = 255;
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PlaceholderText = "Enter a new password";
            txtNewPassword.SelectedText = "";
            txtNewPassword.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtNewPassword.Size = new Size(346, 40);
            txtNewPassword.TabIndex = 3;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.BackColor = Color.Transparent;
            lblConfirmPassword.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConfirmPassword.Location = new Point(105, 263);
            lblConfirmPassword.Margin = new Padding(3, 4, 3, 4);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(122, 17);
            lblConfirmPassword.TabIndex = 4;
            lblConfirmPassword.Text = "Confirm Password";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.BorderColor = Color.Black;
            txtConfirmPassword.BorderRadius = 5;
            txtConfirmPassword.CustomizableEdges = customizableEdges3;
            txtConfirmPassword.DefaultText = "";
            txtConfirmPassword.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtConfirmPassword.ForeColor = Color.Black;
            txtConfirmPassword.Location = new Point(105, 287);
            txtConfirmPassword.Margin = new Padding(3, 5, 3, 5);
            txtConfirmPassword.MaxLength = 255;
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.PlaceholderText = "Re-enter your new password";
            txtConfirmPassword.SelectedText = "";
            txtConfirmPassword.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtConfirmPassword.Size = new Size(346, 40);
            txtConfirmPassword.TabIndex = 5;
            // 
            // btnSavePassword
            // 
            btnSavePassword.BorderRadius = 5;
            btnSavePassword.CustomizableEdges = customizableEdges5;
            btnSavePassword.FillColor = Color.FromArgb(18, 52, 86);
            btnSavePassword.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSavePassword.ForeColor = Color.White;
            btnSavePassword.Location = new Point(105, 417);
            btnSavePassword.Margin = new Padding(3, 4, 3, 4);
            btnSavePassword.Name = "btnSavePassword";
            btnSavePassword.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnSavePassword.Size = new Size(346, 46);
            btnSavePassword.TabIndex = 6;
            btnSavePassword.Text = "Change Password";
            btnSavePassword.Click += btnSavePassword_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.BorderRadius = 5;
            btnBackToLogin.CustomizableEdges = customizableEdges7;
            btnBackToLogin.FillColor = Color.Transparent;
            btnBackToLogin.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToLogin.Location = new Point(174, 483);
            btnBackToLogin.Margin = new Padding(3, 4, 3, 4);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnBackToLogin.Size = new Size(202, 38);
            btnBackToLogin.TabIndex = 7;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseTransparentBackground = true;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // ChangePasswordControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Controls.Add(pnlCard);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ChangePasswordControl";
            Size = new Size(1250, 761);
            Load += ChangePasswordControl_Load;
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2CheckBox chkShowPassword;
    }
}
