using DriverLicence.fApplication.fInterDrivingApp;
using DriverLicence.fLicense;
using DriverLicence.fPerson;
using LicenseBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LicenseBusiness.clsPerson;

namespace DriverLicence.fDriver
{
    public partial class frmDriversList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsDriver.GetAllDrivers();
            dgvPeople.DataSource = _DT;
        }
        public frmDriversList()
        {
            InitializeComponent();
        }
        private void frmDriversList_Load(object sender, EventArgs e)
        {
            _LoadData();
            cbFindBy.Items.AddRange(new[] { "None", "Driver ID","Person ID","National No",
                "Full Name" });
            cbFindBy.SelectedIndex = 0;
        }
        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFindBy.SelectedIndex == 0)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                _DT.DefaultView.RowFilter = "";
            }
            else
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = true;
            }
        }
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string columnName = cbFindBy.SelectedItem.ToString();


            if (txtFilterValue.Text == "")
            {
                _DT.DefaultView.RowFilter = "";
            }
            else if (columnName == "Person ID" || columnName == "Driver ID")
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = {1}", columnName,
                    txtFilterValue.Text.Trim());
            }
            else
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'",
                    columnName, txtFilterValue.Text.Trim());
            }

            lbRecord.Text = dgvPeople.Rows.Count.ToString();
        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string columnName = cbFindBy.SelectedItem.ToString();
            if (columnName == "Person ID" || columnName == "Driver ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personID = Convert.ToInt32(dgvPeople.CurrentRow.Cells[1].Value);
            Form frm = new frmPersonDetails(personID);
            frm.ShowDialog();
        }
        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int driverID = Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value);

            int licenseID = clsDriver.GetClass3DriverLicesneID(driverID);

            if(licenseID == -1)
            {
                MessageBox.Show("this Driver is Have No License With Class 3 so he can not" +
                    "apply for International License");
                return;
            }
            Form frm = new frmAddEditInterDL(licenseID);
            frm.ShowDialog();
        }
        private void showLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personID = Convert.ToInt32(dgvPeople.CurrentRow.Cells[1].Value);
            Form frm = new frmPersonLicensesHistory(personID);
            frm.ShowDialog();
        }
    }
}
