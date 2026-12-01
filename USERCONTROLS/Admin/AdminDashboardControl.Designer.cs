namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    partial class AdminDashboardControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlSidebar = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            btnResident = new Guna.UI2.WinForms.Guna2Button();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnLogout = new Guna.UI2.WinForms.Guna2Button();
            btnReservation = new Guna.UI2.WinForms.Guna2Button();
            btnActivities = new Guna.UI2.WinForms.Guna2Button();
            btnDashboard = new Guna.UI2.WinForms.Guna2Button();
            pnlDashboardContent = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            pictureBox1 = new PictureBox();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(pictureBox1);
            pnlSidebar.Controls.Add(btnResident);
            pnlSidebar.Controls.Add(guna2HtmlLabel2);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnReservation);
            pnlSidebar.Controls.Add(btnActivities);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.CustomizableEdges = customizableEdges11;
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.FillColor = Color.FromArgb(18, 52, 86);
            pnlSidebar.FillColor2 = Color.FromArgb(18, 52, 86);
            pnlSidebar.FillColor3 = Color.FromArgb(18, 52, 86);
            pnlSidebar.FillColor4 = Color.FromArgb(18, 52, 86);
            pnlSidebar.ForeColor = SystemColors.ControlLight;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlSidebar.Size = new Size(262, 867);
            pnlSidebar.TabIndex = 1;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // btnResident
            // 
            btnResident.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnResident.CustomizableEdges = customizableEdges1;
            btnResident.DisabledState.BorderColor = Color.DarkGray;
            btnResident.DisabledState.CustomBorderColor = Color.DarkGray;
            btnResident.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnResident.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnResident.FillColor = Color.FromArgb(18, 52, 86);
            btnResident.Font = new Font("Arial Black", 9.75F, FontStyle.Bold);
            btnResident.ForeColor = Color.White;
            btnResident.Location = new Point(0, 220);
            btnResident.Margin = new Padding(3, 4, 3, 4);
            btnResident.Name = "btnResident";
            btnResident.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnResident.Size = new Size(259, 80);
            btnResident.TabIndex = 9;
            btnResident.Text = "RESIDENT ACCOUNTS";
            btnResident.TextAlign = HorizontalAlignment.Left;
            btnResident.Click += btnResident_Click;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guna2HtmlLabel2.AutoSize = false;
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.ForeColor = Color.White;
            guna2HtmlLabel2.Location = new Point(126, 18);
            guna2HtmlLabel2.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(130, 119);
            guna2HtmlLabel2.TabIndex = 1;
            guna2HtmlLabel2.Text = "Barangay E-Service System";
            guna2HtmlLabel2.TextAlignment = ContentAlignment.MiddleCenter;
            guna2HtmlLabel2.Click += guna2HtmlLabel2_Click;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.CustomizableEdges = customizableEdges3;
            btnLogout.DisabledState.BorderColor = Color.DarkGray;
            btnLogout.DisabledState.CustomBorderColor = Color.DarkGray;
            btnLogout.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnLogout.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnLogout.FillColor = Color.FromArgb(18, 52, 86);
            btnLogout.Font = new Font("Arial Black", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 472);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnLogout.Size = new Size(259, 80);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "LOGOUT";
            btnLogout.TextAlign = HorizontalAlignment.Left;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnReservation
            // 
            btnReservation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnReservation.CustomizableEdges = customizableEdges5;
            btnReservation.DisabledState.BorderColor = Color.DarkGray;
            btnReservation.DisabledState.CustomBorderColor = Color.DarkGray;
            btnReservation.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnReservation.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnReservation.FillColor = Color.FromArgb(18, 52, 86);
            btnReservation.Font = new Font("Arial Black", 9.75F, FontStyle.Bold);
            btnReservation.ForeColor = Color.White;
            btnReservation.Location = new Point(0, 384);
            btnReservation.Margin = new Padding(3, 4, 3, 4);
            btnReservation.Name = "btnReservation";
            btnReservation.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnReservation.Size = new Size(259, 80);
            btnReservation.TabIndex = 5;
            btnReservation.Text = "EQUIPMENT RESERVE";
            btnReservation.TextAlign = HorizontalAlignment.Left;
            btnReservation.Click += btnReservation_Click;
            // 
            // btnActivities
            // 
            btnActivities.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnActivities.CustomizableEdges = customizableEdges7;
            btnActivities.DisabledState.BorderColor = Color.DarkGray;
            btnActivities.DisabledState.CustomBorderColor = Color.DarkGray;
            btnActivities.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnActivities.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnActivities.FillColor = Color.FromArgb(18, 52, 86);
            btnActivities.Font = new Font("Arial Black", 9.75F, FontStyle.Bold);
            btnActivities.ForeColor = Color.White;
            btnActivities.Location = new Point(0, 304);
            btnActivities.Margin = new Padding(3, 4, 3, 4);
            btnActivities.Name = "btnActivities";
            btnActivities.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnActivities.Size = new Size(259, 80);
            btnActivities.TabIndex = 4;
            btnActivities.Text = "ALL ACTIVITIES";
            btnActivities.TextAlign = HorizontalAlignment.Left;
            btnActivities.Click += btnCertificate_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnDashboard.CustomizableEdges = customizableEdges9;
            btnDashboard.DisabledState.BorderColor = Color.DarkGray;
            btnDashboard.DisabledState.CustomBorderColor = Color.DarkGray;
            btnDashboard.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnDashboard.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnDashboard.FillColor = Color.FromArgb(18, 52, 86);
            btnDashboard.Font = new Font("Arial Black", 9.75F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(1, 132);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnDashboard.Size = new Size(259, 80);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "DASHBOARD";
            btnDashboard.TextAlign = HorizontalAlignment.Left;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlDashboardContent
            // 
            pnlDashboardContent.CustomizableEdges = customizableEdges13;
            pnlDashboardContent.Dock = DockStyle.Fill;
            pnlDashboardContent.Location = new Point(262, 0);
            pnlDashboardContent.Margin = new Padding(3, 4, 3, 4);
            pnlDashboardContent.Name = "pnlDashboardContent";
            pnlDashboardContent.ShadowDecoration.CustomizableEdges = customizableEdges14;
            pnlDashboardContent.Size = new Size(995, 867);
            pnlDashboardContent.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(18, 52, 86);
            pictureBox1.BackgroundImageLayout = ImageLayout.Center;
            pictureBox1.Image = Properties.Resources.download__5_;
            pictureBox1.Location = new Point(13, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(113, 95);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // AdminDashboardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlDashboardContent);
            Controls.Add(pnlSidebar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminDashboardControl";
            Size = new Size(1257, 867);
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlSidebar;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Button btnLogout;
        private Guna.UI2.WinForms.Guna2Button btnReservation;
        private Guna.UI2.WinForms.Guna2Button btnActivities;
        private Guna.UI2.WinForms.Guna2Button btnDashboard;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlDashboardContent;
        private Guna.UI2.WinForms.Guna2Button btnResident;
        private PictureBox pictureBox1;
    }
}
