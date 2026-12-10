namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    partial class AdminAllActivitiesControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlWelcome = new Panel();
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSearchActivities = new Guna.UI2.WinForms.Guna2TextBox();
            btnShowArchived = new Guna.UI2.WinForms.Guna2Button();
            dgvAllActivities = new Guna.UI2.WinForms.Guna2DataGridView();
            ReferenceID = new DataGridViewTextBoxColumn();
            RequestType = new DataGridViewTextBoxColumn();
            DateSubmitted = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            btnArchive = new DataGridViewButtonColumn();
            lblNoActivitiesFound = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnAll = new Guna.UI2.WinForms.Guna2Button();
            btnEquipment = new Guna.UI2.WinForms.Guna2Button();
            btnCertificate = new Guna.UI2.WinForms.Guna2Button();
            btnComplaint = new Guna.UI2.WinForms.Guna2Button();
            pnlWelcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllActivities).BeginInit();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.Dock = DockStyle.Top;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(btnBackToDashboard);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 107);
            pnlWelcome.TabIndex = 12;
            // 
            // btnBackToDashboard
            // 
            btnBackToDashboard.AccessibleName = "Back to admin dashboard";
            btnBackToDashboard.BorderRadius = 6;
            btnBackToDashboard.Cursor = Cursors.Hand;
            btnBackToDashboard.CustomizableEdges = customizableEdges1;
            btnBackToDashboard.FillColor = Color.FromArgb(234, 245, 245);
            btnBackToDashboard.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            btnBackToDashboard.ForeColor = Color.FromArgb(18, 52, 86);
            btnBackToDashboard.HoverState.FillColor = Color.Gainsboro;
            btnBackToDashboard.Location = new Point(20, 32);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.ShadowDecoration.CustomizableEdges = customizableEdges2;
            btnBackToDashboard.Size = new Size(42, 42);
            btnBackToDashboard.TabIndex = 1;
            btnBackToDashboard.Text = "<";
            btnBackToDashboard.Click += btnBackToDashboard_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(72, 36);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(165, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "All Activities";
            // 
            // txtSearchActivities
            // 
            txtSearchActivities.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchActivities.BorderColor = Color.Black;
            txtSearchActivities.BorderRadius = 5;
            txtSearchActivities.CustomizableEdges = customizableEdges3;
            txtSearchActivities.DefaultText = "";
            txtSearchActivities.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearchActivities.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearchActivities.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearchActivities.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearchActivities.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchActivities.Font = new Font("Arial Rounded MT Bold", 10F);
            txtSearchActivities.ForeColor = Color.Black;
            txtSearchActivities.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchActivities.Location = new Point(20, 121);
            txtSearchActivities.Margin = new Padding(3, 4, 3, 4);
            txtSearchActivities.MaxLength = 200;
            txtSearchActivities.Name = "txtSearchActivities";
            txtSearchActivities.PlaceholderForeColor = SystemColors.ActiveBorder;
            txtSearchActivities.PlaceholderText = "Search by Reference ID, Request Type, etc.....";
            txtSearchActivities.SelectedText = "";
            txtSearchActivities.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtSearchActivities.Size = new Size(958, 30);
            txtSearchActivities.TabIndex = 18;
            // 
            // btnShowArchived
            //
            btnShowArchived.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnShowArchived.BorderRadius = 5;
            btnShowArchived.FillColor = Color.FromArgb(18, 52, 86);
            btnShowArchived.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnShowArchived.ForeColor = Color.White;
            btnShowArchived.Location = new Point(822, 167);
            btnShowArchived.Name = "btnShowArchived";
            btnShowArchived.Size = new Size(156, 30);
            btnShowArchived.TabIndex = 19;
            btnShowArchived.Text = "Show Archived";
            btnShowArchived.Click += btnShowArchived_Click;
            //
            // dgvAllActivities
            // 
            dgvAllActivities.AllowUserToAddRows = false;
            dgvAllActivities.AllowUserToDeleteRows = false;
            dgvAllActivities.AllowUserToResizeColumns = false;
            dgvAllActivities.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvAllActivities.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllActivities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAllActivities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvAllActivities.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllActivities.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllActivities.ColumnHeadersHeight = 45;
            dgvAllActivities.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, RequestType, DateSubmitted, Status, btnView, btnArchive });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle7.Padding = new Padding(6, 0, 10, 0);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvAllActivities.DefaultCellStyle = dataGridViewCellStyle7;
            dgvAllActivities.GridColor = Color.FromArgb(223, 231, 239);
            dgvAllActivities.Location = new Point(22, 212);
            dgvAllActivities.MultiSelect = false;
            dgvAllActivities.Name = "dgvAllActivities";
            dgvAllActivities.RowHeadersVisible = false;
            dgvAllActivities.RowHeadersWidth = 51;
            dgvAllActivities.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvAllActivities.RowTemplate.Height = 30;
            dgvAllActivities.Size = new Size(956, 533);
            dgvAllActivities.TabIndex = 20;
            dgvAllActivities.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvAllActivities.ThemeStyle.BackColor = Color.Gainsboro;
            dgvAllActivities.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvAllActivities.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvAllActivities.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAllActivities.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAllActivities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAllActivities.ThemeStyle.HeaderStyle.Height = 45;
            dgvAllActivities.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAllActivities.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvAllActivities.ThemeStyle.RowsStyle.Height = 30;
            dgvAllActivities.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvAllActivities.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            // 
            // ReferenceID
            // 
            ReferenceID.DataPropertyName = "ReferenceID";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ReferenceID.DefaultCellStyle = dataGridViewCellStyle3;
            ReferenceID.HeaderText = "Reference ID";
            ReferenceID.Name = "ReferenceID";
            ReferenceID.Resizable = DataGridViewTriState.False;
            ReferenceID.Width = 115;
            // 
            // RequestType
            // 
            RequestType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            RequestType.DataPropertyName = "RequestType";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            RequestType.DefaultCellStyle = dataGridViewCellStyle4;
            RequestType.HeaderText = "Request Type";
            RequestType.MinimumWidth = 180;
            RequestType.Name = "RequestType";
            RequestType.Resizable = DataGridViewTriState.False;
            // 
            // DateSubmitted
            // 
            DateSubmitted.DataPropertyName = "DateSubmitted";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DateSubmitted.DefaultCellStyle = dataGridViewCellStyle5;
            DateSubmitted.HeaderText = "Date Submitted";
            DateSubmitted.Name = "DateSubmitted";
            DateSubmitted.Resizable = DataGridViewTriState.False;
            DateSubmitted.Width = 156;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Status.DefaultCellStyle = dataGridViewCellStyle6;
            Status.HeaderText = "Status";
            Status.Name = "Status";
            Status.Resizable = DataGridViewTriState.False;
            Status.Width = 118;
            // 
            // btnView
            // 
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.HeaderText = "View";
            btnView.Name = "btnView";
            btnView.Resizable = DataGridViewTriState.False;
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            btnView.Width = 65;
            // 
            // btnArchive
            // 
            btnArchive.FlatStyle = FlatStyle.Flat;
            btnArchive.HeaderText = "Archive";
            btnArchive.Name = "btnArchive";
            btnArchive.Resizable = DataGridViewTriState.False;
            btnArchive.Text = "Archive";
            btnArchive.UseColumnTextForButtonValue = true;
            btnArchive.Width = 84;
            // 
            // lblNoActivitiesFound
            // 
            lblNoActivitiesFound.AutoSize = false;
            lblNoActivitiesFound.BackColor = Color.Gainsboro;
            lblNoActivitiesFound.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoActivitiesFound.Location = new Point(366, 368);
            lblNoActivitiesFound.Name = "lblNoActivitiesFound";
            lblNoActivitiesFound.Size = new Size(124, 30);
            lblNoActivitiesFound.TabIndex = 21;
            lblNoActivitiesFound.Text = "No activities found.";
            lblNoActivitiesFound.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // btnAll
            // 
            btnAll.BorderRadius = 5;
            btnAll.CustomizableEdges = customizableEdges5;
            btnAll.DisabledState.BorderColor = Color.DarkGray;
            btnAll.DisabledState.CustomBorderColor = Color.DarkGray;
            btnAll.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnAll.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnAll.FillColor = Color.FromArgb(18, 52, 86);
            btnAll.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAll.ForeColor = Color.White;
            btnAll.Location = new Point(22, 167);
            btnAll.Margin = new Padding(3, 4, 3, 4);
            btnAll.Name = "btnAll";
            btnAll.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnAll.Size = new Size(100, 30);
            btnAll.TabIndex = 22;
            btnAll.Text = "All";
            btnAll.Click += btnAll_Click_1;
            // 
            // btnEquipment
            // 
            btnEquipment.BorderRadius = 5;
            btnEquipment.CustomizableEdges = customizableEdges7;
            btnEquipment.DisabledState.BorderColor = Color.DarkGray;
            btnEquipment.DisabledState.CustomBorderColor = Color.DarkGray;
            btnEquipment.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnEquipment.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnEquipment.FillColor = Color.FromArgb(18, 52, 86);
            btnEquipment.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEquipment.ForeColor = Color.White;
            btnEquipment.Location = new Point(390, 167);
            btnEquipment.Margin = new Padding(3, 4, 3, 4);
            btnEquipment.Name = "btnEquipment";
            btnEquipment.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnEquipment.Size = new Size(100, 30);
            btnEquipment.TabIndex = 23;
            btnEquipment.Text = "Equipment";
            btnEquipment.Click += btnEquipment_Click_1;
            // 
            // btnCertificate
            // 
            btnCertificate.BorderRadius = 5;
            btnCertificate.CustomizableEdges = customizableEdges9;
            btnCertificate.DisabledState.BorderColor = Color.DarkGray;
            btnCertificate.DisabledState.CustomBorderColor = Color.DarkGray;
            btnCertificate.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnCertificate.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnCertificate.FillColor = Color.FromArgb(18, 52, 86);
            btnCertificate.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCertificate.ForeColor = Color.White;
            btnCertificate.Location = new Point(197, 167);
            btnCertificate.Margin = new Padding(3, 4, 3, 4);
            btnCertificate.Name = "btnCertificate";
            btnCertificate.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnCertificate.Size = new Size(100, 30);
            btnCertificate.TabIndex = 24;
            btnCertificate.Text = "Certificate";
            btnCertificate.Click += btnCertificate_Click_1;
            // 
            // btnComplaint
            // 
            btnComplaint.BorderRadius = 5;
            btnComplaint.CustomizableEdges = customizableEdges11;
            btnComplaint.DisabledState.BorderColor = Color.DarkGray;
            btnComplaint.DisabledState.CustomBorderColor = Color.DarkGray;
            btnComplaint.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnComplaint.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnComplaint.FillColor = Color.FromArgb(18, 52, 86);
            btnComplaint.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnComplaint.ForeColor = Color.White;
            btnComplaint.Location = new Point(596, 167);
            btnComplaint.Margin = new Padding(3, 4, 3, 4);
            btnComplaint.Name = "btnComplaint";
            btnComplaint.ShadowDecoration.CustomizableEdges = customizableEdges12;
            btnComplaint.Size = new Size(100, 30);
            btnComplaint.TabIndex = 25;
            btnComplaint.Text = "Complaint";
            btnComplaint.Click += btnComplaint_Click_1;
            // 
            // AdminAllActivitiesControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(btnComplaint);
            Controls.Add(btnCertificate);
            Controls.Add(btnEquipment);
            Controls.Add(btnAll);
            Controls.Add(lblNoActivitiesFound);
            Controls.Add(dgvAllActivities);
            Controls.Add(btnShowArchived);
            Controls.Add(txtSearchActivities);
            Controls.Add(pnlWelcome);
            Name = "AdminAllActivitiesControl";
            Size = new Size(1000, 761);
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllActivities).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlWelcome;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblWelcome;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchActivities;
        private Guna.UI2.WinForms.Guna2Button btnShowArchived;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAllActivities;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoActivitiesFound;
        private Guna.UI2.WinForms.Guna2Button btnAll;
        private Guna.UI2.WinForms.Guna2Button btnEquipment;
        private Guna.UI2.WinForms.Guna2Button btnCertificate;
        private Guna.UI2.WinForms.Guna2Button btnComplaint;
        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn RequestType;
        private DataGridViewTextBoxColumn DateSubmitted;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewButtonColumn btnView;
        private DataGridViewButtonColumn btnArchive;
    }
}
