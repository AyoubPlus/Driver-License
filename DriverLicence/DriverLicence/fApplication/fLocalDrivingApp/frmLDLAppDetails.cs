using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fApplication.fLocalDrivingApp
{
    public partial class frmLDLAppDetails : Form
    {
        public frmLDLAppDetails(int lDLAppId)
        {
            InitializeComponent();
            ctrLDLAppCard1.LoadLDLAppInfo(lDLAppId);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
