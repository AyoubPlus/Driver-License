using LicenseBusiness;
using System;
using System.Data;
using System.Windows.Forms;

namespace DriverLicence.fApplication.fApplicationTypes
{
    public partial class frmApplicationTypesList : Form
    {
        DataTable _DT  = new DataTable();
        void _LoadData()
        {
            _DT = clsApplicationType.GetAll();
            dgvAppTypes.DataSource = _DT;
            lbRecord.Text = dgvAppTypes.Rows.Count.ToString();  
        }
        public frmApplicationTypesList()
        {
            InitializeComponent();
        }
        private void frmApplicationTypes_Load(object sender, EventArgs e)
        {
            _LoadData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enAppType appType = (enAppType)dgvAppTypes.CurrentRow.Cells[0].Value;

            Form frm = new frmAddEditApplicationType(appType);
            frm.ShowDialog();
            _LoadData();
           
        }
    }
}
