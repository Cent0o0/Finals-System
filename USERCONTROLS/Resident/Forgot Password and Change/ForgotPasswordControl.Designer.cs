using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ForgotPasswordControl
    {
        private IContainer components = null!;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlCard = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle = null!;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblEmail = null!;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail = null!;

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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblPhone = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtPhone = new Guna.UI2.WinForms.Guna2TextBox();
            btnVerify = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblEmail = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtEmail = new Guna.UI2.WinForms.Guna2TextBox();
            btnBackToLogin = new Guna.UI2.WinForms.Guna2Button();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BorderColor = Color.Black;
            pnlCard.BorderRadius = 10;
            pnlCard.BorderThickness = 1;
            pnlCard.Controls.Add(lblPhone);
            pnlCard.Controls.Add(txtPhone);
            pnlCard.Controls.Add(btnVerify);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(txtEmail);
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.CustomizableEdges = customizableEdges11;
            pnlCard.FillColor2 = SystemColors.ActiveCaption;
            pnlCard.Location = new Point(342, 100);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlCard.Size = new Size(550, 490);
            pnlCard.TabIndex = 1;
            // 
            // lblPhone
            // 
            lblPhone.BackColor = Color.Transparent;
            lblPhone.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPhone.Location = new Point(93, 235);
            lblPhone.Margin = new Padding(3, 4, 3, 4);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(76, 17);
            lblPhone.TabIndex = 8;
            lblPhone.Text = "Phone number";
            // 
            // txtPhone
            // 
            txtPhone.BorderColor = Color.Black;
            txtPhone.BorderRadius = 5;
            txtPhone.CustomizableEdges = customizableEdges1;
            txtPhone.DefaultText = "";
            txtPhone.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtPhone.ForeColor = Color.Black;
            txtPhone.Location = new Point(93, 261);
            txtPhone.Margin = new Padding(3, 5, 3, 5);
            txtPhone.MaxLength = 11;
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderForeColor = Color.DimGray;
            txtPhone.PlaceholderText = "09XXXXXXXXX";
            txtPhone.SelectedText = "";
            txtPhone.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtPhone.Size = new Size(346, 40);
            txtPhone.TabIndex = 9;
            // 
            // btnVerify
            // 
            btnVerify.BorderRadius = 5;
            btnVerify.CustomizableEdges = customizableEdges3;
            btnVerify.FillColor = Color.FromArgb(18, 52, 86);
            btnVerify.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVerify.ForeColor = Color.White;
            btnVerify.Location = new Point(93, 330);
            btnVerify.Margin = new Padding(3, 4, 3, 4);
            btnVerify.Name = "btnVerify";
            btnVerify.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnVerify.Size = new Size(346, 45);
            btnVerify.TabIndex = 10;
            btnVerify.Text = "Verify";
            btnVerify.Click += btnVerify_Click;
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
            lblTitle.Text = "Forgot Password";
            lblTitle.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(93, 146);
            lblEmail.Margin = new Padding(3, 4, 3, 4);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(40, 17);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BorderColor = Color.Black;
            txtEmail.BorderRadius = 5;
            txtEmail.CustomizableEdges = customizableEdges5;
            txtEmail.DefaultText = "";
            txtEmail.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtEmail.ForeColor = Color.Black;
            txtEmail.Location = new Point(93, 172);
            txtEmail.Margin = new Padding(3, 5, 3, 5);
            txtEmail.MaxLength = 255;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderForeColor = Color.DimGray;
            txtEmail.PlaceholderText = "Enter registered email";
            txtEmail.SelectedText = "";
            txtEmail.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtEmail.Size = new Size(346, 40);
            txtEmail.TabIndex = 3;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.BorderRadius = 5;
            btnBackToLogin.CustomizableEdges = customizableEdges9;
            btnBackToLogin.FillColor = Color.Transparent;
            btnBackToLogin.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToLogin.Location = new Point(162, 397);
            btnBackToLogin.Margin = new Padding(3, 4, 3, 4);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnBackToLogin.Size = new Size(202, 38);
            btnBackToLogin.TabIndex = 11;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseTransparentBackground = true;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // ForgotPasswordControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            Controls.Add(pnlCard);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ForgotPasswordControl";
            Size = new Size(1250, 761);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        private Guna.UI2.WinForms.Guna2HtmlLabel lblPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private Guna.UI2.WinForms.Guna2Button btnVerify;
    }
}
