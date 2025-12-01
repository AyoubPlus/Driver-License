using Driver_License.fGlobal;
using DriverLicence.fApplication.fApplicationTypes;
using DriverLicence.fApplication.fDetainedLicense;
using DriverLicence.fApplication.fInterDrivingApp;
using DriverLicence.fApplication.fLocalDrivingApp;
using DriverLicence.fApplication.fRenewLocalDriverLicense;
using DriverLicence.fApplication.fReplaceForLostOrDamage;
using DriverLicence.fDriver;
using DriverLicence.fLicense.fDetainedLicense;
using DriverLicence.fLogin;
using DriverLicence.fPerson;
using DriverLicence.fTest.fTestTypes;
using DriverLicence.fUser;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence
{
    public partial class frmMain : Form
    {
        frmLogin _Login;
        public frmMain(frmLogin login)
        {
            InitializeComponent();
            _Login = login;
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Maximized;
            //IsMdiContainer = true;
            BackColor = Color.Black;
        }
        private void peoplesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmPersonsList();
            frm.ShowDialog();
        }
        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUserList();
            frm.ShowDialog();
        }
        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmUserDetails(clsGlobal.CurrentUser.UserId);
            frm.ShowDialog();
        }
        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmChangePassword();
            frm.ShowDialog();
        }
        private void manageApplicationsTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmApplicationTypesList();
            frm.ShowDialog();
        }
        private void LocalDrivingApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmLocalDrivingAppList();
            frm.ShowDialog();
        }
        private void newLocalDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditLDLApp();
            frm.ShowDialog();
        }
        private void internationalDrivingAppliactionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmInterDrivingAppList();
            frm.ShowDialog();
        }
        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmRenewLocalDriverLicense();
            frm.ShowDialog();
        }
        private void replacementForLostOrDamageLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmReplaceDriverLicense();
            frm.ShowDialog();
        }
        private void relaseForToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }
        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDetainedLicense();
            frm.ShowDialog();
        }
        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
        }
        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmTestTypesList();
            frm.ShowDialog();
        }
        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDriversList();
            frm.ShowDialog();
        }
        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmLocalDrivingAppList();
            frm.ShowDialog();
        }
        private void manageDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmDetainedLicenseList();
            frm.ShowDialog();
        }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            Close();
            _Login.Show();
        }
    }
}
