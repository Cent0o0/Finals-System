using System;
using System.Windows.Forms;
using Barangay_E_Service_System.USERCONTROLS.Resident.CertificateRequests;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentCertificateControl : UserControl
    {
        private string residentID;
        public ResidentCertificateControl(string resident)
        {
            InitializeComponent();
            ConfigureLayout();
            this.residentID = resident;
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new ResidentHomeContentControl(residentID));
            }
        }

        private void btnRequestClearance_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return;
            }

            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new BarangayClearanceControl(validResidentID));
            }
        }

        private void btnRequestResidency_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return;
            }

            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new CertificateOfResidencyControl(validResidentID));
            }
        }

        private void btnRequestIndigency_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return;
            }

            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new CertificateOfIndigencyControl(validResidentID));
            }
        }

        private void btnRequestGoodMoral_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return;
            }

            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateOfGoodMoralCharacterControl(
                        validResidentID));
            }
        }

        private void btnRequestBusiness_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return;
            }

            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(new CertificateForBusinessControl(validResidentID));
            }
        }

        private void btnRequestFirstTimeJobSeeker_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(residentID, out int validResidentID) || validResidentID <= 0)
            {
                MessageBox.Show("Please sign in again before submitting a request.");
                return;
            }

            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateOfFirstTimeJobSeekerControl(
                        validResidentID));
            }
        }

        private void pnlFirstTimeJobSeeker_Paint(object sender, PaintEventArgs e)
        {
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.AddCardGallery(this, pnlWelcome, pnlBarangayClearance, pnlResidency,
                pnlIndigency, pnlGoodMoral, pnlBusinessCertificate, pnlFirstTimeJobSeeker);
        }
    }
}
