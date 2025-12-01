using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fLicense.fInternationalLicense
{
    public partial class frmInterLicenseDetails : Form
    {
        int _InterLicenseID = -1;
        public frmInterLicenseDetails(int interLicenseID)
        {
            InitializeComponent();
            _InterLicenseID = interLicenseID;
        }
        private void frmInterLicenseDetails_Load(object sender, EventArgs e)
        {
            if(!ctrInternationalLicenseCard1.LoadInterLicenseInfo(_InterLicenseID))
            {
                MessageBox.Show($"there is no International License With ID {_InterLicenseID}");
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
