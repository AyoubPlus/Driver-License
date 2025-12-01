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
using static LicenseBusiness.clsPerson;

namespace DriverLicence.fLicense.fInternationalLicense.fControl
{
    public partial class ctrInternationalLicenseCard : UserControl
    {
        clsInterDLicense _InterLicense;
        public clsInterDLicense InterLicense
        {
            get
            {
                return _InterLicense;
            }
        }
        public int interLicenseID
        {
            get
            {
                return _InterLicense?.InterID ?? -1;
            }
        }
        void _SetPerson()
        {
            lblApplicationID.Text = _InterLicense.InterID.ToString();
            lblDateOfBirth.Text = _InterLicense.ApplicantPersonInfo.
                DateOfBirth.ToShortTimeString();
            lblDriverID.Text = _InterLicense.DriverID.ToString();
            lblExpirationDate.Text = _InterLicense.ExpirationDate.ToShortDateString();
            lblFullName.Text = _InterLicense.ApplicantPersonInfo.FullName;
            lblGendor.Text = _InterLicense.ApplicantPersonInfo.GenderName;
            lblInternationalLicenseID.Text = _InterLicense.InterID.ToString();
            lblIsActive.Text = (_InterLicense.IsActive) ? "Yes" : "No";
            lblIssueDate.Text = _InterLicense.IssueDate.ToShortTimeString();
            lblLocalLicenseID.Text = _InterLicense.IssuedUsingLocalLicenseID.ToString();
            lblNationalNo.Text = _InterLicense.ApplicantPersonInfo.NationalNo;

            pbPersonImage.ImageLocation = _InterLicense.ApplicantPersonInfo.ImagePath;

        }
        public void _Reset()
        {
            lblApplicationID.Text = "????";
            lblDateOfBirth.Text = "????";
            lblDriverID.Text = "????";
            lblExpirationDate.Text = "????";
            lblFullName.Text = "????";
            lblGendor.Text = "????";
            lblInternationalLicenseID.Text = "????";
            lblIsActive.Text = "????";
            lblIssueDate.Text = "????";
            lblLocalLicenseID.Text = "????";
            lblNationalNo.Text = "????";

            pbPersonImage.Image = Properties.Resources.Male_512;

        }
        public bool LoadInterLicenseInfo(int interLicenseID)
        {
            _InterLicense = clsInterDLicense.Find(interLicenseID);

            if (_InterLicense == null)
            {
                _Reset();
                return false;
            }

            _SetPerson();

            return true;
        }
        public ctrInternationalLicenseCard()
        {
            InitializeComponent();
        }
    }
}
