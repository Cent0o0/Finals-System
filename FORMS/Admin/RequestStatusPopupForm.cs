using Barangay_E_Service_System.DATA;
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System.FORMS
{
    public partial class RequestStatusPopupForm : ResponsiveDialog
    {
        public RequestStatusPopupForm()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        public RequestStatusPopupForm(
            string referenceID,
            string requestType,
            string status,
            string rejectionReason = "") : this()
        {
            lblReferenceID.Text = "Reference ID: " + referenceID;
            lblStatus.Text = "Status: " + status;

            lblTitle.Text = "Request " + status;

            lblMessage.Text = "Your " + requestType + " request is now " + status + ".";

            picStatusIcon.Image = SystemIcons.Information.ToBitmap();

            // CERTIFICATE REQUEST
            if (referenceID.StartsWith("CRT-"))
            {
                if (status == "Ready for Pickup")
                {
                    lblTitle.Text = "Certificate Ready for Pickup";

                    lblMessage.Text =
                        "Your " + requestType +
                        " is ready for pickup. Please visit the barangay office to claim your certificate.";
                }
                else if (status == "Released")
                {
                    lblTitle.Text = "Certificate Released";

                    lblMessage.Text = "Your " + requestType + " has been recorded as released.";
                }
            }

            // EQUIPMENT RESERVATION
            else if (referenceID.StartsWith("RSV-"))
            {
                if (status == "Approved")
                {
                    lblTitle.Text = "Reservation Approved";

                    lblMessage.Text =
                        "Your equipment reservation has been approved. " +
                        "Please visit the barangay office on your " +
                        "reserved borrowing date.";
                }
                else if (status == "Borrowed")
                {
                    lblTitle.Text = "Equipment Released";

                    lblMessage.Text =
                        "Your reserved equipment has been released. " +
                        "Please return it on the scheduled return date.";
                }
                else if (status == "Returned")
                {
                    lblTitle.Text = "Equipment Returned";

                    lblMessage.Text = "Your borrowed equipment has been " + "successfully recorded as returned.";
                }
            }

            // COMPLAINT
            else if (referenceID.StartsWith("CMP-"))
            {
                if (status == "In Progress")
                {
                    lblTitle.Text = "Complaint In Progress";

                    lblMessage.Text = "Your submitted complaint is now being " + "processed by the barangay office.";
                }
                else if (status == "Resolved")
                {
                    lblTitle.Text = "Complaint Resolved";

                    lblMessage.Text = "Your complaint has been marked as resolved " + "by the barangay office.";
                }
            }

            // REJECTED REQUESTS
            if (status == "Rejected")
            {
                lblTitle.Text = "Request Rejected";

                if (string.IsNullOrWhiteSpace(rejectionReason))
                {
                    rejectionReason = "No reason was provided.";
                }

                lblMessage.Text = "Your " + requestType + " request has been rejected.\n\nReason: " + rejectionReason;

                picStatusIcon.Image.Dispose();
                picStatusIcon.Image = SystemIcons.Warning.ToBitmap();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (picStatusIcon.Image != null)
            {
                picStatusIcon.Image.Dispose();
                picStatusIcon.Image = null;
            }

            base.OnFormClosed(e);
        }
        private void ConfigureLayout()
        {
            ConfigureDialog(425, 330);
            pnlMessage.Anchor |= AnchorStyles.Bottom;
            lblReferenceID.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            void WrapMessage()
            {
                int width = Math.Max(1, pnlMessage.Width - 2 * lblMessage.Left
                    - SystemInformation.GetVerticalScrollBarWidthForDpi(DeviceDpi));
                lblMessage.MinimumSize = new Size(width, 0);
                lblMessage.MaximumSize = new Size(width, 0);
            }
            pnlMessage.ClientSizeChanged += (_, _) => WrapMessage();
            WrapMessage();
        }
    }
}
