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

namespace DriverLicence.fLicense.fLocalLicense
{
    public partial class frmLicenseDetails : Form
    {
        int _LicenseID = -1;
        public frmLicenseDetails(int licenseID)
        {
            InitializeComponent();
            _LicenseID = licenseID;
        }
        private void frmLicenseDetails_Load(object sender, EventArgs e)
        {
            if(!ctrDriverLicenseCard1.LoadLicenseInfo(_LicenseID))
            {
                MessageBox.Show("This License Is Not Exist");
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
