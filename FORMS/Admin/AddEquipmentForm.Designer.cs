using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class AddEquipmentForm
    {
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            pnlHeader = new Panel();
            lblTitle = new Guna2HtmlLabel();
            lblSubtitle = new Guna2HtmlLabel();
            lblEquipmentName = new Label();
            txtEquipmentName = new Guna2TextBox();
            lblTotalQuantity = new Label();
            nudTotalQuantity = new Guna2NumericUpDown();
            btnCancel = new Guna2Button();
            btnSave = new Guna2Button();
            pnlHeader.SuspendLayout();
            ((ISupportInitialize)nudTotalQuantity).BeginInit();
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
            pnlHeader.Size = new Size(464, 84);
            pnlHeader.TabIndex = 4;
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Arial", 20.25F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblTitle.Location = new Point(28, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(208, 34);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add Equipment";
            // 
            // lblSubtitle
            // 
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Arial", 9.75F);
            lblSubtitle.ForeColor = Color.FromArgb(18, 52, 86);
            lblSubtitle.Location = new Point(28, 53);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(229, 18);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Enter the details of the new equipment.";
            // 
            // lblEquipmentName
            // 
            lblEquipmentName.AutoSize = true;
            lblEquipmentName.Font = new Font("Arial", 9.75F);
            lblEquipmentName.ForeColor = Color.FromArgb(18, 52, 86);
            lblEquipmentName.Location = new Point(28, 103);
            lblEquipmentName.Name = "lblEquipmentName";
            lblEquipmentName.Size = new Size(107, 16);
            lblEquipmentName.TabIndex = 0;
            lblEquipmentName.Text = "Equipment Name";
            // 
            // txtEquipmentName
            // 
            txtEquipmentName.AccessibleName = "Equipment Name";
            txtEquipmentName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEquipmentName.BorderColor = Color.Black;
            txtEquipmentName.BorderRadius = 5;
            txtEquipmentName.CustomizableEdges = customizableEdges1;
            txtEquipmentName.DefaultText = "";
            txtEquipmentName.FocusedState.BorderColor = Color.FromArgb(18, 52, 86);
            txtEquipmentName.Font = new Font("Arial", 10F);
            txtEquipmentName.ForeColor = Color.FromArgb(18, 52, 86);
            txtEquipmentName.Location = new Point(28, 127);
            txtEquipmentName.Name = "txtEquipmentName";
            txtEquipmentName.PlaceholderText = "";
            txtEquipmentName.SelectedText = "";
            txtEquipmentName.ShadowDecoration.CustomizableEdges = customizableEdges2;
            txtEquipmentName.Size = new Size(408, 40);
            txtEquipmentName.TabIndex = 0;
            // 
            // lblTotalQuantity
            // 
            lblTotalQuantity.AutoSize = true;
            lblTotalQuantity.Font = new Font("Arial", 9.75F);
            lblTotalQuantity.ForeColor = Color.FromArgb(18, 52, 86);
            lblTotalQuantity.Location = new Point(28, 190);
            lblTotalQuantity.Name = "lblTotalQuantity";
            lblTotalQuantity.Size = new Size(87, 16);
            lblTotalQuantity.TabIndex = 1;
            lblTotalQuantity.Text = "Total Quantity";
            // 
            // nudTotalQuantity
            // 
            nudTotalQuantity.AccessibleName = "Total Quantity";
            nudTotalQuantity.BackColor = Color.Transparent;
            nudTotalQuantity.BorderColor = Color.Black;
            nudTotalQuantity.BorderRadius = 5;
            nudTotalQuantity.CustomizableEdges = customizableEdges3;
            nudTotalQuantity.Font = new Font("Arial", 10F);
            nudTotalQuantity.ForeColor = Color.FromArgb(18, 52, 86);
            nudTotalQuantity.Location = new Point(28, 214);
            nudTotalQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudTotalQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudTotalQuantity.Name = "nudTotalQuantity";
            nudTotalQuantity.ShadowDecoration.CustomizableEdges = customizableEdges4;
            nudTotalQuantity.Size = new Size(160, 40);
            nudTotalQuantity.TabIndex = 1;
            nudTotalQuantity.UpDownButtonFillColor = Color.FromArgb(18, 52, 86);
            nudTotalQuantity.UpDownButtonForeColor = Color.White;
            nudTotalQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BorderColor = Color.FromArgb(18, 52, 86);
            btnCancel.BorderRadius = 5;
            btnCancel.BorderThickness = 1;
            btnCancel.CustomizableEdges = customizableEdges5;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FillColor = Color.White;
            btnCancel.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnCancel.ForeColor = Color.FromArgb(18, 52, 86);
            btnCancel.Location = new Point(165, 280);
            btnCancel.Name = "btnCancel";
            btnCancel.ShadowDecoration.CustomizableEdges = customizableEdges6;
            btnCancel.Size = new Size(105, 42);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BorderRadius = 5;
            btnSave.CustomizableEdges = customizableEdges7;
            btnSave.FillColor = Color.FromArgb(18, 52, 86);
            btnSave.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(282, 280);
            btnSave.Name = "btnSave";
            btnSave.ShadowDecoration.CustomizableEdges = customizableEdges8;
            btnSave.Size = new Size(154, 42);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save Equipment";
            btnSave.Click += btnSave_Click;
            // 
            // AddEquipmentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(464, 341);
            Controls.Add(lblEquipmentName);
            Controls.Add(txtEquipmentName);
            Controls.Add(lblTotalQuantity);
            Controls.Add(nudTotalQuantity);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AddEquipmentForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add Equipment";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((ISupportInitialize)nudTotalQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
            // 
        }

        private Panel pnlHeader;
        private Guna2HtmlLabel lblTitle;
        private Guna2HtmlLabel lblSubtitle;
        private Label lblEquipmentName;
        private Guna2TextBox txtEquipmentName;
        private Label lblTotalQuantity;
        private Guna2NumericUpDown nudTotalQuantity;
        private Guna2Button btnCancel;
        private Guna2Button btnSave;
    }
}
