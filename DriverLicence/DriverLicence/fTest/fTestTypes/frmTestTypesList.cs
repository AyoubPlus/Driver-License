using DriverLicence.fApplication.fApplicationTypes;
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

namespace DriverLicence.fTest.fTestTypes
{
    public partial class frmTestTypesList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsTestType.GetAll();
            dgvTestTypes.DataSource = _DT;
            lbRecord.Text = dgvTestTypes.Rows.Count.ToString();
        }
        public frmTestTypesList()
        {
            InitializeComponent();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void frmTestTypesList_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enTestType testType = (enTestType)dgvTestTypes.CurrentRow.Cells[0].Value;

            Form frm = new frmAddEditTestType(testType);
            frm.ShowDialog();
            _LoadData();
        }
    }
}
