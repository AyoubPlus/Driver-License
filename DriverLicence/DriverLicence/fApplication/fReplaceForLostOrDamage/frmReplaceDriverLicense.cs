using LicenseBusiness;
using System;
using System.Windows.Forms;
using static LicenseBusiness.clsApplication;
using static Driver_License.fGlobal.clsGlobal;
using static Driver_License.fGlobal.clsUtil;
using DriverLicence.fLicense;
using DriverLicence.fLicense.fLocalLicense;

namespace DriverLicence.fApplication.fReplaceForLostOrDamage
{
    public partial class frmReplaceDriverLicense : Form
    {
        clsLicense _License;
        enAppType _AppType;
        void _HandleLocalLicense(bool isFound)
        {
            llShowLicenseHistory.Enabled = isFound;

            if (!isFound)
            {
                btnReplace.Enabled = false;
                lblOldLicenseID.Text = "[N/A]";
                MessageBox.Show("there is No License Found");
                return;
            }

            _License = ctrDriverLicenseCardWithFilter1.License;
            lblOldLicenseID.Text = _License.LicenseID.ToString();

            if (!_License.IsActive)
            {
                MessageBox.Show("this License Is Not Active");
                return;
            }

            btnReplace.Enabled = true;
        }
        public frmReplaceDriverLicense()
        {
            InitializeComponent();
            ctrDriverLicenseCardWithFilter1.OnLicenseFind += _HandleLocalLicense;
        }
        private void ctrDriverLicenseCardWithFilter1_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblApplicationID.Text = "[N/A]";
            lblCreatedByUser.Text = CurrentUser.Username;
            lblOldLicenseID.Text = "[N/A]";
            lblRreplacedLicenseID.Text = "[N/A]";

            rbDamagedLicense.Checked = true;


            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            btnReplace.Enabled = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnReplace_Click(object sender, EventArgs e)
        {
            clsApplication application = new clsApplication();

            application.Status = enStatus.Complet;
            application.ApplicantPersonID = _License.DriverInfo.PersonID;
            application.CreatedByUserID = CurrentUser.UserId;
            application.Fees = clsApplicationType.GetFees(_AppType);
            application.Type = _AppType;
            application.Date = DateTime.Now;
            application.LastStatusDate = DateTime.Now;

            if (!application.Save())
            {
                MessageBox.Show("Saved Data failed");
                return;
            }


            clsLicense license = _License;

            license.ApplicationID = application.ID;
            license.DriverID = _License.DriverID;
            license.LicenseClass = _License.LicenseClass;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now;
            license.Notes = _License.Notes;
            license.PaidFees = clsApplicationType.GetFees(_AppType);
            license.IsActive = true;
            license.IssueReason = enLicenseIssueReason.Renew;
            license.CreatedByUserID = CurrentUser.UserId;

            if (ShowResult(license.Save()))
            {
                lblRreplacedLicenseID.Text = license.LicenseID.ToString();
                lblApplicationID.Text = license.ApplicationID.ToString();
                btnReplace.Enabled = false;
                llShowLicenseInfo.Enabled = true;
            }
        }
        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            _AppType = (rbDamagedLicense.Checked) ? enAppType.ReplaceLocalDLicenseForDamage :
               enAppType.ReplaceLocalDLicenseForLost;

            lblApplicationFees.Text = clsApplicationType.GetFees(_AppType).ToString();
        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmPersonLicensesHistory(_License.DriverInfo.PersonID);
            frm.ShowDialog();
        }
        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseDetails(_License.LicenseID);
            frm.ShowDialog();
        }
    }
}
