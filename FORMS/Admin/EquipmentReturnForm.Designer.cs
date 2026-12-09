using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class EquipmentReturnForm
    {
        private Label lblReferenceID;
        private Guna2DataGridView dgvReturnItems;
        private DataGridViewTextBoxColumn colBorrowedQuantity;
        private DataGridViewTextBoxColumn colDamagedQuantity;
        private DataGridViewTextBoxColumn colGoodQuantity;
        private DataGridViewTextBoxColumn colDamageRemarks;
        private Guna2Button btnConfirm;

        private void InitializeComponent()
        {
            Panel header = new Panel();
            Label title = new Label();
            lblReferenceID = new Label();
            Label instructions = new Label();
            dgvReturnItems = new Guna2DataGridView();
            DataGridViewTextBoxColumn colEquipmentName = new DataGridViewTextBoxColumn();
            colBorrowedQuantity = new DataGridViewTextBoxColumn();
            colDamagedQuantity = new DataGridViewTextBoxColumn();
            colGoodQuantity = new DataGridViewTextBoxColumn();
            colDamageRemarks = new DataGridViewTextBoxColumn();
            Guna2Button btnBack = new Guna2Button();
            btnConfirm = new Guna2Button();

            SuspendLayout();

            header.BackColor = Color.FromArgb(234, 245, 245);
            header.Dock = DockStyle.Top;
            header.Height = 86;

            title.AutoSize = true;
            title.Font = new Font("Arial Rounded MT Bold", 20.25F);
            title.ForeColor = Color.FromArgb(18, 52, 86);
            title.Location = new Point(28, 14);
            title.Text = "Return Equipment";

            lblReferenceID.AutoSize = true;
            lblReferenceID.ForeColor = Color.FromArgb(18, 52, 86);
            lblReferenceID.Location = new Point(28, 58);
            header.Controls.Add(title);
            header.Controls.Add(lblReferenceID);

            instructions.AutoSize = true;
            instructions.ForeColor = Color.FromArgb(18, 52, 86);
            instructions.Location = new Point(28, 103);
            instructions.Text = "Enter the damaged quantity and remarks for each damaged item.";

            dgvReturnItems.AccessibleName = "Equipment return items";
            dgvReturnItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReturnItems.AllowUserToAddRows = false;
            dgvReturnItems.AllowUserToDeleteRows = false;
            dgvReturnItems.AllowUserToResizeRows = false;
            dgvReturnItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgvReturnItems.BackgroundColor = Color.White;
            dgvReturnItems.BorderStyle = BorderStyle.FixedSingle;
            dgvReturnItems.ColumnHeadersHeight = 36;
            dgvReturnItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvReturnItems.Columns.AddRange(colEquipmentName, colBorrowedQuantity, colDamagedQuantity, colGoodQuantity, colDamageRemarks);
            dgvReturnItems.DefaultCellStyle.Padding = new Padding(7, 0, 7, 0);
            dgvReturnItems.Location = new Point(28, 130);
            dgvReturnItems.MultiSelect = false;
            dgvReturnItems.Name = "dgvReturnItems";
            dgvReturnItems.ReadOnly = false;
            dgvReturnItems.RowHeadersVisible = false;
            dgvReturnItems.RowTemplate.Height = 34;
            dgvReturnItems.Size = new Size(824, 242);
            dgvReturnItems.TabIndex = 0;
            dgvReturnItems.ThemeStyle.AlternatingRowsStyle.BackColor = Color.FromArgb(240, 245, 250);
            dgvReturnItems.ThemeStyle.GridColor = Color.FromArgb(223, 231, 239);
            dgvReturnItems.ThemeStyle.HeaderStyle.BackColor = Color.FromArgb(18, 52, 86);
            dgvReturnItems.ThemeStyle.HeaderStyle.ForeColor = Color.White;
            dgvReturnItems.ThemeStyle.HeaderStyle.Height = 36;
            dgvReturnItems.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 52, 86);
            dgvReturnItems.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvReturnItems.ThemeStyle.ReadOnly = false;
            dgvReturnItems.ThemeStyle.RowsStyle.Font = new Font("Arial Rounded MT Bold", 9.75F);
            dgvReturnItems.ThemeStyle.RowsStyle.ForeColor = Color.FromArgb(18, 52, 86);
            dgvReturnItems.ThemeStyle.RowsStyle.Height = 34;
            dgvReturnItems.ThemeStyle.RowsStyle.SelectionBackColor = Color.FromArgb(201, 221, 240);
            dgvReturnItems.ThemeStyle.RowsStyle.SelectionForeColor = Color.FromArgb(18, 52, 86);
            dgvReturnItems.CellValueChanged += dgvReturnItems_CellValueChanged;

            colEquipmentName.Name = "colEquipmentName";
            colEquipmentName.HeaderText = "Equipment";
            colEquipmentName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEquipmentName.MinimumWidth = 160;
            colEquipmentName.ReadOnly = true;

            colBorrowedQuantity.Name = "colBorrowedQuantity";
            colBorrowedQuantity.HeaderText = "Borrowed";
            colBorrowedQuantity.Width = 95;
            colBorrowedQuantity.ReadOnly = true;
            colBorrowedQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colDamagedQuantity.Name = "colDamagedQuantity";
            colDamagedQuantity.HeaderText = "Damaged";
            colDamagedQuantity.Width = 106;
            colDamagedQuantity.MaxInputLength = 10;
            colDamagedQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colGoodQuantity.Name = "colGoodQuantity";
            colGoodQuantity.HeaderText = "Good Returned";
            colGoodQuantity.Width = 121;
            colGoodQuantity.ReadOnly = true;
            colGoodQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            colDamageRemarks.Name = "colDamageRemarks";
            colDamageRemarks.HeaderText = "Damage Remarks";
            colDamageRemarks.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colDamageRemarks.FillWeight = 145;
            colDamageRemarks.MinimumWidth = 174;
            colDamageRemarks.MaxInputLength = MaxRemarksLength;

            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.BorderColor = Color.FromArgb(18, 52, 86);
            btnBack.BorderRadius = 5;
            btnBack.BorderThickness = 1;
            btnBack.CausesValidation = false;
            btnBack.DialogResult = DialogResult.Cancel;
            btnBack.FillColor = Color.White;
            btnBack.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnBack.ForeColor = Color.FromArgb(18, 52, 86);
            btnBack.Location = new Point(568, 391);
            btnBack.Size = new Size(104, 42);
            btnBack.TabIndex = 1;
            btnBack.Text = "Go Back";

            btnConfirm.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnConfirm.BorderRadius = 5;
            btnConfirm.Enabled = false;
            btnConfirm.FillColor = Color.FromArgb(18, 52, 86);
            btnConfirm.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(684, 391);
            btnConfirm.Size = new Size(168, 42);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.TabIndex = 2;
            btnConfirm.Text = "Confirm Return";
            btnConfirm.Click += btnConfirm_Click;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnBack;
            ClientSize = new Size(880, 458);
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EquipmentReturnForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Return Equipment";

            Controls.Add(btnConfirm);
            Controls.Add(btnBack);
            Controls.Add(dgvReturnItems);
            Controls.Add(instructions);
            Controls.Add(header);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
