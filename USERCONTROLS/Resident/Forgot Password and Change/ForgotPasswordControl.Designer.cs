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
        private Guna.UI2.WinForms.Guna2Button btnCode = null!;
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlCard = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2TextBox1 = new Guna.UI2.WinForms.Guna2TextBox();
            guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblEmail = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtEmailOrContactNumber = new Guna.UI2.WinForms.Guna2TextBox();
            btnCode = new Guna.UI2.WinForms.Guna2Button();
            btnBackToLogin = new Guna.UI2.WinForms.Guna2Button();
            pnlCard.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BorderColor = Color.Black;
            pnlCard.BorderRadius = 10;
            pnlCard.BorderThickness = 1;
            pnlCard.Controls.Add(guna2HtmlLabel1);
            pnlCard.Controls.Add(guna2TextBox1);
            pnlCard.Controls.Add(guna2Button1);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblEmail);
            pnlCard.Controls.Add(txtEmailOrContactNumber);
            pnlCard.Controls.Add(btnCode);
            pnlCard.Controls.Add(btnBackToLogin);
            pnlCard.CustomizableEdges = customizableEdges11;
            pnlCard.FillColor2 = SystemColors.ActiveCaption;
            pnlCard.Location = new Point(342, 100);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlCard.Size = new Size(550, 600);
            pnlCard.TabIndex = 1;
            // 
            // guna2HtmlLabel1
            // 
            guna2HtmlLabel1.BackColor = Color.Transparent;
            guna2HtmlLabel1.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel1.Location = new Point(93, 330);
            guna2HtmlLabel1.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            guna2HtmlLabel1.Size = new Size(76, 17);
            guna2HtmlLabel1.TabIndex = 8;
            guna2HtmlLabel1.Text = "Enter Code";
            // 
            // guna2TextBox1
            // 
            guna2TextBox1.BorderColor = Color.Black;
            guna2TextBox1.BorderRadius = 5;
            guna2TextBox1.CustomizableEdges = customizableEdges1;
            guna2TextBox1.DefaultText = "";
            guna2TextBox1.Font = new Font("Arial Rounded MT Bold", 9.75F);
            guna2TextBox1.ForeColor = Color.Black;
            guna2TextBox1.Location = new Point(93, 354);
            guna2TextBox1.Margin = new Padding(3, 5, 3, 5);
            guna2TextBox1.MaxLength = 6;
            guna2TextBox1.Name = "guna2TextBox1";
            guna2TextBox1.PlaceholderForeColor = Color.DimGray;
            guna2TextBox1.PlaceholderText = "Enter 6-digit code";
            guna2TextBox1.SelectedText = "";
            guna2TextBox1.ShadowDecoration.CustomizableEdges = customizableEdges2;
            guna2TextBox1.Size = new Size(346, 40);
            guna2TextBox1.TabIndex = 9;
            // 
            // guna2Button1
            // 
            guna2Button1.BorderRadius = 5;
            guna2Button1.CustomizableEdges = customizableEdges3;
            guna2Button1.FillColor = Color.FromArgb(18, 52, 86);
            guna2Button1.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2Button1.ForeColor = Color.White;
            guna2Button1.Location = new Point(93, 414);
            guna2Button1.Margin = new Padding(3, 4, 3, 4);
            guna2Button1.Name = "guna2Button1";
            guna2Button1.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2Button1.Size = new Size(346, 45);
            guna2Button1.TabIndex = 10;
            guna2Button1.Text = "Verifiy";
            guna2Button1.Click += guna2Button1_Click;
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
            lblTitle.Text = "Send Code via Email";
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
            // txtEmailOrContactNumber
            // 
            txtEmailOrContactNumber.BorderColor = Color.Black;
            txtEmailOrContactNumber.BorderRadius = 5;
            txtEmailOrContactNumber.CustomizableEdges = customizableEdges5;
            txtEmailOrContactNumber.DefaultText = "";
            txtEmailOrContactNumber.Font = new Font("Arial Rounded MT Bold", 9.75F);
            txtEmailOrContactNumber.ForeColor = Color.Black;
            txtEmailOrContactNumber.Location = new Point(93, 172);
            txtEmailOrContactNumber.Margin = new Padding(3, 5, 3, 5);
            txtEmailOrContactNumber.MaxLength = 255;
            txtEmailOrContactNumber.Name = "txtEmailOrContactNumber";
            txtEmailOrContactNumber.PlaceholderForeColor = Color.DimGray;
            txtEmailOrContactNumber.PlaceholderText = "Enter registered email";
            txtEmailOrContactNumber.SelectedText = "";
            txtEmailOrContactNumber.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtEmailOrContactNumber.Size = new Size(346, 40);
            txtEmailOrContactNumber.TabIndex = 3;
            // 
            // btnCode
            // 
            btnCode.BorderRadius = 5;
            btnCode.CustomizableEdges = customizableEdges7;
            btnCode.FillColor = Color.FromArgb(18, 52, 86);
            btnCode.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCode.ForeColor = Color.White;
            btnCode.Location = new Point(93, 234);
            btnCode.Margin = new Padding(3, 4, 3, 4);
            btnCode.Name = "btnCode";
            btnCode.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnCode.Size = new Size(346, 45);
            btnCode.TabIndex = 6;
            btnCode.Text = "Send Code";
            btnCode.Click += btnCode_Click;
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.BorderRadius = 5;
            btnBackToLogin.CustomizableEdges = customizableEdges9;
            btnBackToLogin.FillColor = Color.Transparent;
            btnBackToLogin.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBackToLogin.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToLogin.Location = new Point(162, 510);
            btnBackToLogin.Margin = new Padding(3, 4, 3, 4);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.ShadowDecoration.CustomizableEdges = customizableEdges10;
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

        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
    }
}
