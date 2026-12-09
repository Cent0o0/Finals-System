using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class ManageDamagedEquipmentForm : Form
    {
        internal int Quantity => (int)nudQuantity.Value;
        internal bool IsRepair { get; private set; }

        public ManageDamagedEquipmentForm()
        {
            InitializeComponent();
        }

        internal ManageDamagedEquipmentForm(string equipmentName, int damagedQuantity) : this()
        {
            lblEquipment.Text = equipmentName;
            lblDamagedStock.Text = "Damaged units on hand: " + damagedQuantity;
            nudQuantity.Maximum = damagedQuantity;
        }

        private void btnRepair_Click(object? sender, EventArgs e)
        {
            ConfirmAction(true);
        }

        private void btnRemove_Click(object? sender, EventArgs e)
        {
            ConfirmAction(false);
        }

        private void ConfirmAction(bool repair)
        {
            string message = repair
                ? "Mark " + Quantity + " unit(s) of " + lblEquipment.Text +
                    " as repaired and return them to available stock?"
                : "Permanently remove " + Quantity + " damaged unit(s) of " + lblEquipment.Text + " from inventory?";

            if (MessageBox.Show(this, message, repair ? "Confirm Repair" : "Confirm Permanent Removal",
                MessageBoxButtons.YesNo, repair ? MessageBoxIcon.Question : MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            IsRepair = repair;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
