using DriverLicence.Properties;
using LicenseBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fLicense.fLocalLicense.fControl
{
    public partial class ctrDriverLicenseCard : UserControl
    {
        clsLicense _License;
        public clsLicense License
        {
            get
            {
                return _License;
            }
        }
        public int LicenseID
        {
            get
            {
                return _License?.LicenseID ?? -1;
            }
        }
        void _SetLicense()
        {
            lbClass.Text = License.LicenseClassInfo?.Name ?? "";
            lbDateOfBirth.Text = License.ApplicationInfo?.ApplicantPersonInfo?.
                DateOfBirth.ToShortDateString();
            lbDriverID.Text = License.DriverID.ToString();
            lbExpirationDate.Text = License.ExpirationDate.ToShortDateString();
            lbGender.Text = License.DriverInfo.PersonInfo.GenderName;
            lbIsActive.Text = (License.IsActive) ? "Yes" : "No";
            lbIsDetained.Text = (License.IsDetained()) ? "Yes" : "No";
            lbIssueDate.Text = License.IssueDate.ToShortDateString();
            lbIssueReason.Text = License.IssueReason.ToString();
            lbLicenseID.Text = License.LicenseID.ToString();
            lbName.Text = License.DriverInfo.PersonInfo.FirstName;
            lbNationalNo.Text = License.DriverInfo.PersonInfo.NationalNo;
            lbNotes.Text = License.Notes;

            picImage.ImageLocation = License.DriverInfo.PersonInfo.ImagePath;
        }
        void _Reset()
        {
            lbClass.Text = lbDateOfBirth.Text = lbDriverID.Text = lbExpirationDate.Text =
                lbGender.Text = lbIsActive.Text = lbIsDetained.Text = lbIssueDate.Text =
                lbIssueReason.Text = lbLicenseID.Text = lbName.Text = lbNationalNo.Text =
                lbNotes.Text = "?????";

            picImage.Image = Properties.Resources.Male_512;
        }
        public bool LoadLicenseInfo(int licenseID)
        {
            _License = clsLicense.Find(licenseID);
            if (_License == null)
            {
                _Reset();
                return false;
            }

            _SetLicense();

            return true;
        }
        public ctrDriverLicenseCard()
        {
            InitializeComponent();
        }
        private void ctrDriverLicenseCard_Load(object sender, EventArgs e)
        {
            _Reset();
        }

    }
}
