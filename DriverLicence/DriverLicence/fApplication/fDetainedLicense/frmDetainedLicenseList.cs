using DriverLicence.fLicense;
using DriverLicence.fLicense.fDetainedLicense;
using DriverLicence.fLicense.fLocalLicense;
using DriverLicence.fPerson;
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
using static LicenseBusiness.clsPerson;

namespace DriverLicence.fApplication.fDetainedLicense
{
    public partial class frmDetainedLicenseList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsDetainedLicense.GetAllDetainedLicenses();
            dgvDetainedLicense.DataSource = _DT;
        }
        public frmDetainedLicenseList()
        {
            InitializeComponent();
        }
        private void frmDetainedLicenseList_Load(object sender, EventArgs e)
        {
            _LoadData();
            cbFindBy.Items.AddRange(new[] {"Detain ID", "License ID","Is Released",
                "NationalNo", "Full Name", "Rlease App.ID"});
            cbIsReleased.Items.AddRange(new[] { "All", "Released", "Detained" });
            cbFindBy.SelectedIndex = 0;
            cbFindBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFindBy.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void btnDetain_Click(object sender, EventArgs e)
        {
            Form frm = new frmReleaseDetainedLicense();
            frm.ShowDialog();
            _LoadData();
        }
        private void btnRelease_Click(object sender, EventArgs e)
        {
            Form frm = new frmDetainedLicense();
            frm.ShowDialog();
            _LoadData();
        }
        private void btnClose_Click_1(object sender, EventArgs e)
        {
            Close();
        }
        private void cbFindBy_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbFindBy.SelectedIndex == 0)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = false;
                _DT.DefaultView.RowFilter = "";
            }
            else if (cbFindBy.SelectedItem.ToString() != "Gender")
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = true;
                cbIsReleased.Visible = false;
            }
            else
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.SelectedIndex = 0;
            }
        }
        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Index = cbIsReleased.SelectedIndex;

            if (Index == 0)
            {
                return;
            }

            string columnName = cbFindBy.SelectedItem.ToString();

            if (Index == 1)
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = 'Yes'", columnName);
            }
            else
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = 'No'", columnName);
            }

            lbRecord.Text = dgvDetainedLicense.Rows.Count.ToString();
        }
        private void txtFilterValue_TextChanged_1(object sender, EventArgs e)
        {
            string columnName = cbFindBy.SelectedItem.ToString();

            if (txtFilterValue.Text == "")
            {
                _DT.DefaultView.RowFilter = "";
            }
            else if (columnName == "NationalNo" || columnName == "Full Name")
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'",
                    columnName, txtFilterValue.Text.Trim());
            }
            else
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = {1}", columnName,
                    txtFilterValue.Text.Trim());
            }

            lbRecord.Text = dgvDetainedLicense.Rows.Count.ToString();
        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            string columnName = cbFindBy.SelectedItem.ToString();

            if (columnName != "NationalNo" && columnName != "Full Name")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string nationalNo = dgvDetainedLicense.CurrentRow.Cells[6].Value.ToString();
            Form frm = new frmPersonDetails(nationalNo);
            frm.ShowDialog();
            _LoadData();
        }
        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int licenseID = Convert.ToInt32(dgvDetainedLicense.CurrentRow.Cells[1].Value);
            Form frm = new frmLicenseDetails(licenseID);
            frm.ShowDialog();
            _LoadData();
        }
        private void showPersonLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string nationalNo = dgvDetainedLicense.CurrentRow.Cells[6].Value.ToString();
            int personID = clsPerson.GetPersonID(nationalNo);
            Form frm = new frmPersonLicensesHistory(personID);
            frm.ShowDialog();
            _LoadData();
        }
        private void ReleaseDetianedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int licenseID = Convert.ToInt32(dgvDetainedLicense.CurrentRow.Cells[1].Value);
            Form frm = new frmReleaseDetainedLicense(licenseID);
            frm.ShowDialog();
            _LoadData();
        }
    }
}