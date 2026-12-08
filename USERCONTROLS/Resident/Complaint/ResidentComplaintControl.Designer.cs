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
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            pnlContent = new Panel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnSubmitComplaint = new Guna.UI2.WinForms.Guna2Button();
            dtpIncidentDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            lblIncidentDate = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dtpIncidentTime = new DateTimePicker();
            lblIncidentTime = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
            lblDescription = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtIncidentLocation = new Guna.UI2.WinForms.Guna2TextBox();
            lblIncidentLocation = new Guna.UI2.WinForms.Guna2HtmlLabel();
            cmbCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            lblCategory = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlWelcome.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.Dock = DockStyle.Top;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(btnBackToDashboard);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 4, 3, 4);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 107);
            pnlWelcome.TabIndex = 9;
            //
            // btnBackToDashboard
            //
            btnBackToDashboard.AccessibleName = "Back to resident dashboard";
            btnBackToDashboard.BorderRadius = 6;
            btnBackToDashboard.BorderThickness = 0;
            btnBackToDashboard.Cursor = Cursors.Hand;
            btnBackToDashboard.FillColor = Color.FromArgb(234, 245, 245);
            btnBackToDashboard.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnBackToDashboard.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToDashboard.HoverState.FillColor = Color.Gainsboro;
            btnBackToDashboard.Location = new Point(20, 32);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.Size = new Size(42, 42);
            btnBackToDashboard.TabIndex = 1;
            btnBackToDashboard.Text = "<";
            btnBackToDashboard.Click += btnBackToDashboard_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.Black;
            lblWelcome.Location = new Point(72, 36);
            lblWelcome.Margin = new Padding(3, 4, 3, 4);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(266, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Submit a Complaint";
            // 
            // btnSubmitComplaint
            // 
            btnSubmitComplaint.BorderRadius = 5;
            btnSubmitComplaint.CustomizableEdges = customizableEdges1;
            btnSubmitComplaint.DisabledState.BorderColor = Color.DarkGray;
            btnSubmitComplaint.DisabledState.CustomBorderColor = Color.DarkGray;
            btnSubmitComplaint.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnSubmitComplaint.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnSubmitComplaint.FillColor = Color.FromArgb(18, 52, 86);
            btnSubmitComplaint.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnSubmitComplaint.ForeColor = Color.White;
            btnSubmitComplaint.Location = new Point(721, 556);
            btnSubmitComplaint.Margin = new Padding(3, 4, 3, 4);
            btnSubmitComplaint.Name = "btnSubmitComplaint";
            btnSubmitComplaint.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnSubmitComplaint.Size = new Size(257, 42);
            btnSubmitComplaint.TabIndex = 13;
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
            dtpIncidentDate.Font = new Font("Arial Rounded MT Bold", 10F);
            dtpIncidentDate.Format = DateTimePickerFormat.Long;
            dtpIncidentDate.Location = new Point(25, 481);
            dtpIncidentDate.Margin = new Padding(3, 4, 3, 4);
            dtpIncidentDate.MinDate = new DateTime(1753, 1, 1, 0, 0, 0, 0);
            dtpIncidentDate.Name = "dtpIncidentDate";
            dtpIncidentDate.ShadowDecoration.CustomizableEdges = customizableEdges4;
            dtpIncidentDate.Size = new Size(400, 40);
            dtpIncidentDate.TabIndex = 11;
            // 
            // lblIncidentDate
            // 
            lblIncidentDate.BackColor = Color.Transparent;
            lblIncidentDate.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIncidentDate.Location = new Point(22, 451);
            lblIncidentDate.Margin = new Padding(3, 4, 3, 4);
            lblIncidentDate.Name = "lblIncidentDate";
            lblIncidentDate.Size = new Size(103, 18);
            lblIncidentDate.TabIndex = 10;
            lblIncidentDate.Text = "Date of Incident";
            //
            // dtpIncidentTime
            //
            dtpIncidentTime.AccessibleName = "Time of Incident";
            dtpIncidentTime.CalendarForeColor = Color.FromArgb(18, 52, 86);
            dtpIncidentTime.CustomFormat = "hh:mm tt";
            dtpIncidentTime.Font = new Font("Arial Rounded MT Bold", 10F);
            dtpIncidentTime.ForeColor = Color.FromArgb(18, 52, 86);
            dtpIncidentTime.Format = DateTimePickerFormat.Custom;
            dtpIncidentTime.Location = new Point(455, 490);
            dtpIncidentTime.Margin = new Padding(3, 4, 3, 4);
            dtpIncidentTime.Name = "dtpIncidentTime";
            dtpIncidentTime.ShowUpDown = true;
            dtpIncidentTime.Size = new Size(180, 23);
            dtpIncidentTime.TabIndex = 12;
            //
            // lblIncidentTime
            //
            lblIncidentTime.BackColor = Color.Transparent;
            lblIncidentTime.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIncidentTime.ForeColor = Color.FromArgb(18, 52, 86);
            lblIncidentTime.Location = new Point(452, 451);
            lblIncidentTime.Margin = new Padding(3, 4, 3, 4);
            lblIncidentTime.Name = "lblIncidentTime";
            lblIncidentTime.Size = new Size(105, 18);
            lblIncidentTime.TabStop = false;
            lblIncidentTime.Text = "Time of Incident";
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
            txtDescription.Font = new Font("Arial Rounded MT Bold", 10F);
            txtDescription.ForeColor = Color.Black;
            txtDescription.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtDescription.Location = new Point(25, 265);
            txtDescription.Margin = new Padding(3, 5, 3, 5);
            txtDescription.MaxLength = 1000;
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.PlaceholderText = "";
            txtDescription.SelectedText = "";
            txtDescription.ShadowDecoration.CustomizableEdges = customizableEdges6;
            txtDescription.Size = new Size(950, 160);
            txtDescription.TabIndex = 9;
            // 
            // lblDescription
            // 
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.Location = new Point(22, 235);
            lblDescription.Margin = new Padding(3, 4, 3, 4);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(139, 18);
            lblDescription.TabIndex = 8;
            lblDescription.Text = "Complaint Description";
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
            txtIncidentLocation.Font = new Font("Arial Rounded MT Bold", 10F);
            txtIncidentLocation.ForeColor = Color.Black;
            txtIncidentLocation.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtIncidentLocation.Location = new Point(25, 161);
            txtIncidentLocation.Margin = new Padding(3, 5, 3, 5);
            txtIncidentLocation.MaxLength = 200;
            txtIncidentLocation.Name = "txtIncidentLocation";
            txtIncidentLocation.PlaceholderText = "";
            txtIncidentLocation.SelectedText = "";
            txtIncidentLocation.ShadowDecoration.CustomizableEdges = customizableEdges8;
            txtIncidentLocation.Size = new Size(950, 40);
            txtIncidentLocation.TabIndex = 7;
            // 
            // lblIncidentLocation
            // 
            lblIncidentLocation.BackColor = Color.Transparent;
            lblIncidentLocation.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIncidentLocation.Location = new Point(22, 131);
            lblIncidentLocation.Margin = new Padding(3, 4, 3, 4);
            lblIncidentLocation.Name = "lblIncidentLocation";
            lblIncidentLocation.Size = new Size(109, 18);
            lblIncidentLocation.TabIndex = 6;
            lblIncidentLocation.Text = "Incident Location";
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
            cmbCategory.Font = new Font("Arial Rounded MT Bold", 10F);
            cmbCategory.ForeColor = Color.Black;
            cmbCategory.ItemHeight = 30;
            cmbCategory.Items.AddRange(new object[] { "Noise Complaint", "Neighbor Dispute", "Garbage or Sanitation", "Public Disturbance", "Property Damage", "Other" });
            cmbCategory.Location = new Point(25, 59);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.ShadowDecoration.CustomizableEdges = customizableEdges10;
            cmbCategory.Size = new Size(950, 36);
            cmbCategory.TabIndex = 5;
            // 
            // lblCategory
            // 
            lblCategory.BackColor = Color.Transparent;
            lblCategory.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCategory.Location = new Point(22, 30);
            lblCategory.Margin = new Padding(3, 4, 3, 4);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(129, 18);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Complaint Category";
            // 
            // ResidentComplaintControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            pnlContent.AutoScroll = true;
            pnlContent.AutoScrollMargin = new Size(0, 28);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 107);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1000, 654);
            pnlContent.TabIndex = 1;
            pnlContent.Controls.Add(btnSubmitComplaint);
            pnlContent.Controls.Add(dtpIncidentDate);
            pnlContent.Controls.Add(lblIncidentDate);
            pnlContent.Controls.Add(dtpIncidentTime);
            pnlContent.Controls.Add(lblIncidentTime);
            pnlContent.Controls.Add(txtDescription);
            pnlContent.Controls.Add(lblDescription);
            pnlContent.Controls.Add(txtIncidentLocation);
            pnlContent.Controls.Add(lblIncidentLocation);
            pnlContent.Controls.Add(cmbCategory);
            pnlContent.Controls.Add(lblCategory);
            Controls.Add(pnlContent);
            Controls.Add(pnlWelcome);
            Margin = new Padding(3, 4, 3, 4);
            Name = "ResidentComplaintControl";
            Size = new Size(1000, 761);
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(true);
            PerformLayout();
        }

        #endregion
        private Panel pnlWelcome;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private Panel pnlContent;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblWelcome;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCategory;
        private Guna.UI2.WinForms.Guna2TextBox txtDescription;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblDescription;
        private Guna.UI2.WinForms.Guna2TextBox txtIncidentLocation;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblIncidentLocation;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCategory;
        private Guna.UI2.WinForms.Guna2DateTimePicker dtpIncidentDate;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblIncidentDate;
        private DateTimePicker dtpIncidentTime;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblIncidentTime;
        private Guna.UI2.WinForms.Guna2Button btnSubmitComplaint;
    }
}
