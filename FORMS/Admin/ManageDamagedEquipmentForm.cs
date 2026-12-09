using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class ManageDamagedEquipmentForm : Form
    {
        internal int Quantity { get; private set; }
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
            if (!int.TryParse(nudQuantity.Text, System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out int quantity) ||
                quantity < nudQuantity.Minimum || quantity > nudQuantity.Maximum)
            {
                MessageBox.Show(this, "Enter a valid whole number of damaged units.");
                return;
            }

            string message = repair
                ? "Mark " + quantity + " unit(s) of " + lblEquipment.Text +
                    " as repaired and return them to available stock?"
                : "Permanently remove " + quantity + " damaged unit(s) of " + lblEquipment.Text + " from inventory?";

            if (MessageBox.Show(this, message, repair ? "Confirm Repair" : "Confirm Permanent Removal",
                MessageBoxButtons.YesNo, repair ? MessageBoxIcon.Question : MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            Quantity = quantity;
            IsRepair = repair;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
