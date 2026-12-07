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
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSearchActivities = new Guna.UI2.WinForms.Guna2TextBox();
            chkShowArchived = new CheckBox();
            dgvAllActivities = new Guna.UI2.WinForms.Guna2DataGridView();
            ReferenceID = new DataGridViewTextBoxColumn();
            RequestType = new DataGridViewTextBoxColumn();
            DateSubmitted = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            cmbAction = new DataGridViewComboBoxColumn();
            btnReturn = new DataGridViewButtonColumn();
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
            pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(lblSubtitle);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(875, 107);
            pnlWelcome.TabIndex = 12;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(25, 72);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(371, 18);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and manage all resident requests and submitted activities.";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(23, 27);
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
            txtSearchActivities.Font = new Font("Arial", 10F);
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
            chkShowArchived.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvAllActivities.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvAllActivities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAllActivities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvAllActivities.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvAllActivities.ColumnHeadersHeight = 45;
            dgvAllActivities.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, RequestType, DateSubmitted, Status, btnView, cmbAction, btnReturn, btnArchive });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 10, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.Teal;
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvAllActivities.DefaultCellStyle = dataGridViewCellStyle3;
            dgvAllActivities.GridColor = Color.FromArgb(226, 232, 240);
            dgvAllActivities.Location = new Point(22, 212);
            dgvAllActivities.MultiSelect = false;
            dgvAllActivities.Name = "dgvAllActivities";
            dgvAllActivities.RowHeadersVisible = false;
            dgvAllActivities.RowHeadersWidth = 51;
            dgvAllActivities.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvAllActivities.RowTemplate.Height = 30;
            dgvAllActivities.ScrollBars = ScrollBars.Both;
            dgvAllActivities.Size = new Size(831, 343);
            dgvAllActivities.TabIndex = 20;
            dgvAllActivities.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvAllActivities.ThemeStyle.GridColor = Color.FromArgb(226, 232, 240);
            dgvAllActivities.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvAllActivities.ThemeStyle.HeaderStyle.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvAllActivities.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAllActivities.ThemeStyle.HeaderStyle.Height = 45;
            dgvAllActivities.ThemeStyle.RowsStyle.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvAllActivities.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvAllActivities.ThemeStyle.RowsStyle.Height = 30;
            dgvAllActivities.ThemeStyle.RowsStyle.SelectionBackColor = Color.Teal;
            dgvAllActivities.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            // 
            // ReferenceID
            // 
            ReferenceID.DataPropertyName = "ReferenceID";
            ReferenceID.FillWeight = 67.87527F;
            ReferenceID.HeaderText = "Reference ID";
            ReferenceID.MinimumWidth = 6;
            ReferenceID.Name = "ReferenceID";
            ReferenceID.Width = 115;
            // 
            // RequestType
            // 
            RequestType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            RequestType.DataPropertyName = "RequestType";
            RequestType.FillWeight = 67.87527F;
            RequestType.HeaderText = "Request Type";
            RequestType.MinimumWidth = 165;
            RequestType.Name = "RequestType";
            // 
            // DateSubmitted
            // 
            DateSubmitted.DataPropertyName = "DateSubmitted";
            DateSubmitted.FillWeight = 67.87527F;
            DateSubmitted.HeaderText = "Date Submitted";
            DateSubmitted.MinimumWidth = 6;
            DateSubmitted.Name = "DateSubmitted";
            DateSubmitted.Width = 110;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.FillWeight = 67.87527F;
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 100;
            // 
            // btnView
            // 
            btnView.FillWeight = 67.87527F;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.HeaderText = "View";
            btnView.MinimumWidth = 6;
            btnView.Name = "btnView";
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            btnView.Width = 65;
            // 
            // cmbAction
            // 
            cmbAction.FillWeight = 67.87527F;
            cmbAction.FlatStyle = FlatStyle.Flat;
            cmbAction.HeaderText = "Action";
            cmbAction.Items.AddRange(new object[] { "Approve", "Reject" });
            cmbAction.MinimumWidth = 6;
            cmbAction.Name = "cmbAction";
            cmbAction.Resizable = DataGridViewTriState.True;
            cmbAction.ToolTipText = "Approve / Reject";
            cmbAction.Width = 95;
            // 
            // btnReturn
            // 
            btnReturn.FillWeight = 324.8731F;
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.HeaderText = "Return";
            btnReturn.MinimumWidth = 6;
            btnReturn.Name = "btnReturn";
            btnReturn.Text = "Return";
            btnReturn.UseColumnTextForButtonValue = true;
            btnReturn.Width = 70;
            // 
            // btnArchive
            // 
            btnArchive.FillWeight = 67.87527F;
            btnArchive.FlatStyle = FlatStyle.Flat;
            btnArchive.HeaderText = "Archive";
            btnArchive.MinimumWidth = 6;
            btnArchive.Name = "btnArchive";
            btnArchive.Text = "Archive";
            btnArchive.UseColumnTextForButtonValue = true;
            btnArchive.Width = 80;
            // 
            // lblNoActivitiesFound
            // 
            lblNoActivitiesFound.AutoSize = false;
            lblNoActivitiesFound.BackColor = Color.Transparent;
            lblNoActivitiesFound.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            // AdminAllActivitiesControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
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
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblWelcome;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchActivities;
        private CheckBox chkShowArchived;
        private Guna.UI2.WinForms.Guna2DataGridView dgvAllActivities;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoActivitiesFound;
        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn RequestType;
        private DataGridViewTextBoxColumn DateSubmitted;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewButtonColumn btnView;
        private DataGridViewComboBoxColumn cmbAction;
        private DataGridViewButtonColumn btnReturn;
        private DataGridViewButtonColumn btnArchive;
        private Guna.UI2.WinForms.Guna2Button btnAll;
        private Guna.UI2.WinForms.Guna2Button btnEquipment;
        private Guna.UI2.WinForms.Guna2Button btnCertificate;
        private Guna.UI2.WinForms.Guna2Button btnComplaint;
    }
}
