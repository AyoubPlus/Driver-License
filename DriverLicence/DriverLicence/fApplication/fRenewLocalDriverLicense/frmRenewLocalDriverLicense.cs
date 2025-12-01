using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;
using static LicenseBusiness.clsApplication;
using static Driver_License.fGlobal.clsUtil;

namespace DriverLicence.fApplication.fRenewLocalDriverLicense
{
    public partial class frmRenewLocalDriverLicense : Form
    {
        clsLicense _License;
        void _HandleLocalLicense(bool isFound)
        {
            if (!isFound)
            {
                MessageBox.Show("there is No License Found");
            }

            _License = ctrDriverLicenseCardWithFilter1.License;

            if (!_License.IsExpired)
            {
                MessageBox.Show("this License Is Not Expired Yet");
                return;
            }
            else if (!_License.IsActive)
            {
                MessageBox.Show("this License Is Not Active");
                return;
            }

            btnRenew.Enabled = isFound;
        }
        public frmRenewLocalDriverLicense()
        {
            InitializeComponent();
            ctrDriverLicenseCardWithFilter1.OnLicenseFind += _HandleLocalLicense;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();    
        }
        private void btnRenew_Click(object sender, EventArgs e)
        {
            clsApplication application = new clsApplication();

            application.Status = enStatus.Complet;
            application.ApplicantPersonID = _License.DriverInfo.PersonID;
            application.CreatedByUserID = CurrentUser.UserId;
            application.Fees = clsApplicationType.GetFees(enAppType.RenewLocalDLicense);
            application.Type = enAppType.RenewLocalDLicense;
            application.Date = DateTime.Now;
            application.LastStatusDate = DateTime.Now;

            if(!application.Save())
            {
                MessageBox.Show("Renew Appliaction Is Failed");
                return;
            }


            clsLicense license = _License;

            license.ApplicationID = application.ID;
            license.DriverID = _License.DriverID;
            license.LicenseClass = _License.LicenseClass;
            license.IssueDate = DateTime.Now;
            license.ExpirationDate = DateTime.Now;
            license.Notes = _License.Notes;
            license.PaidFees = clsApplicationType.GetFees(enAppType.RenewLocalDLicense);
            license.IsActive = true;
            license.IssueReason = enLicenseIssueReason.Renew;
            license.CreatedByUserID = CurrentUser.UserId;

            btnRenew.Enabled = !(ShowResult(license.Save()));
        }
    }
}
