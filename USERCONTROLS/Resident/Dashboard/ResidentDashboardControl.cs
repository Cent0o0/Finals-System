using Barangay_E_Service_System.DATA;
using Barangay_E_Service_System.USERCONTROLS.Resident.TrackReq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Barangay_E_Service_System.USERCONTROLS.Resident
{
    public partial class ResidentDashboardControl : UserControl
    {
        private readonly string residentID = string.Empty;

        public ResidentDashboardControl()
        {
            InitializeComponent();
            ConfigureLayout();
        }

        public ResidentDashboardControl(string residentID, string fullName, string email) : this()
        {
            this.residentID = residentID;
            ShowDashboardContent();
            lblResidentName.Text = fullName;
            lblResidentEmail.Text = email;
        }
        private bool CanNavigate()
        {
            try
            {
                using var connection = DatabaseConnection.GetConnection();
                connection.Open();
                return UserSession.CheckActiveResident(this, connection, Convert.ToInt32(residentID));
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                MessageBox.Show("Unable to verify your account. Please try again.");
                return false;
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            if (!CanNavigate())
                return;

            pnlDashboardContent.Controls.Clear();
            ResidentHomeContentControl homepage = new ResidentHomeContentControl(residentID);

            homepage.Dock = DockStyle.Fill;
            pnlDashboardContent.Controls.Add(homepage);
        }

        private void btnCertificate_Click(object sender, EventArgs e)
        {
            if (!CanNavigate())
                return;

            ShowDashboardControl(new ResidentCertificateControl(residentID));
        }

        private void ShowDashboardContent()
        {
            pnlDashboardContent.Controls.Clear();
            ResidentHomeContentControl homeP = new ResidentHomeContentControl(residentID);

            homeP.Dock = DockStyle.Fill;
            pnlDashboardContent.Controls.Add(homeP);
        }

        public void ShowDashboardControl(UserControl control)
        {
            pnlDashboardContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlDashboardContent.Controls.Add(control);
        }

        public void UpdateResidentInformation(string fullName, string email)
        {
            lblResidentName.Text = fullName;
            lblResidentEmail.Text = email;
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            if (!CanNavigate())
                return;

            ShowProfileControl();
        }

        public void ShowProfileControl()
        {
            ResidentProfileControl profilePage = new ResidentProfileControl(residentID, this);
            ShowDashboardControl(profilePage);
        }

        public void ShowEditProfileControl()
        {
            ResidentEditProfileControl editProfilePage = new ResidentEditProfileControl(residentID, this);
            ShowDashboardControl(editProfilePage);
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            if (!CanNavigate())
                return;

            ShowDashboardControl(new ResidentReservationControl(residentID));
        }

        private void btnComplaints_Click(object sender, EventArgs e)
        {
            if (!CanNavigate())
                return;

            ShowDashboardControl(new ResidentComplaintControl(residentID));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                UserSession.ClearSession();

                MainForm main = (MainForm)this.FindForm();
                main.ShowResidentLoginControl();
            }
        }
        private void ShowTrackRequestControl(TrackRequestControl trackRequestControl)
        {
            pnlDashboardContent.Controls.Clear();

            trackRequestControl.Dock = DockStyle.Fill;
            pnlDashboardContent.Controls.Add(trackRequestControl);
        }

        private void btnTrackRequest_Click(object sender, EventArgs e)
        {
            if (!CanNavigate())
                return;

            TrackRequestControl trackRequestControl = new TrackRequestControl(residentID);
            ShowTrackRequestControl(trackRequestControl);
        }
        private void ConfigureLayout()
        {
            ResponsiveLayout.ConfigureSidebar(pnlSidebar, guna2HtmlLabel2, 580);
        }
    }
}
