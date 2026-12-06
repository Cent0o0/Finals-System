using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    partial class ResidentHomeContentControl
    {
        private System.ComponentModel.IContainer components = null;
        private Guna.UI2.WinForms.Guna2DataGridView dgvRecentRequests;
        private Guna.UI2.WinForms.Guna2HtmlLabel lblRecentRequests;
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
        private Guna.UI2.WinForms.Guna2HtmlLabel lblSubtitle;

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
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges11 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges12 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            dgvRecentRequests = new Guna.UI2.WinForms.Guna2DataGridView();
            ReferenceID = new DataGridViewTextBoxColumn();
            colRequestType = new DataGridViewTextBoxColumn();
            colDateRequested = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnView = new DataGridViewButtonColumn();
            lblRecentRequests = new Guna.UI2.WinForms.Guna2HtmlLabel();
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
            lblSubtitle = new Guna.UI2.WinForms.Guna2HtmlLabel();
            lblWelcome = new Guna.UI2.WinForms.Guna2HtmlLabel();
            ((System.ComponentModel.ISupportInitialize)dgvRecentRequests).BeginInit();
            pnlPending.SuspendLayout();
            pnlApproved.SuspendLayout();
            pnlTotalRequests.SuspendLayout();
            pnlWelcome.SuspendLayout();
            SuspendLayout();
            // 
            // dgvRecentRequests
            // 
            dgvRecentRequests.AllowUserToAddRows = false;
            dgvRecentRequests.AllowUserToDeleteRows = false;
            dgvRecentRequests.AllowUserToResizeColumns = false;
            dgvRecentRequests.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = Color.White;
            dgvRecentRequests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvRecentRequests.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvRecentRequests.BackgroundColor = Color.Gainsboro;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle6.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle6.ForeColor = Color.White;
            dataGridViewCellStyle6.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvRecentRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvRecentRequests.ColumnHeadersHeight = 35;
            dgvRecentRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvRecentRequests.Columns.AddRange(new DataGridViewColumn[] { ReferenceID, colRequestType, colDateRequested, colStatus, btnView });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle8.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.Teal;
            dataGridViewCellStyle8.SelectionForeColor = Color.White;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvRecentRequests.DefaultCellStyle = dataGridViewCellStyle8;
            dgvRecentRequests.GridColor = Color.FromArgb(226, 232, 240);
            dgvRecentRequests.Location = new Point(25, 350);
            dgvRecentRequests.Margin = new Padding(3, 4, 3, 4);
            dgvRecentRequests.MultiSelect = false;
            dgvRecentRequests.Name = "dgvRecentRequests";
            dgvRecentRequests.ReadOnly = true;
            dgvRecentRequests.RowHeadersVisible = false;
            dgvRecentRequests.RowHeadersWidth = 51;
            dgvRecentRequests.RowTemplate.Height = 30;
            dgvRecentRequests.Size = new Size(950, 394);
            dgvRecentRequests.TabIndex = 0;
            dgvRecentRequests.ThemeStyle.AlternatingRowsStyle.BackColor = Color.White;
            dgvRecentRequests.ThemeStyle.BackColor = Color.Gainsboro;
            dgvRecentRequests.ThemeStyle.GridColor = Color.FromArgb(226, 232, 240);
            dgvRecentRequests.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvRecentRequests.ThemeStyle.HeaderStyle.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dgvRecentRequests.ThemeStyle.HeaderStyle.Height = 35;
            dgvRecentRequests.ThemeStyle.ReadOnly = true;
            dgvRecentRequests.ThemeStyle.RowsStyle.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dgvRecentRequests.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvRecentRequests.ThemeStyle.RowsStyle.Height = 30;
            dgvRecentRequests.ThemeStyle.RowsStyle.SelectionBackColor = Color.Teal;
            dgvRecentRequests.ThemeStyle.RowsStyle.SelectionForeColor = Color.White;
            dgvRecentRequests.CellContentClick += dgvRecentRequests_CellContentClick;
            // 
            // ReferenceID
            // 
            ReferenceID.DataPropertyName = "ReferenceID";
            ReferenceID.FillWeight = 18F;
            ReferenceID.HeaderText = "Reference ID";
            ReferenceID.MinimumWidth = 6;
            ReferenceID.Name = "ReferenceID";
            ReferenceID.ReadOnly = true;
            // 
            // colRequestType
            // 
            colRequestType.DataPropertyName = "RequestType";
            colRequestType.FillWeight = 30F;
            colRequestType.HeaderText = "Request Type";
            colRequestType.MinimumWidth = 6;
            colRequestType.Name = "colRequestType";
            colRequestType.ReadOnly = true;
            // 
            // colDateRequested
            // 
            colDateRequested.DataPropertyName = "DateRequested";
            dataGridViewCellStyle7.Format = "MMM d, yyyy h:mm tt";
            dataGridViewCellStyle7.NullValue = "Not recorded";
            colDateRequested.DefaultCellStyle = dataGridViewCellStyle7;
            colDateRequested.FillWeight = 22F;
            colDateRequested.HeaderText = "Date Requested";
            colDateRequested.MinimumWidth = 6;
            colDateRequested.Name = "colDateRequested";
            colDateRequested.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "Status";
            colStatus.FillWeight = 12F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // btnView
            // 
            btnView.FillWeight = 18F;
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.HeaderText = "View";
            btnView.MinimumWidth = 6;
            btnView.Name = "btnView";
            btnView.ReadOnly = true;
            btnView.Text = "View";
            btnView.UseColumnTextForButtonValue = true;
            // 
            // lblRecentRequests
            // 
            lblRecentRequests.BackColor = Color.Transparent;
            lblRecentRequests.Font = new Font("Arial", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentRequests.Location = new Point(25, 316);
            lblRecentRequests.Margin = new Padding(3, 4, 3, 4);
            lblRecentRequests.Name = "lblRecentRequests";
            lblRecentRequests.Size = new Size(161, 26);
            lblRecentRequests.TabIndex = 1;
            lblRecentRequests.Text = "Recent Activities";
            // 
            // pnlPending
            // 
            pnlPending.BackColor = Color.Transparent;
            pnlPending.BorderRadius = 10;
            pnlPending.BorderThickness = 1;
            pnlPending.Controls.Add(lblApproved);
            pnlPending.Controls.Add(lblApprovedCount);
            pnlPending.CustomizableEdges = customizableEdges7;
            pnlPending.FillColor = Color.Gainsboro;
            pnlPending.FillColor2 = Color.Gainsboro;
            pnlPending.FillColor3 = Color.Gainsboro;
            pnlPending.FillColor4 = Color.Gainsboro;
            pnlPending.Location = new Point(675, 131);
            pnlPending.Margin = new Padding(3, 4, 3, 4);
            pnlPending.Name = "pnlPending";
            pnlPending.ShadowDecoration.CustomizableEdges = customizableEdges8;
            pnlPending.Size = new Size(300, 167);
            pnlPending.TabIndex = 2;
            // 
            // lblPendingCount
            // 
            lblPendingCount.BackColor = Color.Transparent;
            lblPendingCount.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingCount.Location = new Point(130, 80);
            lblPendingCount.Margin = new Padding(3, 4, 3, 4);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(18, 34);
            lblPendingCount.TabIndex = 3;
            lblPendingCount.Text = "0";
            lblPendingCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblPending
            // 
            lblPending.BackColor = Color.Transparent;
            lblPending.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPending.Location = new Point(108, 21);
            lblPending.Margin = new Padding(3, 4, 3, 4);
            lblPending.Name = "lblPending";
            lblPending.Size = new Size(67, 21);
            lblPending.TabIndex = 4;
            lblPending.Text = "Pending";
            // 
            // pnlApproved
            // 
            pnlApproved.Anchor = AnchorStyles.Top;
            pnlApproved.BackColor = Color.Transparent;
            pnlApproved.BorderRadius = 10;
            pnlApproved.BorderThickness = 1;
            pnlApproved.Controls.Add(lblPendingCount);
            pnlApproved.Controls.Add(lblPending);
            pnlApproved.CustomizableEdges = customizableEdges9;
            pnlApproved.FillColor = Color.Gainsboro;
            pnlApproved.FillColor2 = Color.Gainsboro;
            pnlApproved.FillColor3 = Color.Gainsboro;
            pnlApproved.FillColor4 = Color.Gainsboro;
            pnlApproved.Location = new Point(350, 131);
            pnlApproved.Margin = new Padding(3, 4, 3, 4);
            pnlApproved.Name = "pnlApproved";
            pnlApproved.ShadowDecoration.CustomizableEdges = customizableEdges10;
            pnlApproved.Size = new Size(300, 167);
            pnlApproved.TabIndex = 5;
            // 
            // lblApprovedCount
            // 
            lblApprovedCount.BackColor = Color.Transparent;
            lblApprovedCount.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApprovedCount.Location = new Point(141, 80);
            lblApprovedCount.Margin = new Padding(3, 4, 3, 4);
            lblApprovedCount.Name = "lblApprovedCount";
            lblApprovedCount.Size = new Size(18, 34);
            lblApprovedCount.TabIndex = 6;
            lblApprovedCount.Text = "0";
            lblApprovedCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblApproved
            // 
            lblApproved.BackColor = Color.Transparent;
            lblApproved.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblApproved.Location = new Point(109, 21);
            lblApproved.Margin = new Padding(3, 4, 3, 4);
            lblApproved.Name = "lblApproved";
            lblApproved.Size = new Size(78, 21);
            lblApproved.TabIndex = 7;
            lblApproved.Text = "Approved";
            // 
            // pnlTotalRequests
            // 
            pnlTotalRequests.BackColor = Color.Transparent;
            pnlTotalRequests.BorderRadius = 10;
            pnlTotalRequests.BorderThickness = 1;
            pnlTotalRequests.Controls.Add(lblTotalCount);
            pnlTotalRequests.Controls.Add(lblTotalRequests);
            pnlTotalRequests.CustomizableEdges = customizableEdges11;
            pnlTotalRequests.FillColor = Color.Gainsboro;
            pnlTotalRequests.FillColor2 = Color.Gainsboro;
            pnlTotalRequests.FillColor3 = Color.Gainsboro;
            pnlTotalRequests.FillColor4 = Color.Gainsboro;
            pnlTotalRequests.Location = new Point(25, 131);
            pnlTotalRequests.Margin = new Padding(3, 4, 3, 4);
            pnlTotalRequests.Name = "pnlTotalRequests";
            pnlTotalRequests.ShadowDecoration.CustomizableEdges = customizableEdges12;
            pnlTotalRequests.Size = new Size(300, 167);
            pnlTotalRequests.TabIndex = 8;
            // 
            // lblTotalCount
            // 
            lblTotalCount.BackColor = Color.Transparent;
            lblTotalCount.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalCount.Location = new Point(126, 80);
            lblTotalCount.Margin = new Padding(3, 4, 3, 4);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(18, 34);
            lblTotalCount.TabIndex = 9;
            lblTotalCount.Text = "0";
            lblTotalCount.TextAlignment = ContentAlignment.MiddleCenter;
            // 
            // lblTotalRequests
            // 
            lblTotalRequests.BackColor = Color.Transparent;
            lblTotalRequests.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalRequests.Location = new Point(83, 21);
            lblTotalRequests.Margin = new Padding(3, 4, 3, 4);
            lblTotalRequests.Name = "lblTotalRequests";
            lblTotalRequests.Size = new Size(118, 21);
            lblTotalRequests.TabIndex = 10;
            lblTotalRequests.Text = "Total Requests";
            lblTotalRequests.TextAlignment = ContentAlignment.TopCenter;
            // 
            // pnlWelcome
            // 
            pnlWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlWelcome.BackColor = Color.FromArgb(234, 245, 245);
            pnlWelcome.Controls.Add(lblSubtitle);
            pnlWelcome.Controls.Add(lblWelcome);
            pnlWelcome.Location = new Point(0, 0);
            pnlWelcome.Margin = new Padding(3, 4, 3, 4);
            pnlWelcome.Name = "pnlWelcome";
            pnlWelcome.Size = new Size(1000, 107);
            pnlWelcome.TabIndex = 11;
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(25, 72);
            lblSubtitle.Margin = new Padding(3, 4, 3, 4);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(237, 18);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View your requests and account activity.";
            // 
            // lblWelcome
            // 
            lblWelcome.BackColor = Color.Transparent;
            lblWelcome.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.FromArgb(18, 52, 86);
            lblWelcome.Location = new Point(23, 27);
            lblWelcome.Margin = new Padding(3, 4, 3, 4);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(425, 34);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome to the Resident Portal!";
            // 
            // ResidentHomeContentControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvRecentRequests);
            Controls.Add(lblRecentRequests);
            Controls.Add(pnlPending);
            Controls.Add(pnlApproved);
            Controls.Add(pnlTotalRequests);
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
            pnlWelcome.ResumeLayout(false);
            pnlWelcome.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn ReferenceID;
        private DataGridViewTextBoxColumn colRequestType;
        private DataGridViewTextBoxColumn colDateRequested;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewButtonColumn btnView;
    }
}
