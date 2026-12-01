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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            pnlWelcome = new Panel();
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSearchActivities = new Guna.UI2.WinForms.Guna2TextBox();
            dgvAllActivities = new Guna.UI2.WinForms.Guna2DataGridView();
            ReferenceID = new DataGridViewTextBoxColumn();
            RequestType = new DataGridViewTextBoxColumn();
            DateSubmitted = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            cmbAction = new DataGridViewComboBoxColumn();
            btnReturn = new DataGridViewButtonColumn();
            btnDelete = new DataGridViewButtonColumn();
            lblNoActivitiesFound = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlWelcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAllActivities).BeginInit();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(lblSubtitle);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 4, 3, 4);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(995, 107);
            pnlWelcome.TabIndex = 12;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(25, 72);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(443, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and manage all resident requests and submitted activities.";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(23, 27);
            lblWelcome.Margin = new Padding(3, 4, 3, 4);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(201, 42);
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
            txtSearchActivities.Font = new Font("Arial", 10F);
            txtSearchActivities.ForeColor = Color.Black;
            txtSearchActivities.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchActivities.Location = new Point(25, 141);
            txtSearchActivities.Margin = new Padding(3, 5, 3, 5);
            txtSearchActivities.MaxLength = 200;
            txtSearchActivities.Name = "txtSearchActivities";
            txtSearchActivities.PlaceholderForeColor = SystemColors.ActiveBorder;
            txtSearchActivities.PlaceholderText = "Search by Reference ID, Request Type, etc.....";
            txtSearchActivities.SelectedText = "";
            txtSearchActivities.ShadowDecoration.CustomizableEdges = customizableEdges4;
            txtSearchActivities.Size = new Size(945, 48);
            txtSearchActivities.TabIndex = 18;
            // 
            // dgvAllActivities
            // 
            dgvAllActivities.AllowUserToAddRows = false;
            dgvAllActivities.AllowUserToDeleteRows = false;
            dgvAllActivities.AllowUserToResizeColumns = false;
            dgvAllActivities.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.White;
            dgvAllActivities.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvAllActivities.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAllActivities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle5.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvAllActivities.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvAllActivities.ColumnHeadersHeight = 45;
            dgvAllActivities.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, RequestType, DateSubmitted, Status, btnView, cmbAction, btnReturn, btnDelete });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle6.Padding = new Padding(6, 0, 10, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.Teal;
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvAllActivities.DefaultCellStyle = dataGridViewCellStyle6;
            dgvAllActivities.GridColor = Color.FromArgb(226, 232, 240);
            dgvAllActivities.Location = new Point(26, 219);
            dgvAllActivities.Margin = new Padding(3, 4, 3, 4);
            dgvAllActivities.MultiSelect = false;
            dgvAllActivities.Name = "dgvAllActivities";
            dgvAllActivities.RowHeadersVisible = false;
            dgvAllActivities.RowHeadersWidth = 51;
            dgvAllActivities.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvAllActivities.RowTemplate.Height = 30;
            dgvAllActivities.Size = new Size(944, 628);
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
            RequestType.DataPropertyName = "RequestType";
            RequestType.FillWeight = 67.87527F;
            RequestType.HeaderText = "Request Type";
            RequestType.MinimumWidth = 6;
            RequestType.Name = "RequestType";
            RequestType.Width = 140;
            // 
            // DateSubmitted
            // 
            DateSubmitted.DataPropertyName = "DateSubmitted";
            DateSubmitted.FillWeight = 67.87527F;
            DateSubmitted.HeaderText = "Date Submitted";
            DateSubmitted.MinimumWidth = 6;
            DateSubmitted.Name = "DateSubmitted";
            DateSubmitted.Width = 135;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.FillWeight = 67.87527F;
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 95;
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
            btnView.Width = 75;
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
            cmbAction.Width = 110;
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
            btnReturn.Width = 85;
            // 
            // btnDelete
            // 
            btnDelete.FillWeight = 67.87527F;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.HeaderText = "Delete";
            btnDelete.MinimumWidth = 6;
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Delete";
            btnDelete.UseColumnTextForButtonValue = true;
            btnDelete.Width = 85;
            // 
            // lblNoActivitiesFound
            // 
            lblNoActivitiesFound.AutoSize = false;
            lblNoActivitiesFound.BackColor = Color.White;
            lblNoActivitiesFound.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoActivitiesFound.Location = new Point(388, 532);
            lblNoActivitiesFound.Margin = new Padding(3, 4, 3, 4);
            lblNoActivitiesFound.Name = "lblNoActivitiesFound";
            lblNoActivitiesFound.Size = new Size(162, 47);
            lblNoActivitiesFound.TabIndex = 21;
            lblNoActivitiesFound.Text = "No activities found.";
            lblNoActivitiesFound.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // AdminAllActivitiesControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.BG;
            Controls.Add(lblNoActivitiesFound);
            Controls.Add(dgvAllActivities);
            Controls.Add(txtSearchActivities);
            Controls.Add(pnlWelcome);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminAllActivitiesControl";
            Size = new Size(995, 867);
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
        private Guna.UI2.WinForms.Guna2DataGridView dgvAllActivities;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoActivitiesFound;
        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn RequestType;
        private DataGridViewTextBoxColumn DateSubmitted;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewButtonColumn btnView;
        private DataGridViewComboBoxColumn cmbAction;
        private DataGridViewButtonColumn btnReturn;
        private DataGridViewButtonColumn btnDelete;
    }
}
