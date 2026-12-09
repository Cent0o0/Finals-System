using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class RejectionReasonForm : Form
    {
        public string RejectionReason { get; private set; } = "";

        public RejectionReasonForm()
        {
            InitializeComponent();

            txtRejectionReason.TextChanged += txtRejectionReason_TextChanged;
            btnConfirmReject.Click += btnConfirmReject_Click;
            btnConfirmReject.DialogResult = DialogResult.None;
        }

        public RejectionReasonForm(string referenceID) : this()
        {
            lblReferenceID.Text = "Reference ID: " + referenceID;
        }

        private void txtRejectionReason_TextChanged(object sender, EventArgs e)
        {
            lblCharacterCount.Text = txtRejectionReason.Text.Length + "/500 characters";
        }

        private void btnConfirmReject_Click(object sender, EventArgs e)
        {
            string reason = txtRejectionReason.Text.Trim();

            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show(
                    "Please provide a rejection reason.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtRejectionReason.Focus();
                return;
            }

            if (reason.Length > 500)
            {
                MessageBox.Show("The rejection reason cannot exceed 500 characters.");
                return;
            }

            RejectionReason = reason;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
