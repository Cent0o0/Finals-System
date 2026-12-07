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
        private Guna.UI2.WinForms.Guna2TextBox txtEmailOrContactNumber = null!;

        // Preserve the textbox reference used by the existing verification handler.
        private Guna.UI2.WinForms.Guna2TextBox txtEmail
        {
            get { return txtEmailOrContactNumber; }
        }
        private Guna.UI2.WinForms.Guna2Button btnContinue = null!;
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblEmail = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtEmailOrContactNumber = new Guna.UI2.WinForms.Guna2TextBox();
            btnContinue = new Guna.UI2.WinForms.Guna2Button();
            btnBackToLogin = new Guna.UI2.WinForms.Guna2Button();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BorderColor = Color.Black;
            pnlCard.BorderRadius = 10;
            pnlCard.BorderThickness = 1;
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(txtEmailOrContactNumber);
            pnlCard.Controls.Add(btnContinue);
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.CustomizableEdges = customizableEdges7;
            pnlCard.FillColor = Color.Gainsboro;
            pnlCard.FillColor2 = Color.Gainsboro;
            pnlCard.FillColor3 = Color.Gainsboro;
            pnlCard.FillColor4 = Color.Gainsboro;
            pnlCard.Location = new Point(342, 100);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlCard.Size = new Size(550, 600);
            pnlCard.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Margin = new Padding(3, 4, 3, 4);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.AutoSize = false;
            lblTitle.TextAlignment = ContentAlignment.MiddleCenter;
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(550, 144);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Forgot Password";
            // 
            // lblEmail
            // 
            lblEmail.BackColor = Color.Transparent;
            lblEmail.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(50, 211);
            lblEmail.Margin = new Padding(3, 4, 3, 4);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(191, 17);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "Email or Contact Number";
            // 
            // txtEmailOrContactNumber
            // 
            txtEmailOrContactNumber.BorderColor = Color.Black;
            txtEmailOrContactNumber.BorderRadius = 5;
            txtEmailOrContactNumber.CustomizableEdges = customizableEdges1;
            txtEmailOrContactNumber.DefaultText = "";
            txtEmailOrContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtEmailOrContactNumber.ForeColor = Color.Black;
            txtEmailOrContactNumber.Location = new Point(50, 235);
            txtEmailOrContactNumber.Margin = new Padding(3, 5, 3, 5);
            txtEmailOrContactNumber.Name = "txtEmailOrContactNumber";
            txtEmailOrContactNumber.PlaceholderText = "Enter email or contact number";
            txtEmailOrContactNumber.SelectedText = "";
            txtEmailOrContactNumber.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtEmailOrContactNumber.Size = new Size(450, 38);
            txtEmailOrContactNumber.TabIndex = 3;
            // 
            // btnContinue
            // 
            btnContinue.BorderRadius = 5;
            btnContinue.CustomizableEdges = customizableEdges3;
            btnContinue.FillColor = Color.FromArgb(18, 52, 86);
            btnContinue.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnContinue.ForeColor = Color.White;
            btnContinue.Location = new Point(50, 340);
            btnContinue.Margin = new Padding(3, 4, 3, 4);
            btnContinue.Name = "btnContinue";
            btnContinue.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnContinue.Size = new Size(450, 45);
            btnContinue.TabIndex = 6;
            btnContinue.Text = "Continue";
            btnContinue.Click += btnContinue_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.BorderRadius = 5;
            btnBackToLogin.CustomizableEdges = customizableEdges5;
            btnBackToLogin.FillColor = Color.Transparent;
            btnBackToLogin.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToLogin.Location = new Point(174, 410);
            btnBackToLogin.Margin = new Padding(3, 4, 3, 4);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnBackToLogin.Size = new Size(202, 38);
            btnBackToLogin.TabIndex = 7;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseTransparentBackground = true;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // ForgotPasswordControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(pnlCard);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ForgotPasswordControl";
            Size = new Size(1250, 761);
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }
    }
}
