using System.Drawing;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    partial class ManageDamagedEquipmentForm
    {
        private Label lblEquipment;
        private Label lblDamagedStock;
        private Guna2NumericUpDown nudQuantity;

        private void InitializeComponent()
        {
            Panel header = new Panel();
            Label title = new Label();
            lblEquipment = new Label();
            lblDamagedStock = new Label();
            Label lblQuantity = new Label();
            nudQuantity = new Guna2NumericUpDown();
            Guna2Button btnCancel = new Guna2Button();
            Guna2Button btnRepair = new Guna2Button();
            Guna2Button btnRemove = new Guna2Button();

            SuspendLayout();

            header.BackColor = Color.FromArgb(234, 245, 245);
            header.Dock = DockStyle.Top;
            header.Height = 94;

            title.AutoSize = true;
            title.Font = new Font("Arial Rounded MT Bold", 20.25F);
            title.ForeColor = Color.FromArgb(18, 52, 86);
            title.Location = new Point(28, 14);
            title.Text = "Manage Damaged Equipment";

            lblEquipment.AutoEllipsis = true;
            lblEquipment.ForeColor = Color.FromArgb(18, 52, 86);
            lblEquipment.Location = new Point(28, 60);
            lblEquipment.Size = new Size(477, 22);
            header.Controls.Add(title);
            header.Controls.Add(lblEquipment);

            lblDamagedStock.AutoSize = true;
            lblDamagedStock.ForeColor = Color.FromArgb(18, 52, 86);
            lblDamagedStock.Location = new Point(28, 112);

            lblQuantity.AutoSize = true;
            lblQuantity.ForeColor = Color.FromArgb(18, 52, 86);
            lblQuantity.Location = new Point(28, 148);
            lblQuantity.Text = "Quantity to process";

            nudQuantity.AccessibleName = "Quantity to process";
            nudQuantity.BackColor = Color.Transparent;
            nudQuantity.BorderRadius = 5;
            nudQuantity.BorderColor = Color.Black;
            nudQuantity.UpDownButtonFillColor = Color.FromArgb(18, 52, 86);
            nudQuantity.UpDownButtonForeColor = Color.White;
            nudQuantity.Font = new Font("Arial Rounded MT Bold", 10F);
            nudQuantity.ForeColor = Color.FromArgb(18, 52, 86);
            nudQuantity.Location = new Point(28, 172);
            nudQuantity.Maximum = int.MaxValue;
            nudQuantity.Minimum = 1;
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(165, 40);
            nudQuantity.TabIndex = 0;
            nudQuantity.Value = 1;

            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCancel.BorderColor = Color.FromArgb(18, 52, 86);
            btnCancel.BorderRadius = 5;
            btnCancel.BorderThickness = 1;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FillColor = Color.White;
            btnCancel.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnCancel.ForeColor = Color.FromArgb(18, 52, 86);
            btnCancel.Location = new Point(28, 240);
            btnCancel.Size = new Size(90, 42);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";

            btnRepair.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRepair.BorderRadius = 5;
            btnRepair.FillColor = Color.FromArgb(18, 52, 86);
            btnRepair.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnRepair.ForeColor = Color.White;
            btnRepair.Location = new Point(148, 240);
            btnRepair.Size = new Size(160, 42);
            btnRepair.TabIndex = 2;
            btnRepair.Text = "Mark Repaired";
            btnRepair.Click += btnRepair_Click;

            btnRemove.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnRemove.BorderRadius = 5;
            btnRemove.FillColor = Color.FromArgb(198, 40, 40);
            btnRemove.Font = new Font("Arial Rounded MT Bold", 9.75F);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(320, 240);
            btnRemove.Size = new Size(185, 42);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Remove Permanently";
            btnRemove.Click += btnRemove_Click;

            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(533, 308);
            Font = new Font("Arial Rounded MT Bold", 9.75F);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageDamagedEquipmentForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Manage Damaged Equipment";

            Controls.Add(btnRemove);
            Controls.Add(btnRepair);
            Controls.Add(btnCancel);
            Controls.Add(nudQuantity);
            Controls.Add(lblQuantity);
            Controls.Add(lblDamagedStock);
            Controls.Add(header);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
