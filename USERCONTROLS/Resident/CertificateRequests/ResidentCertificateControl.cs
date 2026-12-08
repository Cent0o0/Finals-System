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
            this.residentID = resident;
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new ResidentHomeContentControl(residentID));
            }
        }

        private void btnRequestClearance_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new BarangayClearanceControl(Convert.ToInt32(residentID)));
            }
        }

        private void btnRequestResidency_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateOfResidencyControl(Convert.ToInt32(residentID)));
            }
        }

        private void btnRequestIndigency_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateOfIndigencyControl(Convert.ToInt32(residentID)));
            }
        }

        private void btnRequestGoodMoral_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateOfGoodMoralCharacterControl(
                        Convert.ToInt32(residentID)));
            }
        }

        private void btnRequestBusiness_Click(object sender, EventArgs e)
        {
            MainForm mainForm = FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateForBusinessControl(
                        Convert.ToInt32(residentID)));
            }
        }

        private void btnRequestFirstTimeJobSeeker_Click(object sender, EventArgs e)
        {
            MainForm mainForm = this.FindForm() as MainForm;

            if (mainForm != null)
            {
                mainForm.ShowResidentDashboardContent(
                    new CertificateOfFirstTimeJobSeekerControl(
                        Convert.ToInt32(residentID)));
            }
        }

        private void pnlFirstTimeJobSeeker_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
