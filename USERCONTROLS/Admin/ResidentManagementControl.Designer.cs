namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    partial class ResidentManagementControl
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pnlWelcome = new Panel();
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            lblWelcome = new Label();
            txtSearchResident = new Guna.UI2.WinForms.Guna2TextBox();
            btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            dgvResidents = new Guna.UI2.WinForms.Guna2DataGridView();
            ResidentID = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Email = new DataGridViewTextBoxColumn();
            ContactNumber = new DataGridViewTextBoxColumn();
            Address = new DataGridViewTextBoxColumn();
            RegistrationDate = new DataGridViewTextBoxColumn();
            colAccountStatus = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            lblNoResults = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlWelcome.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResidents).BeginInit();
            SuspendLayout();
            // 
            // pnlWelcome
            // 
            pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(btnBackToDashboard);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 5, 3, 5);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 107);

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
            pnlWelcome.TabIndex = 14;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(72, 36);
            lblWelcome.Margin = new Padding(3, 5, 3, 5);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(266, 42);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Resident Accounts";
            // 
            // txtSearchResident
            // 
            txtSearchResident.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchResident.BorderColor = Color.Black;
            txtSearchResident.BorderRadius = 5;
            txtSearchResident.CustomizableEdges = customizableEdges1;
            txtSearchResident.DefaultText = "";
            txtSearchResident.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearchResident.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearchResident.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearchResident.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearchResident.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchResident.Font = new Font("Arial Rounded MT Bold", 10F);
            txtSearchResident.ForeColor = Color.Black;
            txtSearchResident.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchResident.Location = new Point(25, 141);
            txtSearchResident.Margin = new Padding(3, 7, 3, 7);
            txtSearchResident.MaxLength = 200;
            txtSearchResident.Name = "txtSearchResident";
            txtSearchResident.PlaceholderForeColor = SystemColors.ActiveBorder;
            txtSearchResident.PlaceholderText = "Search by ID, name, email, contact number, or address...";
            txtSearchResident.SelectedText = "";
            txtSearchResident.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearchResident.Size = new Size(760, 48);
            txtSearchResident.TabIndex = 16;
            txtSearchResident.TextChanged += txtSearchResident_TextChanged;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BorderRadius = 5;
            btnRefresh.CustomizableEdges = customizableEdges3;
            btnRefresh.DisabledState.BorderColor = Color.DarkGray;
            btnRefresh.DisabledState.CustomBorderColor = Color.DarkGray;
            btnRefresh.DisabledState.FillColor = Color.FromArgb(169, 169, 169);
            btnRefresh.DisabledState.ForeColor = Color.FromArgb(141, 141, 141);
            btnRefresh.FillColor = Color.FromArgb(18, 52, 86);
            btnRefresh.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(805, 141);
            btnRefresh.Margin = new Padding(3, 5, 3, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnRefresh.Size = new Size(168, 48);
            btnRefresh.TabIndex = 17;
            btnRefresh.Text = "Refresh";
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvResidents
            // 
            dgvResidents.AllowUserToAddRows = false;
            dgvResidents.AllowUserToResizeColumns = false;
            dgvResidents.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvResidents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvResidents.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResidents.AutoGenerateColumns = false;
            dgvResidents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvResidents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvResidents.ColumnHeadersHeight = 44;
            dgvResidents.Columns.AddRange(new DataGridViewColumn[] { ResidentID, FullName, Email, ContactNumber, Address, RegistrationDate, colAccountStatus, btnView });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle9.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvResidents.DefaultCellStyle = dataGridViewCellStyle9;
            dgvResidents.GridColor = Color.FromArgb(223, 231, 239);
            dgvResidents.Location = new Point(25, 217);
            dgvResidents.Margin = new Padding(3, 5, 3, 5);
            dgvResidents.MultiSelect = false;
            dgvResidents.BackgroundColor = Color.Gainsboro;
            dgvResidents.AllowUserToOrderColumns = false;
            dgvResidents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResidents.Name = "dgvResidents";
            dgvResidents.ReadOnly = true;
            dgvResidents.RowHeadersVisible = false;
            dgvResidents.RowHeadersWidth = 51;
            dgvResidents.RowTemplate.Height = 30;
            dgvResidents.Size = new Size(951, 519);
            dgvResidents.TabIndex = 18;
            dgvResidents.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvResidents.ThemeStyle.BackColor = Color.Gainsboro;
            dgvResidents.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvResidents.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvResidents.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvResidents.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvResidents.ThemeStyle.HeaderStyle.Height = 44;
            dgvResidents.ThemeStyle.ReadOnly = true;
            dgvResidents.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvResidents.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvResidents.ThemeStyle.RowsStyle.Height = 30;
            dgvResidents.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvResidents.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvResidents.CellContentClick += dgvResidents_CellContentClick;
            // 
            // ResidentID
            // 
            ResidentID.DataPropertyName = "ResidentID";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ResidentID.DefaultCellStyle = dataGridViewCellStyle3;
            ResidentID.Width = 88;
            ResidentID.HeaderText = "Resident ID";
            ResidentID.Resizable = DataGridViewTriState.False;
            ResidentID.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ResidentID.Name = "ResidentID";
            ResidentID.ReadOnly = true;
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            FullName.DefaultCellStyle = dataGridViewCellStyle4;
            FullName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            FullName.FillWeight = 30F;
            FullName.MinimumWidth = 115;
            FullName.HeaderText = "Full Name";
            FullName.Resizable = DataGridViewTriState.False;
            FullName.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            FullName.Name = "FullName";
            FullName.ReadOnly = true;
            // 
            // Email
            // 
            Email.DataPropertyName = "Email";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            Email.DefaultCellStyle = dataGridViewCellStyle5;
            Email.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Email.FillWeight = 33F;
            Email.MinimumWidth = 125;
            Email.HeaderText = "Email";
            Email.Resizable = DataGridViewTriState.False;
            Email.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            Email.Name = "Email";
            Email.ReadOnly = true;
            // 
            // ContactNumber
            // 
            ContactNumber.DataPropertyName = "ContactNumber";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ContactNumber.DefaultCellStyle = dataGridViewCellStyle6;
            ContactNumber.Width = 123;
            ContactNumber.HeaderText = "Contact Number";
            ContactNumber.Resizable = DataGridViewTriState.False;
            ContactNumber.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ContactNumber.Name = "ContactNumber";
            ContactNumber.ReadOnly = true;
            // 
            // Address
            // 
            Address.DataPropertyName = "Address";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            Address.DefaultCellStyle = dataGridViewCellStyle7;
            Address.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Address.FillWeight = 37F;
            Address.MinimumWidth = 140;
            Address.HeaderText = "Address";
            Address.Resizable = DataGridViewTriState.False;
            Address.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            Address.Name = "Address";
            Address.ReadOnly = true;
            // 
            // RegistrationDate
            // 
            RegistrationDate.DataPropertyName = "RegistrationDate";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            RegistrationDate.DefaultCellStyle = dataGridViewCellStyle8;
            RegistrationDate.Width = 138;
            RegistrationDate.HeaderText = "Registration Date";
            RegistrationDate.Resizable = DataGridViewTriState.False;
            RegistrationDate.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            RegistrationDate.Name = "RegistrationDate";
            RegistrationDate.ReadOnly = true;
            //
            // colAccountStatus
            //
            colAccountStatus.DataPropertyName = "AccountStatus";
            colAccountStatus.Width = 112;
            colAccountStatus.HeaderText = "Account Status";
            colAccountStatus.Resizable = DataGridViewTriState.False;
            colAccountStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAccountStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAccountStatus.Name = "colAccountStatus";
            colAccountStatus.ReadOnly = true;
            // 
            // btnView
            // 
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Width = 70;
            btnView.HeaderText = "Actions";
            btnView.Resizable = DataGridViewTriState.False;
            btnView.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.Name = "btnView";
            btnView.ReadOnly = true;
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // lblNoResults
            // 
            lblNoResults.AutoSize = false;
            lblNoResults.BackColor = Color.Transparent;
            lblNoResults.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoResults.Location = new Point(405, 452);
            lblNoResults.Margin = new Padding(3, 5, 3, 5);
            lblNoResults.Name = "lblNoResults";
            lblNoResults.Size = new Size(161, 43);
            lblNoResults.TabIndex = 2;
            lblNoResults.Text = "No resident found.";
            lblNoResults.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // ResidentManagementControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblNoResults);
            Controls.Add(dgvResidents);
            Controls.Add(btnRefresh);
            Controls.Add(txtSearchResident);
            Controls.Add(pnlWelcome);
            Margin = new Padding(3, 5, 3, 5);
            Name = "ResidentManagementControl";
            Size = new Size(1000, 761);
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResidents).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlWelcome;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private Label lblWelcome;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchResident;
        private Guna.UI2.WinForms.Guna2Button btnRefresh;
        private Guna.UI2.WinForms.Guna2DataGridView dgvResidents;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoResults;
        private DataGridViewTextBoxColumn ResidentID;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Email;
        private DataGridViewTextBoxColumn ContactNumber;
        private DataGridViewTextBoxColumn Address;
        private DataGridViewTextBoxColumn RegistrationDate;
        private DataGridViewTextBoxColumn colAccountStatus;
        private DataGridViewButtonColumn btnView;
    }
}
