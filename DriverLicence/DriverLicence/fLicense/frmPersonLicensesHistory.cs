using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence.fLicense
{
    public partial class frmPersonLicensesHistory : Form
    {
        int _PersonID = -1;
        public frmPersonLicensesHistory(int personID)
        {
            InitializeComponent();
            _PersonID = personID;
        }
        private void frmPersonLicensesHistory_Load(object sender, EventArgs e)
        {
            ctrPersonCard1.LoadPersonInfo(_PersonID);
            ctrPersonLicenseHistory1.LoadData(_PersonID);
        }
    }
}
