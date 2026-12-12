using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentHomeContentControl
    {
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRecentRequests;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRecentRequests;
        private ComboBox cboRecentStatus;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlPending;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPendingCount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblPending;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlApproved;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblApprovedCount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblApproved;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlTotalRequests;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalCount;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalRequests;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlCompleted;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCompleted;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblCompletedCount;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlRejected;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRejected;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRejectedCount;
        private Panel pnlWelcome;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblWelcome;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            dgvRecentRequests = new Guna.UI2.WinForms.Guna2DataGridView();
            lblRecentRequests = new Guna.UI2.WinForms.Guna2HtmlLabel();
            cboRecentStatus = new ComboBox();
            pnlPending = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblApproved = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblApprovedCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblPendingCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblPending = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlApproved = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            pnlTotalRequests = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTotalCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTotalRequests = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlCompleted = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblCompleted = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblCompletedCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlRejected = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblRejected = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblRejectedCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlWelcome = new Panel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ReferenceID = new DataGridViewTextBoxColumn();
            colRequestType = new DataGridViewTextBoxColumn();
            colDateRequested = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnEdit = new DataGridViewButtonColumn();
            btnCancel = new DataGridViewButtonColumn();
            btnView = new DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)dgvRecentRequests).BeginInit();
            pnlPending.SuspendLayout();
            pnlApproved.SuspendLayout();
            pnlTotalRequests.SuspendLayout();
            pnlCompleted.SuspendLayout();
            pnlRejected.SuspendLayout();
            pnlWelcome.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRecentRequests
            // 
            dgvRecentRequests.AllowUserToAddRows = false;
            dgvRecentRequests.AllowUserToDeleteRows = false;
            dgvRecentRequests.AllowUserToResizeColumns = false;
            dgvRecentRequests.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvRecentRequests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentRequests.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRecentRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentRequests.ColumnHeadersHeight = 35;
            dgvRecentRequests.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, colRequestType, colDateRequested, colStatus, btnEdit, btnCancel, btnView });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle4.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvRecentRequests.DefaultCellStyle = dataGridViewCellStyle4;
            dgvRecentRequests.GridColor = Color.FromArgb(223, 231, 239);
            dgvRecentRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecentRequests.Location = new Point(25, 287);
            dgvRecentRequests.Margin = new Padding(3, 4, 3, 4);
            dgvRecentRequests.MultiSelect = false;
            dgvRecentRequests.AllowUserToOrderColumns = false;
            dgvRecentRequests.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvRecentRequests.Name = "dgvRecentRequests";
            dgvRecentRequests.ReadOnly = true;
            dgvRecentRequests.RowHeadersVisible = false;
            dgvRecentRequests.RowHeadersWidth = 51;
            dgvRecentRequests.RowTemplate.Height = 30;
            dgvRecentRequests.Size = new Size(950, 457);
            dgvRecentRequests.TabIndex = 0;
            dgvRecentRequests.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvRecentRequests.ThemeStyle.BackColor = Color.Gainsboro;
            dgvRecentRequests.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvRecentRequests.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvRecentRequests.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvRecentRequests.ThemeStyle.HeaderStyle.Height = 35;
            dgvRecentRequests.ThemeStyle.ReadOnly = true;
            dgvRecentRequests.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvRecentRequests.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvRecentRequests.ThemeStyle.RowsStyle.Height = 30;
            dgvRecentRequests.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvRecentRequests.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvRecentRequests.CellContentClick += dgvRecentRequests_CellContentClick;
            // 
            // lblRecentRequests
            // 
            lblRecentRequests.BackColor = Color.Transparent;
            lblRecentRequests.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRecentRequests.Location = new Point(25, 253);
            lblRecentRequests.Margin = new Padding(3, 4, 3, 4);
            lblRecentRequests.Name = "lblRecentRequests";
            lblRecentRequests.Size = new Size(161, 26);
            lblRecentRequests.TabIndex = 1;
            lblRecentRequests.Text = "Recent Activities";
            //
            // cboRecentStatus
            //
            cboRecentStatus.AccessibleName = "Filter recent activities by status";
            cboRecentStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboRecentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRecentStatus.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRecentStatus.FormattingEnabled = true;
            cboRecentStatus.Items.AddRange(new object[] { "All statuses", "Rejected", "Pending", "Completed", "On going" });
            cboRecentStatus.Location = new Point(825, 251);
            cboRecentStatus.Name = "cboRecentStatus";
            cboRecentStatus.Size = new Size(150, 24);
            cboRecentStatus.TabIndex = 14;
            cboRecentStatus.SelectedIndexChanged += cboRecentStatus_SelectedIndexChanged;
            // 
            // pnlPending
            // 
            pnlPending.BackColor = Color.Transparent;
            pnlPending.BorderRadius = 10;
            pnlPending.BorderThickness = 1;
            pnlPending.Controls.Add(lblApproved);
            pnlPending.Controls.Add(lblApprovedCount);
            pnlPending.CustomizableEdges = customizableEdges1;
            pnlPending.FillColor = Color.Gainsboro;
            pnlPending.FillColor2 = Color.Gainsboro;
            pnlPending.FillColor3 = Color.Gainsboro;
            pnlPending.FillColor4 = Color.Gainsboro;
            pnlPending.Location = new Point(412, 131);
            pnlPending.Margin = new Padding(3, 4, 3, 4);
            pnlPending.Name = "pnlPending";
            pnlPending.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlPending.Size = new Size(176, 104);
            pnlPending.TabIndex = 2;
            // 
            // lblApproved
            // 
            lblApproved.BackColor = Color.Transparent;
            lblApproved.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApproved.Location = new Point(12, 15);
            lblApproved.Margin = new Padding(3, 4, 3, 4);
            lblApproved.Name = "lblApproved";
            lblApproved.AutoSize = false;
            lblApproved.Size = new Size(152, 21);
            lblApproved.TabIndex = 7;
            lblApproved.Text = "Ongoing";
            lblApproved.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblApprovedCount
            // 
            lblApprovedCount.BackColor = Color.Transparent;
            lblApprovedCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApprovedCount.Location = new Point(12, 45);
            lblApprovedCount.Margin = new Padding(3, 4, 3, 4);
            lblApprovedCount.Name = "lblApprovedCount";
            lblApprovedCount.AutoSize = false;
            lblApprovedCount.Size = new Size(152, 34);
            lblApprovedCount.TabIndex = 6;
            lblApprovedCount.Text = "0";
            lblApprovedCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblPendingCount
            // 
            lblPendingCount.BackColor = Color.Transparent;
            lblPendingCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendingCount.Location = new Point(12, 45);
            lblPendingCount.Margin = new Padding(3, 4, 3, 4);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.AutoSize = false;
            lblPendingCount.Size = new Size(152, 34);
            lblPendingCount.TabIndex = 3;
            lblPendingCount.Text = "0";
            lblPendingCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblPending
            // 
            lblPending.BackColor = Color.Transparent;
            lblPending.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPending.Location = new Point(12, 15);
            lblPending.Margin = new Padding(3, 4, 3, 4);
            lblPending.Name = "lblPending";
            lblPending.AutoSize = false;
            lblPending.Size = new Size(152, 21);
            lblPending.TabIndex = 4;
            lblPending.Text = "Pending";
            lblPending.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlApproved
            // 
            pnlApproved.BackColor = Color.Transparent;
            pnlApproved.BorderRadius = 10;
            pnlApproved.BorderThickness = 1;
            pnlApproved.Controls.Add(lblPendingCount);
            pnlApproved.Controls.Add(lblPending);
            pnlApproved.CustomizableEdges = customizableEdges3;
            pnlApproved.FillColor = Color.Gainsboro;
            pnlApproved.FillColor2 = Color.Gainsboro;
            pnlApproved.FillColor3 = Color.Gainsboro;
            pnlApproved.FillColor4 = Color.Gainsboro;
            pnlApproved.Location = new Point(219, 131);
            pnlApproved.Margin = new Padding(3, 4, 3, 4);
            pnlApproved.Name = "pnlApproved";
            pnlApproved.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlApproved.Size = new Size(176, 104);
            pnlApproved.TabIndex = 5;
            // 
            // pnlTotalRequests
            // 
            pnlTotalRequests.BackColor = Color.Transparent;
            pnlTotalRequests.BorderRadius = 10;
            pnlTotalRequests.BorderThickness = 1;
            pnlTotalRequests.Controls.Add(lblTotalCount);
            pnlTotalRequests.Controls.Add(lblTotalRequests);
            pnlTotalRequests.CustomizableEdges = customizableEdges5;
            pnlTotalRequests.FillColor = Color.Gainsboro;
            pnlTotalRequests.FillColor2 = Color.Gainsboro;
            pnlTotalRequests.FillColor3 = Color.Gainsboro;
            pnlTotalRequests.FillColor4 = Color.Gainsboro;
            pnlTotalRequests.Location = new Point(25, 131);
            pnlTotalRequests.Margin = new Padding(3, 4, 3, 4);
            pnlTotalRequests.Name = "pnlTotalRequests";
            pnlTotalRequests.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlTotalRequests.Size = new Size(176, 104);
            pnlTotalRequests.TabIndex = 8;
            // 
            // lblTotalCount
            // 
            lblTotalCount.BackColor = Color.Transparent;
            lblTotalCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCount.Location = new Point(12, 45);
            lblTotalCount.Margin = new Padding(3, 4, 3, 4);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.AutoSize = false;
            lblTotalCount.Size = new Size(152, 34);
            lblTotalCount.TabIndex = 9;
            lblTotalCount.Text = "0";
            lblTotalCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblTotalRequests
            // 
            lblTotalRequests.BackColor = Color.Transparent;
            lblTotalRequests.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRequests.Location = new Point(12, 15);
            lblTotalRequests.Margin = new Padding(3, 4, 3, 4);
            lblTotalRequests.Name = "lblTotalRequests";
            lblTotalRequests.AutoSize = false;
            lblTotalRequests.Size = new Size(152, 21);
            lblTotalRequests.TabIndex = 10;
            lblTotalRequests.Text = "Total Requests";
            lblTotalRequests.TextAlignment = ContentAlignment.MiddleCenter;
            //
            // pnlCompleted
            //
            pnlCompleted.BackColor = Color.Transparent;
            pnlCompleted.BorderRadius = 10;
            pnlCompleted.BorderThickness = 1;
            pnlCompleted.Controls.Add(lblCompletedCount);
            pnlCompleted.Controls.Add(lblCompleted);
            pnlCompleted.FillColor = Color.Gainsboro;
            pnlCompleted.FillColor2 = Color.Gainsboro;
            pnlCompleted.FillColor3 = Color.Gainsboro;
            pnlCompleted.FillColor4 = Color.Gainsboro;
            pnlCompleted.Location = new Point(606, 131);
            pnlCompleted.Margin = new Padding(3, 4, 3, 4);
            pnlCompleted.Name = "pnlCompleted";
            pnlCompleted.Size = new Size(176, 104);
            pnlCompleted.TabIndex = 12;
            //
            // lblCompleted
            //
            lblCompleted.AutoSize = false;
            lblCompleted.BackColor = Color.Transparent;
            lblCompleted.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCompleted.Location = new Point(12, 15);
            lblCompleted.Margin = new Padding(3, 4, 3, 4);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(152, 21);
            lblCompleted.TabIndex = 10;
            lblCompleted.Text = "Completed";
            lblCompleted.TextAlignment = ContentAlignment.MiddleCenter;
            //
            // lblCompletedCount
            //
            lblCompletedCount.AutoSize = false;
            lblCompletedCount.BackColor = Color.Transparent;
            lblCompletedCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCompletedCount.Location = new Point(12, 45);
            lblCompletedCount.Margin = new Padding(3, 4, 3, 4);
            lblCompletedCount.Name = "lblCompletedCount";
            lblCompletedCount.Size = new Size(152, 34);
            lblCompletedCount.TabIndex = 9;
            lblCompletedCount.Text = "0";
            lblCompletedCount.TextAlignment = ContentAlignment.MiddleCenter;
            //
            // pnlRejected
            //
            pnlRejected.BackColor = Color.Transparent;
            pnlRejected.BorderRadius = 10;
            pnlRejected.BorderThickness = 1;
            pnlRejected.Controls.Add(lblRejectedCount);
            pnlRejected.Controls.Add(lblRejected);
            pnlRejected.FillColor = Color.Gainsboro;
            pnlRejected.FillColor2 = Color.Gainsboro;
            pnlRejected.FillColor3 = Color.Gainsboro;
            pnlRejected.FillColor4 = Color.Gainsboro;
            pnlRejected.Location = new Point(799, 131);
            pnlRejected.Margin = new Padding(3, 4, 3, 4);
            pnlRejected.Name = "pnlRejected";
            pnlRejected.Size = new Size(176, 104);
            pnlRejected.TabIndex = 13;
            //
            // lblRejected
            //
            lblRejected.AutoSize = false;
            lblRejected.BackColor = Color.Transparent;
            lblRejected.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRejected.Location = new Point(12, 15);
            lblRejected.Margin = new Padding(3, 4, 3, 4);
            lblRejected.Name = "lblRejected";
            lblRejected.Size = new Size(152, 21);
            lblRejected.TabIndex = 10;
            lblRejected.Text = "Rejected";
            lblRejected.TextAlignment = ContentAlignment.MiddleCenter;
            //
            // lblRejectedCount
            //
            lblRejectedCount.AutoSize = false;
            lblRejectedCount.BackColor = Color.Transparent;
            lblRejectedCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRejectedCount.Location = new Point(12, 45);
            lblRejectedCount.Margin = new Padding(3, 4, 3, 4);
            lblRejectedCount.Name = "lblRejectedCount";
            lblRejectedCount.Size = new Size(152, 34);
            lblRejectedCount.TabIndex = 9;
            lblRejectedCount.Text = "0";
            lblRejectedCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlWelcome
            // 
            pnlWelcome.Dock = DockStyle.Top;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 4, 3, 4);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 107);
            pnlWelcome.TabIndex = 11;
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(23, 36);
            lblWelcome.Margin = new Padding(3, 4, 3, 4);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(425, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to the Resident Portal!";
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
            colStatus.Width = 105;
            colStatus.HeaderText = "Status";
            colStatus.Resizable = DataGridViewTriState.False;
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnEdit
            // 
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Width = 62;
            btnEdit.HeaderText = "Edit";
            btnEdit.Resizable = DataGridViewTriState.False;
            btnEdit.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnEdit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnEdit.Name = "btnEdit";
            btnEdit.ReadOnly = true;
            btnEdit.Text = "Edit";
            btnEdit.UseColumnTextForButtonValue = false;
            // 
            // btnCancel
            // 
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Width = 70;
            btnCancel.HeaderText = "Cancel";
            btnCancel.Resizable = DataGridViewTriState.False;
            btnCancel.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnCancel.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnCancel.Name = "btnCancel";
            btnCancel.ReadOnly = true;
            btnCancel.Text = "Cancel";
            btnCancel.UseColumnTextForButtonValue = false;
            // 
            // btnView
            // 
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Width = 62;
            btnView.HeaderText = "View";
            btnView.Resizable = DataGridViewTriState.False;
            btnView.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnView.Name = "btnView";
            btnView.ReadOnly = true;
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // ResidentHomeContentControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(dgvRecentRequests);
            Controls.Add(lblRecentRequests);
            Controls.Add(cboRecentStatus);
            Controls.Add(pnlPending);
            Controls.Add(pnlApproved);
            Controls.Add(pnlTotalRequests);
            Controls.Add(pnlCompleted);
            Controls.Add(pnlRejected);
            Controls.Add(pnlWelcome);
            Margin = new Padding(4);
            Name = "ResidentHomeContentControl";
            Size = new Size(1000, 761);
            Load += ResidentHomeContentControl_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRecentRequests).EndInit();
            pnlPending.ResumeLayout(false);
            pnlPending.PerformLayout();
            pnlApproved.ResumeLayout(false);
            pnlApproved.PerformLayout();
            pnlTotalRequests.ResumeLayout(false);
            pnlTotalRequests.PerformLayout();
            pnlCompleted.ResumeLayout(false);
            pnlCompleted.PerformLayout();
            pnlRejected.ResumeLayout(false);
            pnlRejected.PerformLayout();
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn colRequestType;
        private DataGridViewTextBoxColumn colDateRequested;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn btnEdit;
        private DataGridViewButtonColumn btnCancel;
        private DataGridViewButtonColumn btnView;
    }
}
