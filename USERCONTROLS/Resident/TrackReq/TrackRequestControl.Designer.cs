namespace Barangay_E_Service_System.USERCONTROLS.Resident.TrackReq
{
    partial class TrackRequestControl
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSearchRequest = new Guna.UI2.WinForms.Guna2TextBox();
            lblNoResults = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dgvTrackRequests = new Guna.UI2.WinForms.Guna2DataGridView();
            ReferenceID = new DataGridViewTextBoxColumn();
            colRequestType = new DataGridViewTextBoxColumn();
            colDateRequested = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            btnEdit = new DataGridViewButtonColumn();
            btnCancel = new DataGridViewButtonColumn();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrackRequests).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 80);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial", 20.25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(23, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(193, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Track Request";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F);
            lblSubtitle.Location = new Point(25, 53);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(514, 18);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Monitor and manage the status of your submitted barangay service requests in real time.";
            // 
            // txtSearchRequest
            // 
            txtSearchRequest.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearchRequest.BorderColor = Color.Black;
            txtSearchRequest.BorderRadius = 5;
            txtSearchRequest.CustomizableEdges = customizableEdges1;
            txtSearchRequest.DefaultText = "";
            txtSearchRequest.DisabledState.BorderColor = Color.FromArgb(208, 208, 208);
            txtSearchRequest.DisabledState.FillColor = Color.FromArgb(226, 226, 226);
            txtSearchRequest.DisabledState.ForeColor = Color.FromArgb(138, 138, 138);
            txtSearchRequest.DisabledState.PlaceholderForeColor = Color.FromArgb(138, 138, 138);
            txtSearchRequest.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchRequest.Font = new Font("Arial", 10F);
            txtSearchRequest.ForeColor = Color.Black;
            txtSearchRequest.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchRequest.Location = new Point(25, 106);
            txtSearchRequest.Margin = new Padding(3, 4, 3, 4);
            txtSearchRequest.MaxLength = 200;
            txtSearchRequest.Name = "txtSearchRequest";
            txtSearchRequest.PlaceholderForeColor = SystemColors.ActiveBorder;
            txtSearchRequest.PlaceholderText = "Search by ID, name, username, or contact number...";
            txtSearchRequest.SelectedText = "";
            txtSearchRequest.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearchRequest.Size = new Size(950, 36);
            txtSearchRequest.TabIndex = 17;
            txtSearchRequest.TextChanged += txtSearchRequest_TextChanged;
            // 
            // lblNoResults
            // 
            lblNoResults.AutoSize = false;
            lblNoResults.BackColor = Color.White;
            lblNoResults.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoResults.Location = new Point(349, 440);
            lblNoResults.Name = "lblNoResults";
            lblNoResults.Size = new Size(266, 51);
            lblNoResults.TabIndex = 19;
            lblNoResults.Text = "No request found.";
            lblNoResults.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // dgvTrackRequests
            // 
            dgvTrackRequests.AllowUserToAddRows = false;
            dgvTrackRequests.AllowUserToDeleteRows = false;
            dgvTrackRequests.AllowUserToResizeColumns = false;
            dgvTrackRequests.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.White;
            dgvTrackRequests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTrackRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTrackRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTrackRequests.ColumnHeadersHeight = 35;
            dgvTrackRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvTrackRequests.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, colRequestType, colDateRequested, colStatus, btnView, btnEdit, btnCancel });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle4.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.Teal;
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvTrackRequests.DefaultCellStyle = dataGridViewCellStyle4;
            dgvTrackRequests.GridColor = Color.FromArgb(226, 232, 240);
            dgvTrackRequests.Location = new Point(25, 162);
            dgvTrackRequests.MultiSelect = false;
            dgvTrackRequests.Name = "dgvTrackRequests";
            dgvTrackRequests.ReadOnly = true;
            dgvTrackRequests.RowHeadersVisible = false;
            dgvTrackRequests.RowHeadersWidth = 51;
            dgvTrackRequests.RowTemplate.Height = 30;
            dgvTrackRequests.Size = new Size(950, 538);
            dgvTrackRequests.TabIndex = 20;
            dgvTrackRequests.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvTrackRequests.ThemeStyle.GridColor = Color.FromArgb(226, 232, 240);
            dgvTrackRequests.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvTrackRequests.ThemeStyle.HeaderStyle.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvTrackRequests.ThemeStyle.HeaderStyle.Height = 35;
            dgvTrackRequests.ThemeStyle.ReadOnly = true;
            dgvTrackRequests.ThemeStyle.RowsStyle.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvTrackRequests.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvTrackRequests.ThemeStyle.RowsStyle.Height = 30;
            dgvTrackRequests.ThemeStyle.RowsStyle.SelectionBackColor = Color.Teal;
            dgvTrackRequests.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvTrackRequests.CellContentClick += dgvTrackRequests_CellContentClick;
            // 
            // ReferenceID
            // 
            ReferenceID.DataPropertyName = "ReferenceID";
            ReferenceID.FillWeight = 50F;
            ReferenceID.HeaderText = "Reference ID";
            ReferenceID.MinimumWidth = 6;
            ReferenceID.Name = "ReferenceID";
            ReferenceID.ReadOnly = true;
            // 
            // colRequestType
            // 
            colRequestType.DataPropertyName = "RequestType";
            colRequestType.FillWeight = 50F;
            colRequestType.HeaderText = "Request Type";
            colRequestType.MinimumWidth = 6;
            colRequestType.Name = "colRequestType";
            colRequestType.ReadOnly = true;
            // 
            // colDateRequested
            // 
            colDateRequested.DataPropertyName = "DateRequested";
            dataGridViewCellStyle3.Format = "MMM d, yyyy h:mm tt";
            dataGridViewCellStyle3.NullValue = "Not recorded";
            colDateRequested.DefaultCellStyle = dataGridViewCellStyle3;
            colDateRequested.FillWeight = 50F;
            colDateRequested.HeaderText = "Date Requested";
            colDateRequested.MinimumWidth = 6;
            colDateRequested.Name = "colDateRequested";
            colDateRequested.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 30F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnView
            // 
            btnView.FillWeight = 30F;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.HeaderText = "View";
            btnView.MinimumWidth = 6;
            btnView.Name = "btnView";
            btnView.ReadOnly = true;
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // btnEdit
            // 
            btnEdit.FillWeight = 30F;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.HeaderText = "Edit";
            btnEdit.Name = "btnEdit";
            btnEdit.ReadOnly = true;
            btnEdit.Text = "Edit";
            btnEdit.UseColumnTextForButtonValue = true;
            //
            // btnCancel
            // 
            btnCancel.FillWeight = 30F;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.HeaderText = "Cancel";
            btnCancel.Name = "btnCancel";
            btnCancel.ReadOnly = true;
            btnCancel.Text = "Cancel";
            btnCancel.UseColumnTextForButtonValue = true;
            //
            // TrackRequestControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lblNoResults);
            Controls.Add(txtSearchRequest);
            Controls.Add(pnlHeader);
            Controls.Add(dgvTrackRequests);
            Name = "TrackRequestControl";
            Size = new Size(1000, 761);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrackRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchRequest;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoResults;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTrackRequests;
        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn colRequestType;
        private DataGridViewTextBoxColumn colDateRequested;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn btnView;
        private DataGridViewButtonColumn btnEdit;
        private DataGridViewButtonColumn btnCancel;
    }
}
