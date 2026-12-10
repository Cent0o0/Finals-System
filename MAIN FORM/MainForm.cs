using Barangay_E_Service_System.DATA;
using Barangay_E_Service_System.USERCONTROLS.Admin;
using Barangay_E_Service_System.USERCONTROLS.Resident;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Barangay_E_Service_System //TEST GITHUB //test2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            UpdateMinimumSize();
            ShowResidentLoginControl();
        }

        protected override void OnDpiChanged(DpiChangedEventArgs e)
        {
            base.OnDpiChanged(e);
            UpdateMinimumSize();
        }

        private void UpdateMinimumSize()
        {
            Rectangle workArea = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(Math.Min(LogicalToDeviceUnits(740), workArea.Width),
                Math.Min(LogicalToDeviceUnits(460), workArea.Height));
        }
        public void ShowResidentLogin()
        {
            ShowResidentLoginControl();
        }
        public void ShowResidentLoginControl()
        {
            pnlContent.Controls.Clear();

            ResidentLoginControl login = new ResidentLoginControl();
            login.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(login);
        }
        public void ShowResidentDashboardControl()
        {
            if (UserSession.Role != UserRole.Resident || !UserSession.ResidentID.HasValue)
            {
                MessageBox.Show("Unauthorized access. Please log in as a Resident.");
                UserSession.ClearSession();
                ShowResidentLoginControl();
                return;
            }

            pnlContent.Controls.Clear();

            ResidentDashboardControl residentDashboard = new ResidentDashboardControl(
                UserSession.ResidentID.Value.ToString(),
                UserSession.FullName,
                UserSession.Email
            );

            residentDashboard.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(residentDashboard);
            WindowState = FormWindowState.Maximized;
        }
        public void ShowResidentRegisterControl()
        {
            pnlContent.Controls.Clear();

            ResidentRegisterControl residentRegister = new ResidentRegisterControl();
            residentRegister.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(residentRegister);
        }

        public void ShowResidentForgotPasswordControl()
        {
            pnlContent.Controls.Clear();

            USERCONTROLS.Resident.ForgotPasswordControl forgotPasswordControl = new USERCONTROLS.Resident.ForgotPasswordControl();
            forgotPasswordControl.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(forgotPasswordControl);
        }

        public void ShowResidentChangePasswordControl(string residentID)
        {
            pnlContent.Controls.Clear();

            USERCONTROLS.Resident.ChangePasswordControl changePasswordControl = new USERCONTROLS.Resident.ChangePasswordControl(residentID);
            changePasswordControl.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(changePasswordControl);
        }
        public void ShowControl(UserControl control)
        {
            pnlContent.Controls.Clear();
            control.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(control);
        }

        public void ShowResidentDashboardContent(UserControl control)
        {
            if (pnlContent.Controls.Count > 0 && pnlContent.Controls[0] is ResidentDashboardControl residentDashboard)
            {
                residentDashboard.ShowDashboardControl(control);
            }
            else
            {
                ShowControl(control);
            }
        }
        public void ShowAdminDashboardControl()
        {
            if (!UserSession.IsAuthenticated || UserSession.Role != UserRole.Admin)
            {
                MessageBox.Show("Unauthorized access. Please log in as an Admin.");
                UserSession.ClearSession();
                ShowResidentLoginControl();
                return;
            }

            pnlContent.Controls.Clear();

            AdminDashboardControl adminDashboard = new AdminDashboardControl();
            adminDashboard.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(adminDashboard);
            WindowState = FormWindowState.Maximized;
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}

