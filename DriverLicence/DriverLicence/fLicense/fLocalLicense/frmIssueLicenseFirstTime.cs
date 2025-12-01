using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;

namespace DriverLicence.fLicense.fLocalLicense
{
    public partial class frmIssueLicenseFirstTime : Form
    {
        int _LDLApId;
        public frmIssueLicenseFirstTime(int lDLAppId)
        {
            InitializeComponent();
            _LDLApId = lDLAppId;
        }
        private void frmIssueLicenseFirstTime_Load(object sender, EventArgs e)
        {
            ctrLDLAppCard1.LoadLDLAppInfo(_LDLApId);
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            clsLDLApp lDLApp = ctrLDLAppCard1.LDLApp;

            clsDriver driver = new clsDriver();
            driver.CreatedByUserID = CurrentUser.UserId;
            driver.PersonID = lDLApp.ApplicantPersonID;
            driver.CreatedDate = DateTime.Now;

            if(!driver.Save())
            {
                MessageBox.Show("Saved Data Failed");
                return;
            }

            clsLicense license = new clsLicense();
            license.ApplicationID = lDLApp.ID;
            license.DriverID = driver.DriverID;
            license.LicenseClass = lDLApp.LicenseClass;
            license.IssueDate = DateTime.Now.AddYears(5);
            license.ExpirationDate = license.IssueDate.AddYears(lDLApp.LicenseClassInfo.DefaultValidityLength);
            license.Notes = txtNotes.Text;
            license.IsActive = true;
            license.PaidFees = 5m;
            license.IssueReason = enLicenseIssueReason.FirstTime;
            license.CreatedByUserID = CurrentUser.UserId;
            
            if(license.Save())
            {
                if(lDLApp.ChangeStatus(clsApplication.enStatus.Complet))
                {
                    MessageBox.Show("Data Saves Successfully");
                }
            }
            btnIssue.Enabled = false;
            txtNotes.Enabled = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
