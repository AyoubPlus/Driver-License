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

namespace DriverLicence.fLicense.fControl
{
    public partial class ctrPersonLicenseHistory : UserControl
    {
        public void LoadData(int personID)
        {
            dgvLocal.DataSource = clsLicense.GetAllLocalDriverLicenses(personID);
            dgvInternational.DataSource =
                clsLicense.GetAllInternationalDriverLicenses(personID);
            lbLocalRecord.Text = dgvLocal.Rows.Count.ToString();
            lbInterRecord.Text = dgvInternational.Rows.Count.ToString();
        }
        public ctrPersonLicenseHistory()
        {
            InitializeComponent();
        }

    }
}
