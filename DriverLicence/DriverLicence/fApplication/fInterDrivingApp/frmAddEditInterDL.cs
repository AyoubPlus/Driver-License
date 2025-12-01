using DriverLicence.fLicense;
using DriverLicence.fLicense.fInternationalLicense;
using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;
using static LicenseBusiness.clsApplication;

namespace DriverLicence.fApplication.fInterDrivingApp
{
    public partial class frmAddEditInterDL : Form
    {
        clsLicense _License;
        int _InterLicenseID = -1;
        void _HandleDriverLicense(bool isFound)
        {
            llShowLicenseHistory.Enabled = isFound;

            if (!isFound)
            {
                lblLocalLicenseID.Text = "[N/A]";
                btnIssueLicense.Enabled = isFound;
                return;
            }

            _License = ctrDriverLicenseCardWithFilter1.License;
            lblLocalLicenseID.Text = _License.LicenseID.ToString();

            if (_License.DriverActiveInterLicense() != -1)
            {
                MessageBox.Show("this Person Have Already active international License");
                return;
            }
            else if(!_License.IsActive)
            {
                MessageBox.Show("this License Is Not Active");
                return;
            }
            else if(_License.LicenseClass != enLicenseClass.Class3)
            {
                MessageBox.Show("this License Is Not Class 3");
                return;
            }

            btnIssueLicense.Enabled = isFound;
        }
        public frmAddEditInterDL()
        {
            InitializeComponent();
            ctrDriverLicenseCardWithFilter1.OnLicenseFind += _HandleDriverLicense;
        }
        public frmAddEditInterDL(int licenseID)
        {
            InitializeComponent();
            _HandleDriverLicense(ctrDriverLicenseCardWithFilter1.LoadLicenseInfo(licenseID));

            if(!btnIssueLicense.Enabled)
            {
                Close();
            }
        }
        private void frmAddEditInterDL_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = DateTime.Now.ToShortDateString();
            lblApplicationID.Text = "[N/A]";
            lblCreatedByUser.Text = CurrentUser.Username;
            lblExpirationDate.Text = DateTime.Now.AddYears(5).ToShortDateString();
            lblFees.Text = clsApplicationType.GetFees(enAppType.NewInternationalDLicense).ToString();
            lblInternationalLicenseID.Text = "[N/A]";
            lblIssueDate.Text = DateTime.Now.ToShortDateString();
            lblLocalLicenseID.Text = "[N/A]";

            btnIssueLicense.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
        }
        private void btnIssueLicense_Click(object sender, EventArgs e)
        {
            clsInterDLicense interDLicense = new clsInterDLicense();

            interDLicense.Status = enStatus.Complet;
            interDLicense.ApplicantPersonID = _License.DriverInfo.PersonID;
            interDLicense.CreatedByUserID = CurrentUser.UserId;
            interDLicense.Fees = clsApplicationType.GetFees(enAppType.NewInternationalDLicense);
            interDLicense.Type = enAppType.NewInternationalDLicense;
            interDLicense.Date = DateTime.Now;
            interDLicense.LastStatusDate = DateTime.Now;
            interDLicense.DriverID = _License.DriverID;
            interDLicense.IssuedUsingLocalLicenseID = _License.LicenseID;
            interDLicense.IssueDate = DateTime.Now;
            interDLicense.ExpirationDate = DateTime.Now.AddYears(5);
            interDLicense.IsActive = true;

            if (interDLicense.Save())
            {
                _InterLicenseID = interDLicense.InterID;

                MessageBox.Show($"international License with ID " +
                    $"{_InterLicenseID} Issued Succefully");

                llShowLicenseInfo.Enabled = true;
            }
            else
            {
                MessageBox.Show($"License Essued Failed");
            }

            btnIssueLicense.Enabled = false; 
        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmPersonLicensesHistory(_License.DriverInfo.PersonID);
            frm.ShowDialog();
        }
        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmInterLicenseDetails(_InterLicenseID);
            frm.ShowDialog();
        }
    }
}
