using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    partial class AdminHomeContentControl
    {
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRecentActivities;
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges13 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges14 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            dgvRecentActivities = new Guna.UI2.WinForms.Guna2DataGridView();
            cboRecentStatus = new ComboBox();
            ReferenceID = new DataGridViewTextBoxColumn();
            RequestType = new DataGridViewTextBoxColumn();
            DateSubmitted = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            cmbAction = new DataGridViewComboBoxColumn();
            pnlPending = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblPendingCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblPending = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlApproved = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblApprovedCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblApproved = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlTotalRequests = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTotalCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblTotalRequests = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlWelcome = new Panel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTotalResidents = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2CustomGradientPanel2 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTotalCert = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2CustomGradientPanel3 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTotalReserve = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel7 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2CustomGradientPanel4 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblTotalComplaint = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            guna2HtmlLabel10 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblServiceOverview = new Guna.UI2.WinForms.Guna2HtmlLabel();
            pnlOverdue = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            lblOverdueTitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblOverdueCount = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivities).BeginInit();
            pnlPending.SuspendLayout();
            pnlApproved.SuspendLayout();
            pnlTotalRequests.SuspendLayout();
            pnlWelcome.SuspendLayout();
            guna2CustomGradientPanel1.SuspendLayout();
            guna2CustomGradientPanel2.SuspendLayout();
            guna2CustomGradientPanel3.SuspendLayout();
            guna2CustomGradientPanel4.SuspendLayout();
            pnlOverdue.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRecentActivities
            // 
            dgvRecentActivities.AllowUserToAddRows = false;
            dgvRecentActivities.AllowUserToDeleteRows = false;
            dgvRecentActivities.AllowUserToResizeColumns = false;
            dgvRecentActivities.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvRecentActivities.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentActivities.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecentActivities.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvRecentActivities.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentActivities.ColumnHeadersHeight = 35;
            dgvRecentActivities.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, RequestType, DateSubmitted, Status, btnView, cmbAction });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle3.Padding = new Padding(6, 0, 10, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvRecentActivities.DefaultCellStyle = dataGridViewCellStyle3;
            dgvRecentActivities.GridColor = Color.FromArgb(223, 231, 239);
            dgvRecentActivities.Location = new Point(25, 383);
            dgvRecentActivities.Margin = new Padding(3, 4, 3, 4);
            dgvRecentActivities.MultiSelect = false;
            dgvRecentActivities.AllowUserToOrderColumns = false;
            dgvRecentActivities.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvRecentActivities.Name = "dgvRecentActivities";
            dgvRecentActivities.RowHeadersVisible = false;
            dgvRecentActivities.RowHeadersWidth = 51;
            dgvRecentActivities.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvRecentActivities.RowTemplate.Height = 30;
            dgvRecentActivities.Size = new Size(948, 360);
            dgvRecentActivities.TabIndex = 0;
            dgvRecentActivities.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvRecentActivities.ThemeStyle.BackColor = Color.Gainsboro;
            dgvRecentActivities.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvRecentActivities.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvRecentActivities.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvRecentActivities.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentActivities.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentActivities.ThemeStyle.HeaderStyle.Height = 35;
            dgvRecentActivities.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvRecentActivities.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvRecentActivities.ThemeStyle.RowsStyle.Height = 30;
            dgvRecentActivities.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvRecentActivities.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvRecentActivities.CellContentClick += dgvRecentActivities_CellContentClick;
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
            RequestType.ReadOnly = true;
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
            DateSubmitted.ReadOnly = true;
            // 
            // Status
            // 
            Status.DataPropertyName = "Status";
            Status.Width = 112;
            Status.HeaderText = "Status";
            Status.Resizable = DataGridViewTriState.False;
            Status.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Status.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Status.Name = "Status";
            Status.ReadOnly = true;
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
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // cmbAction
            // 
            cmbAction.FlatStyle = FlatStyle.Flat;
            cmbAction.Width = 134;
            cmbAction.HeaderText = "Action";
            cmbAction.DataPropertyName = "";
            cmbAction.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cmbAction.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            cmbAction.Name = "cmbAction";
            cmbAction.Resizable = DataGridViewTriState.False;
            cmbAction.ToolTipText = "Select action";
            // 
            // pnlPending
            // 
            pnlPending.BackColor = Color.Transparent;
            pnlPending.BorderRadius = 10;
            pnlPending.BorderThickness = 1;
            pnlPending.Controls.Add(lblPendingCount);
            pnlPending.Controls.Add(lblPending);
            pnlPending.CustomizableEdges = customizableEdges1;
            pnlPending.FillColor = Color.Gainsboro;
            pnlPending.FillColor2 = Color.Gainsboro;
            pnlPending.FillColor3 = Color.Gainsboro;
            pnlPending.FillColor4 = Color.Gainsboro;
            pnlPending.Location = new Point(505, 131);
            pnlPending.Margin = new Padding(3, 4, 3, 4);
            pnlPending.Name = "pnlPending";
            pnlPending.ShadowDecoration.CustomizableEdges = customizableEdges2;
            pnlPending.Size = new Size(228, 84);
            pnlPending.TabIndex = 2;
            // 
            // lblPendingCount
            // 
            lblPendingCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPendingCount.AutoSize = false;
            lblPendingCount.BackColor = Color.Transparent;
            lblPendingCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendingCount.Location = new Point(10, 41);
            lblPendingCount.Margin = new Padding(3, 4, 3, 4);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(208, 34);
            lblPendingCount.TabIndex = 3;
            lblPendingCount.Text = "0";
            lblPendingCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblPending
            // 
            lblPending.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblPending.AutoSize = false;
            lblPending.BackColor = Color.Transparent;
            lblPending.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPending.Location = new Point(10, 12);
            lblPending.Margin = new Padding(3, 4, 3, 4);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(208, 21);
            lblPending.TabIndex = 4;
            lblPending.Text = "Pending";
            lblPending.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlApproved
            // 
            pnlApproved.BackColor = Color.Transparent;
            pnlApproved.BorderRadius = 10;
            pnlApproved.BorderThickness = 1;
            pnlApproved.Controls.Add(lblApprovedCount);
            pnlApproved.Controls.Add(lblApproved);
            pnlApproved.CustomizableEdges = customizableEdges3;
            pnlApproved.FillColor = Color.Gainsboro;
            pnlApproved.FillColor2 = Color.Gainsboro;
            pnlApproved.FillColor3 = Color.Gainsboro;
            pnlApproved.FillColor4 = Color.Gainsboro;
            pnlApproved.Location = new Point(745, 131);
            pnlApproved.Margin = new Padding(3, 4, 3, 4);
            pnlApproved.Name = "pnlApproved";
            pnlApproved.ShadowDecoration.CustomizableEdges = customizableEdges4;
            pnlApproved.Size = new Size(228, 84);
            pnlApproved.TabIndex = 5;
            // 
            // lblApprovedCount
            // 
            lblApprovedCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblApprovedCount.AutoSize = false;
            lblApprovedCount.BackColor = Color.Transparent;
            lblApprovedCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApprovedCount.Location = new Point(10, 41);
            lblApprovedCount.Margin = new Padding(3, 4, 3, 4);
            lblApprovedCount.Name = "lblApprovedCount";
            lblApprovedCount.Size = new Size(208, 34);
            lblApprovedCount.TabIndex = 6;
            lblApprovedCount.Text = "0";
            lblApprovedCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblApproved
            // 
            lblApproved.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblApproved.AutoSize = false;
            lblApproved.BackColor = Color.Transparent;
            lblApproved.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApproved.Location = new Point(10, 12);
            lblApproved.Margin = new Padding(3, 4, 3, 4);
            lblApproved.Name = "lblApproved";
            lblApproved.Size = new Size(208, 21);
            lblApproved.TabIndex = 7;
            lblApproved.Text = "Ongoing";
            lblApproved.TextAlignment = ContentAlignment.MiddleCenter;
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
            pnlTotalRequests.Location = new Point(265, 131);
            pnlTotalRequests.Margin = new Padding(3, 4, 3, 4);
            pnlTotalRequests.Name = "pnlTotalRequests";
            pnlTotalRequests.ShadowDecoration.CustomizableEdges = customizableEdges6;
            pnlTotalRequests.Size = new Size(228, 84);
            pnlTotalRequests.TabIndex = 8;
            // 
            // lblTotalCount
            // 
            lblTotalCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalCount.AutoSize = false;
            lblTotalCount.BackColor = Color.Transparent;
            lblTotalCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCount.Location = new Point(10, 41);
            lblTotalCount.Margin = new Padding(3, 4, 3, 4);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(208, 34);
            lblTotalCount.TabIndex = 9;
            lblTotalCount.Text = "0";
            lblTotalCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblTotalRequests
            // 
            lblTotalRequests.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalRequests.AutoSize = false;
            lblTotalRequests.BackColor = Color.Transparent;
            lblTotalRequests.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalRequests.Location = new Point(10, 12);
            lblTotalRequests.Margin = new Padding(3, 4, 3, 4);
            lblTotalRequests.Name = "lblTotalRequests";
            lblTotalRequests.Size = new Size(208, 21);
            lblTotalRequests.TabIndex = 10;
            lblTotalRequests.Text = "Total Requests";
            lblTotalRequests.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // pnlWelcome
            // 
            pnlWelcome.Dock = DockStyle.Top;
            pnlWelcome.AutoScrollMinSize = new Size(0, 900);
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 4, 3, 4);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 84);
            pnlWelcome.TabIndex = 11;
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(34, 25);
            lblWelcome.Margin = new Padding(3, 4, 3, 4);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(242, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Admin Dashboard";
            // 
            // guna2CustomGradientPanel1
            // 
            guna2CustomGradientPanel1.BackColor = Color.Transparent;
            guna2CustomGradientPanel1.BorderRadius = 10;
            guna2CustomGradientPanel1.BorderThickness = 1;
            guna2CustomGradientPanel1.Controls.Add(lblTotalResidents);
            guna2CustomGradientPanel1.Controls.Add(guna2HtmlLabel2);
            guna2CustomGradientPanel1.CustomizableEdges = customizableEdges7;
            guna2CustomGradientPanel1.FillColor = Color.Gainsboro;
            guna2CustomGradientPanel1.FillColor2 = Color.Gainsboro;
            guna2CustomGradientPanel1.FillColor3 = Color.Gainsboro;
            guna2CustomGradientPanel1.FillColor4 = Color.Gainsboro;
            guna2CustomGradientPanel1.Location = new Point(25, 131);
            guna2CustomGradientPanel1.Margin = new Padding(3, 4, 3, 4);
            guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            guna2CustomGradientPanel1.ShadowDecoration.CustomizableEdges = customizableEdges8;
            guna2CustomGradientPanel1.Size = new Size(228, 84);
            guna2CustomGradientPanel1.TabIndex = 11;
            // 
            // lblTotalResidents
            // 
            lblTotalResidents.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalResidents.AutoSize = false;
            lblTotalResidents.BackColor = Color.Transparent;
            lblTotalResidents.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalResidents.Location = new Point(10, 41);
            lblTotalResidents.Margin = new Padding(3, 4, 3, 4);
            lblTotalResidents.Name = "lblTotalResidents";
            lblTotalResidents.Size = new Size(208, 34);
            lblTotalResidents.TabIndex = 9;
            lblTotalResidents.Text = "0";
            lblTotalResidents.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel2
            // 
            guna2HtmlLabel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guna2HtmlLabel2.AutoSize = false;
            guna2HtmlLabel2.BackColor = Color.Transparent;
            guna2HtmlLabel2.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel2.Location = new Point(10, 12);
            guna2HtmlLabel2.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            guna2HtmlLabel2.Size = new Size(208, 21);
            guna2HtmlLabel2.TabIndex = 10;
            guna2HtmlLabel2.Text = "Total Residents";
            guna2HtmlLabel2.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel3
            // 
            guna2HtmlLabel3.BackColor = Color.Transparent;
            guna2HtmlLabel3.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel3.Location = new Point(25, 349);
            guna2HtmlLabel3.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            guna2HtmlLabel3.Size = new Size(161, 26);
            guna2HtmlLabel3.TabIndex = 12;
            guna2HtmlLabel3.Text = "Recent Activities";
            //
            // cboRecentStatus
            //
            cboRecentStatus.AccessibleName = "Filter recent activities by status";
            cboRecentStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cboRecentStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRecentStatus.Font = new Font("Arial Rounded MT Bold", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboRecentStatus.FormattingEnabled = true;
            cboRecentStatus.Items.AddRange(new object[] { "All statuses", "Rejected", "Pending", "Completed", "On going" });
            cboRecentStatus.Location = new Point(823, 347);
            cboRecentStatus.Name = "cboRecentStatus";
            cboRecentStatus.Size = new Size(150, 24);
            cboRecentStatus.TabIndex = 15;
            // 
            // guna2CustomGradientPanel2
            // 
            guna2CustomGradientPanel2.BackColor = Color.Transparent;
            guna2CustomGradientPanel2.BorderRadius = 10;
            guna2CustomGradientPanel2.BorderThickness = 1;
            guna2CustomGradientPanel2.Controls.Add(lblTotalCert);
            guna2CustomGradientPanel2.Controls.Add(guna2HtmlLabel5);
            guna2CustomGradientPanel2.CustomizableEdges = customizableEdges9;
            guna2CustomGradientPanel2.FillColor = Color.Gainsboro;
            guna2CustomGradientPanel2.FillColor2 = Color.Gainsboro;
            guna2CustomGradientPanel2.FillColor3 = Color.Gainsboro;
            guna2CustomGradientPanel2.FillColor4 = Color.Gainsboro;
            guna2CustomGradientPanel2.Location = new Point(25, 257);
            guna2CustomGradientPanel2.Margin = new Padding(3, 4, 3, 4);
            guna2CustomGradientPanel2.Name = "guna2CustomGradientPanel2";
            guna2CustomGradientPanel2.ShadowDecoration.CustomizableEdges = customizableEdges10;
            guna2CustomGradientPanel2.Size = new Size(228, 84);
            guna2CustomGradientPanel2.TabIndex = 5;
            // 
            // lblTotalCert
            // 
            lblTotalCert.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalCert.AutoSize = false;
            lblTotalCert.BackColor = Color.Transparent;
            lblTotalCert.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalCert.Location = new Point(10, 41);
            lblTotalCert.Margin = new Padding(3, 4, 3, 4);
            lblTotalCert.Name = "lblTotalCert";
            lblTotalCert.Size = new Size(208, 34);
            lblTotalCert.TabIndex = 3;
            lblTotalCert.Text = "0";
            lblTotalCert.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel5
            // 
            guna2HtmlLabel5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guna2HtmlLabel5.AutoSize = false;
            guna2HtmlLabel5.BackColor = Color.Transparent;
            guna2HtmlLabel5.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel5.Location = new Point(10, 12);
            guna2HtmlLabel5.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            guna2HtmlLabel5.Size = new Size(208, 21);
            guna2HtmlLabel5.TabIndex = 4;
            guna2HtmlLabel5.Text = "Certificates";
            guna2HtmlLabel5.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2CustomGradientPanel3
            // 
            guna2CustomGradientPanel3.BackColor = Color.Transparent;
            guna2CustomGradientPanel3.BorderRadius = 10;
            guna2CustomGradientPanel3.BorderThickness = 1;
            guna2CustomGradientPanel3.Controls.Add(lblTotalReserve);
            guna2CustomGradientPanel3.Controls.Add(guna2HtmlLabel7);
            guna2CustomGradientPanel3.CustomizableEdges = customizableEdges11;
            guna2CustomGradientPanel3.FillColor = Color.Gainsboro;
            guna2CustomGradientPanel3.FillColor2 = Color.Gainsboro;
            guna2CustomGradientPanel3.FillColor3 = Color.Gainsboro;
            guna2CustomGradientPanel3.FillColor4 = Color.Gainsboro;
            guna2CustomGradientPanel3.Location = new Point(265, 257);
            guna2CustomGradientPanel3.Margin = new Padding(3, 4, 3, 4);
            guna2CustomGradientPanel3.Name = "guna2CustomGradientPanel3";
            guna2CustomGradientPanel3.ShadowDecoration.CustomizableEdges = customizableEdges12;
            guna2CustomGradientPanel3.Size = new Size(228, 84);
            guna2CustomGradientPanel3.TabIndex = 6;
            // 
            // lblTotalReserve
            // 
            lblTotalReserve.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalReserve.AutoSize = false;
            lblTotalReserve.BackColor = Color.Transparent;
            lblTotalReserve.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalReserve.Location = new Point(10, 41);
            lblTotalReserve.Margin = new Padding(3, 4, 3, 4);
            lblTotalReserve.Name = "lblTotalReserve";
            lblTotalReserve.Size = new Size(208, 34);
            lblTotalReserve.TabIndex = 3;
            lblTotalReserve.Text = "0";
            lblTotalReserve.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel7
            // 
            guna2HtmlLabel7.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guna2HtmlLabel7.AutoSize = false;
            guna2HtmlLabel7.BackColor = Color.Transparent;
            guna2HtmlLabel7.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel7.Location = new Point(10, 12);
            guna2HtmlLabel7.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel7.Name = "guna2HtmlLabel7";
            guna2HtmlLabel7.Size = new Size(208, 21);
            guna2HtmlLabel7.TabIndex = 4;
            guna2HtmlLabel7.Text = "Reservations";
            guna2HtmlLabel7.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2CustomGradientPanel4
            // 
            guna2CustomGradientPanel4.BackColor = Color.Transparent;
            guna2CustomGradientPanel4.BorderRadius = 10;
            guna2CustomGradientPanel4.BorderThickness = 1;
            guna2CustomGradientPanel4.Controls.Add(lblTotalComplaint);
            guna2CustomGradientPanel4.Controls.Add(guna2HtmlLabel9);
            guna2CustomGradientPanel4.CustomizableEdges = customizableEdges13;
            guna2CustomGradientPanel4.FillColor = Color.Gainsboro;
            guna2CustomGradientPanel4.FillColor2 = Color.Gainsboro;
            guna2CustomGradientPanel4.FillColor3 = Color.Gainsboro;
            guna2CustomGradientPanel4.FillColor4 = Color.Gainsboro;
            guna2CustomGradientPanel4.Location = new Point(505, 257);
            guna2CustomGradientPanel4.Margin = new Padding(3, 4, 3, 4);
            guna2CustomGradientPanel4.Name = "guna2CustomGradientPanel4";
            guna2CustomGradientPanel4.ShadowDecoration.CustomizableEdges = customizableEdges14;
            guna2CustomGradientPanel4.Size = new Size(228, 84);
            guna2CustomGradientPanel4.TabIndex = 7;
            // 
            // lblTotalComplaint
            // 
            lblTotalComplaint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTotalComplaint.AutoSize = false;
            lblTotalComplaint.BackColor = Color.Transparent;
            lblTotalComplaint.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalComplaint.Location = new Point(10, 41);
            lblTotalComplaint.Margin = new Padding(3, 4, 3, 4);
            lblTotalComplaint.Name = "lblTotalComplaint";
            lblTotalComplaint.Size = new Size(208, 34);
            lblTotalComplaint.TabIndex = 3;
            lblTotalComplaint.Text = "0";
            lblTotalComplaint.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel9
            // 
            guna2HtmlLabel9.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            guna2HtmlLabel9.AutoSize = false;
            guna2HtmlLabel9.BackColor = Color.Transparent;
            guna2HtmlLabel9.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel9.Location = new Point(10, 12);
            guna2HtmlLabel9.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            guna2HtmlLabel9.Size = new Size(208, 21);
            guna2HtmlLabel9.TabIndex = 4;
            guna2HtmlLabel9.Text = "Complaints";
            guna2HtmlLabel9.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // guna2HtmlLabel10
            // 
            guna2HtmlLabel10.BackColor = Color.Transparent;
            guna2HtmlLabel10.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            guna2HtmlLabel10.Location = new Point(25, 97);
            guna2HtmlLabel10.Margin = new Padding(3, 4, 3, 4);
            guna2HtmlLabel10.Name = "guna2HtmlLabel10";
            guna2HtmlLabel10.Size = new Size(176, 26);
            guna2HtmlLabel10.TabIndex = 13;
            guna2HtmlLabel10.Text = "General Overview";
            //
            // lblServiceOverview
            //
            lblServiceOverview.BackColor = Color.Transparent;
            lblServiceOverview.Font = new Font("Arial Rounded MT Bold", 15F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblServiceOverview.ForeColor = Color.Black;
            lblServiceOverview.Location = new Point(25, 223);
            lblServiceOverview.Margin = new Padding(3, 4, 3, 4);
            lblServiceOverview.Name = "lblServiceOverview";
            lblServiceOverview.Size = new Size(176, 26);
            lblServiceOverview.TabIndex = 14;
            lblServiceOverview.Text = "Service Overview";
            //
            // pnlOverdue
            //
            pnlOverdue.BackColor = Color.Transparent;
            pnlOverdue.BorderRadius = 10;
            pnlOverdue.BorderThickness = 1;
            pnlOverdue.Controls.Add(lblOverdueCount);
            pnlOverdue.Controls.Add(lblOverdueTitle);
            pnlOverdue.FillColor = Color.Gainsboro;
            pnlOverdue.FillColor2 = Color.Gainsboro;
            pnlOverdue.FillColor3 = Color.Gainsboro;
            pnlOverdue.FillColor4 = Color.Gainsboro;
            pnlOverdue.Location = new Point(745, 257);
            pnlOverdue.Margin = new Padding(3, 4, 3, 4);
            pnlOverdue.Name = "pnlOverdue";
            pnlOverdue.Size = new Size(228, 84);
            pnlOverdue.TabIndex = 8;
            //
            // lblOverdueTitle
            //
            lblOverdueTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblOverdueTitle.AutoSize = false;
            lblOverdueTitle.BackColor = Color.Transparent;
            lblOverdueTitle.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOverdueTitle.ForeColor = Color.Black;
            lblOverdueTitle.Location = new Point(10, 12);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Size = new Size(208, 21);
            lblOverdueTitle.TabIndex = 4;
            lblOverdueTitle.Text = "Overdue";
            lblOverdueTitle.TextAlignment = ContentAlignment.MiddleCenter;
            //
            // lblOverdueCount
            //
            lblOverdueCount.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblOverdueCount.AutoSize = false;
            lblOverdueCount.BackColor = Color.Transparent;
            lblOverdueCount.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOverdueCount.ForeColor = Color.Black;
            lblOverdueCount.Location = new Point(10, 41);
            lblOverdueCount.Name = "lblOverdueCount";
            lblOverdueCount.Size = new Size(208, 34);
            lblOverdueCount.TabIndex = 3;
            lblOverdueCount.Text = "0";
            lblOverdueCount.TextAlignment = ContentAlignment.MiddleCenter;
            //
            // AdminHomeContentControl
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(guna2HtmlLabel10);
            Controls.Add(lblServiceOverview);
            Controls.Add(guna2CustomGradientPanel1);
            Controls.Add(pnlTotalRequests);
            Controls.Add(pnlPending);
            Controls.Add(pnlApproved);
            Controls.Add(guna2CustomGradientPanel2);
            Controls.Add(guna2CustomGradientPanel3);
            Controls.Add(guna2CustomGradientPanel4);
            Controls.Add(pnlOverdue);
            Controls.Add(guna2HtmlLabel3);
            Controls.Add(cboRecentStatus);
            Controls.Add(dgvRecentActivities);
            Controls.Add(pnlWelcome);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminHomeContentControl";
            Size = new Size(1000, 761);
            ((System.ComponentModel.ISupportInitialize)dgvRecentActivities).EndInit();
            pnlPending.ResumeLayout(false);
            pnlPending.PerformLayout();
            pnlApproved.ResumeLayout(false);
            pnlApproved.PerformLayout();
            pnlTotalRequests.ResumeLayout(false);
            pnlTotalRequests.PerformLayout();
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            guna2CustomGradientPanel1.ResumeLayout(false);
            guna2CustomGradientPanel1.PerformLayout();
            guna2CustomGradientPanel2.ResumeLayout(false);
            guna2CustomGradientPanel2.PerformLayout();
            guna2CustomGradientPanel3.ResumeLayout(false);
            guna2CustomGradientPanel3.PerformLayout();
            guna2CustomGradientPanel4.ResumeLayout(false);
            guna2CustomGradientPanel4.PerformLayout();
            pnlOverdue.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalResidents;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlDashboardContent;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel2;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalCert;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel5;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel3;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalReserve;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel7;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblTotalComplaint;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel9;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel10;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblServiceOverview;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel pnlOverdue;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblOverdueTitle;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblOverdueCount;
        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn RequestType;
        private DataGridViewTextBoxColumn DateSubmitted;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewButtonColumn btnView;
        private DataGridViewComboBoxColumn cmbAction;
    }
}
