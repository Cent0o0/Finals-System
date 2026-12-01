namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentComplaintControl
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
            pnlWelcome = new Panel();
            lblComplaintSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnSubmitComplaint = new Guna.UI2.WinForms.Guna2Button();
            dtpIncidentDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblIncidentDate = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
            lblDescription = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtIncidentLocation = new Guna.UI2.WinForms.Guna2TextBox();
            lblIncidentLocation = new Guna.UI2.WinForms.Guna2HtmlLabel();
            cmbCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            lblCategory = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlWelcome.SuspendLayout();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(lblComplaintSubtitle);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 4, 3, 4);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(995, 107);
            pnlWelcome.TabIndex = 9;
            // 
            // lblComplaintSubtitle
            // 
            lblComplaintSubtitle.BackColor = Color.Transparent;
            lblComplaintSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblComplaintSubtitle.Location = new Point(25, 72);
            lblComplaintSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblComplaintSubtitle.Name = "lblComplaintSubtitle";
            lblComplaintSubtitle.Size = new Size(376, 20);
            lblComplaintSubtitle.TabIndex = 3;
            lblComplaintSubtitle.Text = "Report a community concern to your barangay officials";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.Black;
            lblWelcome.Location = new Point(23, 27);
            lblWelcome.Margin = new Padding(3, 4, 3, 4);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(321, 42);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Submit a Complaint";
            // 
            // btnSubmitComplaint
            // 
            btnSubmitComplaint.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSubmitComplaint.BorderRadius = 5;
            btnSubmitComplaint.CustomizableEdges = customizableEdges1;
            btnSubmitComplaint.DisabledState.BorderColor = Color.DarkGray;
            btnSubmitComplaint.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSubmitComplaint.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSubmitComplaint.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSubmitComplaint.FillColor = Color.FromArgb(18, 52, 86);
            btnSubmitComplaint.Font = new Font("Arial", 9.75F, FontStyle.Bold);
            btnSubmitComplaint.ForeColor = Color.White;
            btnSubmitComplaint.Location = new Point(677, 707);
            btnSubmitComplaint.Margin = new Padding(3, 4, 3, 4);
            btnSubmitComplaint.Name = "btnSubmitComplaint";
            btnSubmitComplaint.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSubmitComplaint.Size = new Size(257, 56);
            btnSubmitComplaint.TabIndex = 12;
            btnSubmitComplaint.Text = "Submit Complaint";
            btnSubmitComplaint.Click += btnSubmitComplaint_Click;
            // 
            // dtpIncidentDate
            // 
            dtpIncidentDate.BorderRadius = 5;
            dtpIncidentDate.BorderThickness = 1;
            dtpIncidentDate.Checked = true;
            dtpIncidentDate.CustomizableEdges = customizableEdges3;
            dtpIncidentDate.FillColor = Color.White;
            dtpIncidentDate.Font = new Font("Arial", 10F);
            dtpIncidentDate.Format = DateTimePickerFormat.Long;
            dtpIncidentDate.Location = new Point(65, 595);
            dtpIncidentDate.Margin = new Padding(3, 4, 3, 4);
            dtpIncidentDate.MaxDate = new DateTime(2026, 12, 1, 0, 0, 0, 0);
            dtpIncidentDate.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpIncidentDate.Name = "dtpIncidentDate";
            dtpIncidentDate.ShadowDecoration.CustomizableEdges = customizableEdges4;
            dtpIncidentDate.Size = new Size(400, 48);
            dtpIncidentDate.TabIndex = 11;
            dtpIncidentDate.Value = new DateTime(2026, 12, 1, 0, 0, 0, 0);
            // 
            // lblIncidentDate
            // 
            lblIncidentDate.BackColor = Color.Transparent;
            lblIncidentDate.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncidentDate.Location = new Point(62, 565);
            lblIncidentDate.Margin = new Padding(3, 4, 3, 4);
            lblIncidentDate.Name = "lblIncidentDate";
            lblIncidentDate.Size = new Size(122, 21);
            lblIncidentDate.TabIndex = 10;
            lblIncidentDate.Text = "Date of Incident";
            // 
            // txtDescription
            // 
            txtDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDescription.BorderColor = Color.Black;
            txtDescription.BorderRadius = 5;
            txtDescription.CustomizableEdges = customizableEdges5;
            txtDescription.DefaultText = "";
            txtDescription.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtDescription.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtDescription.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtDescription.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtDescription.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtDescription.Font = new Font("Arial", 10F);
            txtDescription.ForeColor = Color.Black;
            txtDescription.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtDescription.Location = new Point(65, 379);
            txtDescription.Margin = new Padding(3, 5, 3, 5);
            txtDescription.MaxLength = 1000;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "";
            txtDescription.SelectedText = "";
            txtDescription.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtDescription.Size = new Size(864, 160);
            txtDescription.TabIndex = 9;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(62, 349);
            lblDescription.Margin = new Padding(3, 4, 3, 4);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(168, 21);
            lblDescription.TabIndex = 8;
            lblDescription.Text = "Complain Description";
            // 
            // txtIncidentLocation
            // 
            txtIncidentLocation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtIncidentLocation.BorderColor = Color.Black;
            txtIncidentLocation.BorderRadius = 5;
            txtIncidentLocation.CustomizableEdges = customizableEdges7;
            txtIncidentLocation.DefaultText = "";
            txtIncidentLocation.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtIncidentLocation.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtIncidentLocation.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtIncidentLocation.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtIncidentLocation.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtIncidentLocation.Font = new Font("Arial", 10F);
            txtIncidentLocation.ForeColor = Color.Black;
            txtIncidentLocation.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtIncidentLocation.Location = new Point(65, 275);
            txtIncidentLocation.Margin = new Padding(3, 5, 3, 5);
            txtIncidentLocation.MaxLength = 200;
            txtIncidentLocation.Name = "txtIncidentLocation";
            txtIncidentLocation.PlaceholderText = "";
            txtIncidentLocation.SelectedText = "";
            txtIncidentLocation.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtIncidentLocation.Size = new Size(864, 48);
            txtIncidentLocation.TabIndex = 7;
            // 
            // lblIncidentLocation
            // 
            lblIncidentLocation.BackColor = Color.Transparent;
            lblIncidentLocation.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncidentLocation.Location = new Point(62, 245);
            lblIncidentLocation.Margin = new Padding(3, 4, 3, 4);
            lblIncidentLocation.Name = "lblIncidentLocation";
            lblIncidentLocation.Size = new Size(129, 21);
            lblIncidentLocation.TabIndex = 6;
            lblIncidentLocation.Text = "Incident location";
            // 
            // cmbCategory
            // 
            cmbCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCategory.BackColor = Color.Transparent;
            cmbCategory.BorderColor = Color.Black;
            cmbCategory.BorderRadius = 5;
            cmbCategory.CustomizableEdges = customizableEdges9;
            cmbCategory.DrawMode = DrawMode.OwnerDrawFixed;
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbCategory.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbCategory.Font = new Font("Arial", 10F);
            cmbCategory.ForeColor = Color.Black;
            cmbCategory.ItemHeight = 30;
            cmbCategory.Items.AddRange(new object[] { "Noise Complaint", "Neighbor Dispute", "Garbage or Sanitation", "Public Disturbance", "Property Damage", "Other" });
            cmbCategory.Location = new Point(65, 173);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.ShadowDecoration.CustomizableEdges = customizableEdges10;
            cmbCategory.Size = new Size(863, 36);
            cmbCategory.TabIndex = 5;
            // 
            // lblCategory
            // 
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(62, 144);
            lblCategory.Margin = new Padding(3, 4, 3, 4);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(155, 21);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Complaint Category";
            // 
            // ResidentComplaintControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(871, 650);
            BackgroundImage = Properties.Resources._new;
            Controls.Add(btnSubmitComplaint);
            Controls.Add(dtpIncidentDate);
            Controls.Add(lblIncidentDate);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtIncidentLocation);
            Controls.Add(lblIncidentLocation);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(pnlWelcome);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ResidentComplaintControl";
            Size = new Size(995, 867);
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnlWelcome;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblWelcome;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblComplaintSubtitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCategory;
        private Guna.UI2.WinForms.Guna2TextBox txtDescription;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDescription;
        private Guna.UI2.WinForms.Guna2TextBox txtIncidentLocation;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblIncidentLocation;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCategory;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpIncidentDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblIncidentDate;
        private Guna.UI2.WinForms.Guna2Button btnSubmitComplaint;
    }
}
