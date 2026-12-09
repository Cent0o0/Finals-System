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
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            txtSearchRequest = new Guna.UI2.WinForms.Guna2TextBox();
            lblNoResults = new Guna.UI2.WinForms.Guna2HtmlLabel();
            dgvTrackRequests = new Guna.UI2.WinForms.Guna2DataGridView();
            ReferenceID = new DataGridViewTextBoxColumn();
            colRequestType = new DataGridViewTextBoxColumn();
            colDateRequested = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colCancellationReason = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTrackRequests).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(234, 245, 245);
            pnlHeader.Controls.Add(btnBackToDashboard);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1000, 107);
            pnlHeader.TabIndex = 1;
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
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular);
            lblTitle.ForeColor = Color.Black;
            lblTitle.Location = new Point(72, 36);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(193, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Track Request";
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
            txtSearchRequest.Font = new Font("Arial Rounded MT Bold", 10F);
            txtSearchRequest.ForeColor = Color.Black;
            txtSearchRequest.HoverState.BorderColor = Color.FromArgb(94, 148, 255);
            txtSearchRequest.Location = new Point(25, 133);
            txtSearchRequest.Margin = new Padding(3, 4, 3, 4);
            txtSearchRequest.MaxLength = 200;
            txtSearchRequest.Name = "txtSearchRequest";
            txtSearchRequest.PlaceholderForeColor = SystemColors.ActiveBorder;
            txtSearchRequest.PlaceholderText = "Search by reference ID or request type...";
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
            lblNoResults.Font = new Font("Arial Rounded MT Bold", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNoResults.Location = new Point(349, 454);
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
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvTrackRequests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvTrackRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvTrackRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvTrackRequests.ColumnHeadersHeight = 35;
            dgvTrackRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTrackRequests.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, colRequestType, colDateRequested, colStatus, colCancellationReason, btnView });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle4.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvTrackRequests.DefaultCellStyle = dataGridViewCellStyle4;
            dgvTrackRequests.GridColor = Color.FromArgb(223, 231, 239);
            dgvTrackRequests.Location = new Point(25, 189);
            dgvTrackRequests.MultiSelect = false;
            dgvTrackRequests.BackgroundColor = Color.Gainsboro;
            dgvTrackRequests.AllowUserToOrderColumns = false;
            dgvTrackRequests.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvTrackRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvTrackRequests.Name = "dgvTrackRequests";
            dgvTrackRequests.ReadOnly = true;
            dgvTrackRequests.RowHeadersVisible = false;
            dgvTrackRequests.RowHeadersWidth = 51;
            dgvTrackRequests.RowTemplate.Height = 30;
            dgvTrackRequests.Size = new Size(950, 511);
            dgvTrackRequests.TabIndex = 20;
            dgvTrackRequests.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvTrackRequests.ThemeStyle.BackColor = Color.Gainsboro;
            dgvTrackRequests.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvTrackRequests.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvTrackRequests.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvTrackRequests.ThemeStyle.HeaderStyle.Height = 35;
            dgvTrackRequests.ThemeStyle.ReadOnly = true;
            dgvTrackRequests.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvTrackRequests.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvTrackRequests.ThemeStyle.RowsStyle.Height = 30;
            dgvTrackRequests.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvTrackRequests.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvTrackRequests.CellContentClick += dgvTrackRequests_CellContentClick;
            // 
            // ReferenceID
            // 
            ReferenceID.DataPropertyName = "ReferenceID";
            ReferenceID.Width = 120;
            ReferenceID.HeaderText = "Reference ID";
            ReferenceID.Resizable = DataGridViewTriState.False;
            ReferenceID.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ReferenceID.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            ReferenceID.Name = "ReferenceID";
            ReferenceID.ReadOnly = true;
            // 
            // colRequestType
            // 
            colRequestType.DataPropertyName = "RequestType";
            colRequestType.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colRequestType.FillWeight = 100F;
            colRequestType.MinimumWidth = 180;
            colRequestType.HeaderText = "Request Type";
            colRequestType.Resizable = DataGridViewTriState.False;
            colRequestType.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colRequestType.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colRequestType.Name = "colRequestType";
            colRequestType.ReadOnly = true;
            // 
            // colDateRequested
            // 
            colDateRequested.DataPropertyName = "DateRequested";
            dataGridViewCellStyle3.Format = "MMM d, yyyy h:mm tt";
            dataGridViewCellStyle3.NullValue = "Not recorded";
            colDateRequested.DefaultCellStyle = dataGridViewCellStyle3;
            colDateRequested.Width = 168;
            colDateRequested.HeaderText = "Date Requested";
            colDateRequested.Resizable = DataGridViewTriState.False;
            colDateRequested.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDateRequested.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colDateRequested.Name = "colDateRequested";
            colDateRequested.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.Width = 112;
            colStatus.HeaderText = "Status";
            colStatus.Resizable = DataGridViewTriState.False;
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            //
            // colCancellationReason
            //
            colCancellationReason.DataPropertyName = "CancellationReason";
            colCancellationReason.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCancellationReason.FillWeight = 90F;
            colCancellationReason.MinimumWidth = 150;
            colCancellationReason.HeaderText = "Cancellation Reason";
            colCancellationReason.Resizable = DataGridViewTriState.False;
            colCancellationReason.Name = "colCancellationReason";
            colCancellationReason.ReadOnly = true;
            // 
            // btnView
            // 
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Width = 68;
            btnView.HeaderText = "View";
            btnView.Resizable = DataGridViewTriState.False;
            btnView.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.Name = "btnView";
            btnView.ReadOnly = true;
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // TrackRequestControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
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
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtSearchRequest;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblNoResults;
        private Guna.UI2.WinForms.Guna2DataGridView dgvTrackRequests;
        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn colRequestType;
        private DataGridViewTextBoxColumn colDateRequested;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colCancellationReason;
        private DataGridViewButtonColumn btnView;
    }
}
