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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSearchActivities = new Guna.UI2.WinForms.Guna2TextBox();
            chkShowArchived = new CheckBox();
            dgvAllActivities = new Guna.UI2.WinForms.Guna2DataGridView();
            lblNoActivitiesFound = new Guna.UI2.WinForms.Guna2HtmlLabel();
            btnAll = new Guna.UI2.WinForms.Guna2Button();
            btnEquipment = new Guna.UI2.WinForms.Guna2Button();
            btnCertificate = new Guna.UI2.WinForms.Guna2Button();
            btnComplaint = new Guna.UI2.WinForms.Guna2Button();
            ReferenceID = new DataGridViewTextBoxColumn();
            RequestType = new DataGridViewTextBoxColumn();
            DateSubmitted = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            btnArchive = new DataGridViewButtonColumn();
            pnlWelcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllActivities).BeginInit();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(btnBackToDashboard);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(875, 107);

            btnBackToDashboard.AccessibleName = "Back to admin dashboard";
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
            pnlWelcome.TabIndex = 12;
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(72, 36);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(167, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "All Activities";
            // 
            // txtSearchActivities
            // 
            txtSearchActivities.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchActivities.BorderColor = Color.Black;
            txtSearchActivities.BorderRadius = 5;
            txtSearchActivities.CustomizableEdges = customizableEdges1;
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
            txtSearchActivities.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearchActivities.Size = new Size(833, 30);
            txtSearchActivities.TabIndex = 18;
            // 
            // chkShowArchived
            // 
            chkShowArchived.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkShowArchived.BackColor = Color.Transparent;
            chkShowArchived.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkShowArchived.Location = new Point(740, 170);
            chkShowArchived.Margin = new Padding(3, 2, 3, 2);
            chkShowArchived.Name = "chkShowArchived";
            chkShowArchived.Size = new Size(113, 27);
            chkShowArchived.TabIndex = 19;
            chkShowArchived.Text = "Show archived";
            chkShowArchived.UseVisualStyleBackColor = false;
            chkShowArchived.CheckedChanged += chkShowArchived_CheckedChanged;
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
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 10, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllActivities.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllActivities.GridColor = Color.FromArgb(223, 231, 239);
            dgvAllActivities.Location = new Point(22, 212);
            dgvAllActivities.MultiSelect = false;
            dgvAllActivities.BackgroundColor = Color.Gainsboro;
            dgvAllActivities.AllowUserToOrderColumns = false;
            dgvAllActivities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAllActivities.Name = "dgvAllActivities";
            dgvAllActivities.RowHeadersVisible = false;
            dgvAllActivities.RowHeadersWidth = 51;
            dgvAllActivities.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvAllActivities.RowTemplate.Height = 30;
            dgvAllActivities.Size = new Size(831, 343);
            dgvAllActivities.TabIndex = 20;
            dgvAllActivities.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvAllActivities.ThemeStyle.BackColor = Color.Gainsboro;
            dgvAllActivities.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvAllActivities.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvAllActivities.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAllActivities.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAllActivities.ThemeStyle.HeaderStyle.Height = 45;
            dgvAllActivities.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAllActivities.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvAllActivities.ThemeStyle.RowsStyle.Height = 30;
            dgvAllActivities.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvAllActivities.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            // 
            // lblNoActivitiesFound
            // 
            lblNoActivitiesFound.AutoSize = false;
            lblNoActivitiesFound.BackColor = Color.Transparent;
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
            btnAll.CustomizableEdges = customizableEdges3;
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
            btnAll.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAll.Size = new Size(100, 30);
            btnAll.TabIndex = 22;
            btnAll.Text = "All";
            btnAll.Click += btnAll_Click_1;
            // 
            // btnEquipment
            // 
            btnEquipment.BorderRadius = 5;
            btnEquipment.CustomizableEdges = customizableEdges5;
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
            btnEquipment.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnEquipment.Size = new Size(100, 30);
            btnEquipment.TabIndex = 23;
            btnEquipment.Text = "Equipment";
            btnEquipment.Click += btnEquipment_Click_1;
            // 
            // btnCertificate
            // 
            btnCertificate.BorderRadius = 5;
            btnCertificate.CustomizableEdges = customizableEdges7;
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
            btnCertificate.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnCertificate.Size = new Size(100, 30);
            btnCertificate.TabIndex = 24;
            btnCertificate.Text = "Certificate";
            btnCertificate.Click += btnCertificate_Click_1;
            // 
            // btnComplaint
            // 
            btnComplaint.BorderRadius = 5;
            btnComplaint.CustomizableEdges = customizableEdges9;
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
            btnComplaint.ShadowDecoration.CustomizableEdges = customizableEdges10;
            btnComplaint.Size = new Size(100, 30);
            btnComplaint.TabIndex = 25;
            btnComplaint.Text = "Complaint";
            btnComplaint.Click += btnComplaint_Click_1;
            // 
            // ReferenceID
            // 
            ReferenceID.DataPropertyName = "ReferenceID";
            ReferenceID.Width = 115;
            ReferenceID.HeaderText = "Reference ID";
            ReferenceID.Resizable = DataGridViewTriState.False;
            ReferenceID.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ReferenceID.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ReferenceID.Name = "ReferenceID";
            // 
            // RequestType
            // 
            RequestType.DataPropertyName = "RequestType";
            RequestType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            RequestType.FillWeight = 100F;
            RequestType.MinimumWidth = 180;
            RequestType.HeaderText = "Request Type";
            RequestType.Resizable = DataGridViewTriState.False;
            RequestType.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            RequestType.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            RequestType.Name = "RequestType";
            // 
            // DateSubmitted
            // 
            DateSubmitted.DataPropertyName = "DateSubmitted";
            DateSubmitted.Width = 156;
            DateSubmitted.HeaderText = "Date Submitted";
            DateSubmitted.Resizable = DataGridViewTriState.False;
            DateSubmitted.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DateSubmitted.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DateSubmitted.Name = "DateSubmitted";
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.Width = 118;
            Status.HeaderText = "Status";
            Status.Resizable = DataGridViewTriState.False;
            Status.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Status.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Status.Name = "Status";
            // 
            // btnView
            // 
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Width = 65;
            btnView.HeaderText = "View";
            btnView.Resizable = DataGridViewTriState.False;
            btnView.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.Name = "btnView";
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // btnArchive
            // 
            btnArchive.FlatStyle = FlatStyle.Flat;
            btnArchive.Width = 84;
            btnArchive.HeaderText = "Archive";
            btnArchive.Resizable = DataGridViewTriState.False;
            btnArchive.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnArchive.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnArchive.Name = "btnArchive";
            btnArchive.Text = "Archive";
            btnArchive.UseColumnTextForButtonValue = true;
            // 
            // AdminAllActivitiesControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnComplaint);
            Controls.Add(btnCertificate);
            Controls.Add(btnEquipment);
            Controls.Add(btnAll);
            Controls.Add(lblNoActivitiesFound);
            Controls.Add(dgvAllActivities);
            Controls.Add(chkShowArchived);
            Controls.Add(txtSearchActivities);
            Controls.Add(pnlWelcome);
            Name = "AdminAllActivitiesControl";
            Size = new Size(875, 571);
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
        private CheckBox chkShowArchived;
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
