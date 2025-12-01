using DriverLicence.fPerson;
using DriverLicence.fPerson.fControl;
using LicenseBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fLicense.fLocalLicense.fControl
{
    public partial class ctrDriverLicenseCardWithFilter : UserControl
    {
        public event Action<bool> OnLicenseFind;
        public bool EnableFilter
        {
            set
            {
                gbFilter.Enabled = value;
            }
        }
        public clsLicense License
        {
            get
            {
                return ctrDriverLicenseCard1.License;
            }
        }
        public int LicenseID
        {
            get
            {
                return ctrDriverLicenseCard1.LicenseID;
            }
        }
        public bool LoadLicenseInfo(int licenseID)
        {
            return ctrDriverLicenseCard1.LoadLicenseInfo(licenseID);
        }
        public ctrDriverLicenseCardWithFilter()
        {
            InitializeComponent();
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtFindBy.Text.Trim() == "")
            {
                return;
            }

            int licenseID = Convert.ToInt32(txtFindBy.Text.Trim());

            bool isFound = LoadLicenseInfo(licenseID);

            OnLicenseFind?.Invoke(isFound);
        }
        private void txtFindBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
    }
}
