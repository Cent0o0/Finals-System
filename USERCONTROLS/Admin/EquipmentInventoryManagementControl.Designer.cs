using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.USERCONTROLS.Admin
{
    partial class EquipmentInventoryManagementControl
    {
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnBackToDashboard = new Guna.UI2.WinForms.Guna2Button();
            lblTitle = new Guna2HtmlLabel();
            txtSearch = new Guna2TextBox();
            btnAddEquipment = new Guna2Button();
            dgvEquipment = new Guna2DataGridView();
            colEquipmentID = new DataGridViewTextBoxColumn();
            colEquipmentName = new DataGridViewTextBoxColumn();
            colTotalQuantity = new DataGridViewTextBoxColumn();
            colAvailableQuantity = new DataGridViewTextBoxColumn();
            colDamagedQuantity = new DataGridViewTextBoxColumn();
            btnManageDamage = new DataGridViewButtonColumn();
            btnEdit = new DataGridViewButtonColumn();
            pnlHeader.SuspendLayout();
            ((ISupportInitialize)dgvEquipment).BeginInit();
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
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Regular);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(72, 36);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(279, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Equipment Inventory";
            // 
            // txtSearch
            // 
            txtSearch.AccessibleName = "Search equipment";
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderColor = Color.Black;
            txtSearch.BorderRadius = 5;
            txtSearch.CustomizableEdges = customizableEdges1;
            txtSearch.DefaultText = "";
            txtSearch.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtSearch.Font = new Font("Arial Rounded MT Bold", 10F);
            txtSearch.ForeColor = Color.FromArgb(18, 52, 86);
            txtSearch.Location = new Point(45, 151);
            txtSearch.MaxLength = 100;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderForeColor = Color.FromArgb(100, 116, 139);
            txtSearch.PlaceholderText = "Search equipment";
            txtSearch.SelectedText = "";
            txtSearch.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtSearch.Size = new Size(722, 42);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAddEquipment
            // 
            btnAddEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddEquipment.BorderRadius = 5;
            btnAddEquipment.CustomizableEdges = customizableEdges3;
            btnAddEquipment.FillColor = Color.FromArgb(18, 52, 86);
            btnAddEquipment.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnAddEquipment.ForeColor = Color.White;
            btnAddEquipment.Location = new Point(783, 151);
            btnAddEquipment.Name = "btnAddEquipment";
            btnAddEquipment.ShadowDecoration.CustomizableEdges = customizableEdges4;
            btnAddEquipment.Size = new Size(172, 42);
            btnAddEquipment.TabIndex = 1;
            btnAddEquipment.Text = "Add Equipment";
            btnAddEquipment.Click += btnAddEquipment_Click;
            // 
            // dgvEquipment
            // 
            dgvEquipment.AllowUserToAddRows = false;
            dgvEquipment.AllowUserToDeleteRows = false;
            dgvEquipment.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 245, 250);
            dgvEquipment.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEquipment.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dgvEquipment.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEquipment.ColumnHeadersHeight = 42;
            dgvEquipment.Columns.AddRange(new DataGridViewColumn[] { colEquipmentID, colEquipmentName, colTotalQuantity, colAvailableQuantity, colDamagedQuantity, btnEdit, btnManageDamage });
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Arial Rounded MT Bold", 9F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(51, 65, 85);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvEquipment.DefaultCellStyle = dataGridViewCellStyle5;
            dgvEquipment.GridColor = Color.FromArgb(223, 231, 239);
            dgvEquipment.Location = new Point(45, 211);
            dgvEquipment.MultiSelect = false;
            dgvEquipment.BackgroundColor = Color.Gainsboro;
            dgvEquipment.AllowUserToOrderColumns = false;
            dgvEquipment.AllowUserToResizeColumns = false;
            dgvEquipment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipment.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvEquipment.Name = "dgvEquipment";
            dgvEquipment.ReadOnly = true;
            dgvEquipment.RowHeadersVisible = false;
            dgvEquipment.RowTemplate.Height = 36;
            dgvEquipment.Size = new Size(910, 505);
            dgvEquipment.TabIndex = 2;
            dgvEquipment.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvEquipment.ThemeStyle.BackColor = Color.Gainsboro;
            dgvEquipment.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvEquipment.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvEquipment.ThemeStyle.HeaderStyle.Font = new Font("Arial Rounded MT Bold", 9F, FontStyle.Regular);
            dgvEquipment.ThemeStyle.HeaderStyle.HeaightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEquipment.ThemeStyle.HeaderStyle.Height = 42;
            dgvEquipment.ThemeStyle.ReadOnly = true;
            dgvEquipment.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9F);
            dgvEquipment.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvEquipment.ThemeStyle.RowsStyle.Height = 36;
            dgvEquipment.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvEquipment.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvEquipment.CellContentClick += dgvEquipment_CellContentClick;
            // 
            // colEquipmentID
            // 
            colEquipmentID.DataPropertyName = "EquipmentID";
            colEquipmentID.HeaderText = "Equipment ID";
            colEquipmentID.Resizable = DataGridViewTriState.False;
            colEquipmentID.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentID.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentID.Name = "colEquipmentID";
            colEquipmentID.ReadOnly = true;
            colEquipmentID.Visible = false;
            // 
            // colEquipmentName
            // 
            colEquipmentName.DataPropertyName = "EquipmentName";
            colEquipmentName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEquipmentName.FillWeight = 100F;
            colEquipmentName.MinimumWidth = 160;
            colEquipmentName.HeaderText = "Equipment Name";
            colEquipmentName.Resizable = DataGridViewTriState.False;
            colEquipmentName.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colEquipmentName.Name = "colEquipmentName";
            colEquipmentName.ReadOnly = true;
            // 
            // colTotalQuantity
            // 
            colTotalQuantity.DataPropertyName = "TotalQuantity";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotalQuantity.DefaultCellStyle = dataGridViewCellStyle3;
            colTotalQuantity.Width = 128;
            colTotalQuantity.HeaderText = "Total Quantity";
            colTotalQuantity.Resizable = DataGridViewTriState.False;
            colTotalQuantity.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotalQuantity.Name = "colTotalQuantity";
            colTotalQuantity.ReadOnly = true;
            // 
            // colAvailableQuantity
            // 
            colAvailableQuantity.DataPropertyName = "AvailableQuantity";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAvailableQuantity.DefaultCellStyle = dataGridViewCellStyle4;
            colAvailableQuantity.Width = 150;
            colAvailableQuantity.HeaderText = "Available Quantity";
            colAvailableQuantity.Resizable = DataGridViewTriState.False;
            colAvailableQuantity.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAvailableQuantity.Name = "colAvailableQuantity";
            colAvailableQuantity.ReadOnly = true;
            //
            // colDamagedQuantity
            //
            colDamagedQuantity.DataPropertyName = "DamagedQuantity";
            colDamagedQuantity.DefaultCellStyle = dataGridViewCellStyle4;
            colDamagedQuantity.Width = 142;
            colDamagedQuantity.HeaderText = "Damaged Quantity";
            colDamagedQuantity.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDamagedQuantity.Resizable = DataGridViewTriState.False;
            colDamagedQuantity.Name = "colDamagedQuantity";
            colDamagedQuantity.ReadOnly = true;
            // 
            // btnEdit
            // 
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Width = 68;
            btnEdit.HeaderText = "Edit";
            btnEdit.Resizable = DataGridViewTriState.False;
            btnEdit.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnEdit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnEdit.Name = "btnEdit";
            btnEdit.ReadOnly = true;
            btnEdit.Text = "Edit";
            btnEdit.UseColumnTextForButtonValue = true;
            //
            // btnManageDamage
            //
            btnManageDamage.FlatStyle = FlatStyle.Flat;
            btnManageDamage.Width = 130;
            btnManageDamage.HeaderText = "Damage Actions";
            btnManageDamage.Resizable = DataGridViewTriState.False;
            btnManageDamage.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnManageDamage.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            btnManageDamage.Name = "btnManageDamage";
            btnManageDamage.ReadOnly = true;
            btnManageDamage.Text = "Manage Damage";
            btnManageDamage.UseColumnTextForButtonValue = true;
            // 
            // EquipmentInventoryManagementControl
            // 
            AutoScaleDimensions = new SizeF(8F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 248, 250);
            Controls.Add(txtSearch);
            Controls.Add(btnAddEquipment);
            Controls.Add(dgvEquipment);
            Controls.Add(pnlHeader);
            Name = "EquipmentInventoryManagementControl";
            Size = new Size(1000, 761);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((ISupportInitialize)dgvEquipment).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2Button btnBackToDashboard;
        private Guna2HtmlLabel lblTitle;
        private Guna2TextBox txtSearch;
        private Guna2Button btnAddEquipment;
        private Guna2DataGridView dgvEquipment;
        private DataGridViewTextBoxColumn colEquipmentID;
        private DataGridViewTextBoxColumn colEquipmentName;
        private DataGridViewTextBoxColumn colTotalQuantity;
        private DataGridViewTextBoxColumn colAvailableQuantity;
        private DataGridViewTextBoxColumn colDamagedQuantity;
        private DataGridViewButtonColumn btnManageDamage;
        private DataGridViewButtonColumn btnEdit;
    }
}
