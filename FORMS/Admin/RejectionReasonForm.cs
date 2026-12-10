using System;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS.Admin
{
    public partial class RejectionReasonForm : ResponsiveDialog
    {
        internal const int MaxReasonLength = 500;

        private string reasonType = "rejection";
        internal string Reason { get; private set; } = "";
        public string RejectionReason => Reason;

        public RejectionReasonForm()
        {
            InitializeComponent();
            ConfigureLayout();

            txtRejectionReason.TextChanged += txtRejectionReason_TextChanged;
            btnConfirmReject.Click += btnConfirmReject_Click;
            btnConfirmReject.DialogResult = DialogResult.None;
        }

        public RejectionReasonForm(string referenceID) : this()
        {
            lblReferenceID.Text = "Reference ID: " + referenceID;
        }

        internal static RejectionReasonForm ForCancellation(string referenceID)
        {
            RejectionReasonForm form = new RejectionReasonForm(referenceID);
            form.reasonType = "cancellation";
            form.Text = "Confirm Cancellation";
            form.lblTitle.Text = "Confirm Cancellation";
            form.lblInstructions.Text = "Provide a reason to cancel this request.";
            form.txtRejectionReason.AccessibleName = "Cancellation reason";
            form.btnCancel.Text = "Go Back";
            form.btnConfirmReject.Text = "Cancel Request";
            return form;
        }

        private void txtRejectionReason_TextChanged(object? sender, EventArgs e)
        {
            lblCharacterCount.Text = txtRejectionReason.Text.Length + "/" + MaxReasonLength + " characters";
        }

        private void btnConfirmReject_Click(object? sender, EventArgs e)
        {
            string reason = txtRejectionReason.Text.Trim();

            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show(
                    "Please provide a " + reasonType + " reason.",
                    "Required Field",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtRejectionReason.Focus();
                return;
            }

            if (reason.Length > MaxReasonLength)
            {
                MessageBox.Show("The " + reasonType + " reason cannot exceed " + MaxReasonLength + " characters.");
                return;
            }

            Reason = reason;
            DialogResult = DialogResult.OK;
            Close();
        }
        private void ConfigureLayout()
        {
            ConfigureDialog(465, 280);
        }
    }
}
