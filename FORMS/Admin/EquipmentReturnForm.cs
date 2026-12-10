using System;
using System.Data;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class EquipmentReturnForm : ResponsiveDialog
    {
        internal const int MaxRemarksLength = 500;

        internal DataTable ReturnItems { get; } = new DataTable();

        public EquipmentReturnForm()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        internal EquipmentReturnForm(string referenceID, DataTable borrowedItems) : this()
        {
            lblReferenceID.Text = "Reference ID: " + referenceID;
            ReturnItems = borrowedItems;

            foreach (DataRow item in borrowedItems.Rows)
            {
                if (item["Quantity"] is not int borrowed || borrowed <= 0)
                {
                    dgvReturnItems.Rows.Clear();
                    btnConfirm.Enabled = false;
                    lblReferenceID.Text = "Invalid borrowed quantity for request " + referenceID + ".";
                    return;
                }
                int index = dgvReturnItems.Rows.Add(item["EquipmentName"], borrowed, 0, borrowed, "");
                DataGridViewRow row = dgvReturnItems.Rows[index];
                row.Tag = item;
                row.Cells[colDamageRemarks.Index].ReadOnly = true;
            }

            btnConfirm.Enabled = dgvReturnItems.Rows.Count > 0;
        }

        private static bool TryGetDamagedQuantity(DataGridViewRow row, out int damaged)
        {
            damaged = 0;
            return row.Cells["colBorrowedQuantity"].Value is int borrowed &&
                int.TryParse(Convert.ToString(row.Cells["colDamagedQuantity"].Value)?.Trim(),
                    System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out damaged)
                && damaged >= 0 && damaged <= borrowed;
        }

        private void dgvReturnItems_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvReturnItems.Rows.Count || e.ColumnIndex != colDamagedQuantity.Index)
            {
                return;
            }

            DataGridViewRow row = dgvReturnItems.Rows[e.RowIndex];
            if (row.Tag is not DataRow item)
            {
                return;
            }

            bool valid = TryGetDamagedQuantity(row, out int damaged);
            row.Cells[colGoodQuantity.Index].Value = valid ? (int)item["Quantity"] - damaged : null;
            row.Cells[colDamagedQuantity.Index].ErrorText = valid ? "" : "Enter a whole number from zero to the borrowed quantity.";
            row.Cells[colDamageRemarks.Index].ReadOnly = !valid || damaged == 0;
        }

        private void btnConfirm_Click(object? sender, EventArgs e)
        {
            if (!btnConfirm.Enabled || dgvReturnItems.Rows.Count == 0 || !dgvReturnItems.EndEdit())
            {
                return;
            }

            foreach (DataGridViewRow row in dgvReturnItems.Rows)
            {
                if (row.Tag is not DataRow item)
                {
                    MessageBox.Show(this, "A borrowed item could not be loaded. Reopen the return and try again.");
                    return;
                }
                string name = Convert.ToString(item["EquipmentName"]) ?? "";

                if (!TryGetDamagedQuantity(row, out int damaged))
                {
                    MessageBox.Show(this, "Enter a valid damaged quantity for " + name + ".");
                    dgvReturnItems.CurrentCell = row.Cells[colDamagedQuantity.Index];
                    return;
                }

                string remarks = Convert.ToString(row.Cells[colDamageRemarks.Index].Value)?.Trim() ?? "";
                if (damaged > 0 && (remarks.Length == 0 || remarks.Length > MaxRemarksLength))
                {
                    MessageBox.Show(this, "Enter damage remarks of up to " + MaxRemarksLength + " characters for " + name + ".");
                    dgvReturnItems.CurrentCell = row.Cells[colDamageRemarks.Index];
                    return;
                }

                item["DamagedQuantity"] = damaged;
                item["DamageRemarks"] = damaged > 0 ? remarks : DBNull.Value;
            }

            btnConfirm.Enabled = false;
            DialogResult = DialogResult.OK;
            Close();
        }
        private void ConfigureLayout()
        {
            ConfigureDialog(610, 370);
        }
    }
}
