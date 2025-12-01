using DriverLicence.fLicense;
using DriverLicence.fLicense.fLocalLicense;
using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;
using static Driver_License.fGlobal.clsUtil;

namespace DriverLicence.fApplication.fDetainedLicense
{
    public partial class frmReleaseDetainedLicense : Form
    {
        clsDetainedLicense _DetainedLicense;
        void _Reset()
        {
            lblApplicationID.Text = "[N/A]";
            lblDetainDate.Text = "?????";
            lblDetainID.Text = "[N/A]";
            lblFineFees.Text = "$$$";
            lblLicenseID.Text = "[N/A]";
            lblTotalFees.Text = "$$$";
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
        }
        void _HandleLicense(bool isFound)
        {
            if (!isFound)
            {
                _Reset();
                btnRelease.Enabled = false;
                MessageBox.Show("there is No License Found");
                return;
            }
            clsLicense license = ctrDriverLicenseCardWithFilter1.License;

            llShowLicenseHistory.Enabled = true;
            llShowLicenseInfo.Enabled = true;
            
            if (!license.IsActive)
            {
                MessageBox.Show("this License Is Not Active");
                return;
            }
            _DetainedLicense = clsDetainedLicense.FindByLicenseID(license.LicenseID);
            
            if (!_DetainedLicense.IsReleased)
            {
                MessageBox.Show("this License Is Not Detained");
                return;
            }

            lblDetainDate.Text = _DetainedLicense.DetainDate.ToShortDateString();
            lblDetainID.Text = _DetainedLicense.DetainID.ToString();
            lblFineFees.Text = _DetainedLicense.FineFees.ToString();
            lblLicenseID.Text = _DetainedLicense.LicenseID.ToString();
            lblTotalFees.Text = (_DetainedLicense.FineFees + clsApplicationType.GetFees
                (enAppType.ReleaseDetainedDLicense)).ToString();

            btnRelease.Enabled = true;
        }
        public frmReleaseDetainedLicense()
        {
            InitializeComponent();
            ctrDriverLicenseCardWithFilter1.OnLicenseFind += _HandleLicense;
        }
        public frmReleaseDetainedLicense(int licenseID)
        {
            InitializeComponent();
            ctrDriverLicenseCardWithFilter1.EnableFilter = false;
            ctrDriverLicenseCardWithFilter1.LoadLicenseInfo(licenseID);
            _HandleLicense(true);

            if(!btnRelease.Enabled)
            {
                Close();
            }
        }
        private void frmReleaseDetainedLicense_Load(object sender, EventArgs e)
        {
            _Reset();
            lblApplicationFees.Text = clsApplicationType.
                GetFees(enAppType.ReleaseDetainedDLicense).ToString();
            lblCreatedByUser.Text = CurrentUser.Username;
            btnRelease.Enabled = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnRelease_Click(object sender, EventArgs e)
        {
            clsApplication application = new clsApplication();

            application.Status = clsApplication.enStatus.Complet;
            application.ApplicantPersonID = _DetainedLicense.LicenseInfo.DriverInfo.PersonID;
            application.CreatedByUserID = CurrentUser.UserId;
            application.Fees = clsApplicationType.GetFees(enAppType.ReleaseDetainedDLicense);
            application.Type = enAppType.ReleaseDetainedDLicense;
            application.Date = DateTime.Now;
            application.LastStatusDate = DateTime.Now;

            if (!application.Save())
            {
                MessageBox.Show("Saved Data failed");
                return;
            }

            if(ShowResult(_DetainedLicense.Release()))
            {
                btnRelease.Enabled = false;
                lblApplicationID.Text = _DetainedLicense.ReleaseApplicationID.ToString();
            }
        }
        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseDetails(_DetainedLicense.LicenseID);
            frm.ShowDialog();
        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmPersonLicensesHistory(_DetainedLicense.LicenseInfo.
                DriverInfo.PersonID);
            frm.ShowDialog();
        }

    }
}
