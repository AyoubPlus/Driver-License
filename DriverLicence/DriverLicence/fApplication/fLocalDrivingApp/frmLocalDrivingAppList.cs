using Driver_License.fGlobal;
using DriverLicence.fLicense;
using DriverLicence.fLicense.fLocalLicense;
using DriverLicence.fTest;
using LicenseBusiness;
using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace DriverLicence.fApplication.fLocalDrivingApp
{
    public partial class frmLocalDrivingAppList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsLDLApp.GetAll();
            dgvLDLA.DataSource = _DT;
            lbRecord.Text = dgvLDLA.Rows.Count.ToString();
        }
        public frmLocalDrivingAppList()
        {
            InitializeComponent();
        }
        private void frmLocalDrivingAppList_Load(object sender, EventArgs e)
        {
            _LoadData();
            cbFindBy.Items.AddRange(new[] { "None", "LDLApp ID", "NationalNo", "Full Name",
                "Status" });
            cbStatus.Items.AddRange(new[] { "All", "New", "Cancelled", "Completed" });
            cbFindBy.SelectedIndex = 0;
        }
        private void btnAddLDLA_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditLDLApp();
            frm.ShowDialog();
            _LoadData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            _DT.DefaultView.RowFilter = "";
            switch(cbFindBy.SelectedItem)
            {
                case "None":
                    cbStatus.Visible = false;
                    txtFindBy.Visible = false;
                    return;

                case "Status":
                    cbStatus.SelectedIndex = 0;
                    cbStatus.Visible = true;
                    txtFindBy.Visible = false;
                    return;

                default:
                    txtFindBy.Text = "";
                    cbStatus.Visible = false;
                    txtFindBy.Visible = true;
                    return;
            }
        }
        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbStatus.SelectedIndex == 0)
            {
                _DT.DefaultView.RowFilter = "";
                return;
            }

            _DT.DefaultView.RowFilter = string.Format("[{0}] = '{1}'",
                "Status", cbStatus.SelectedItem);

            lbRecord.Text = dgvLDLA.Rows.Count.ToString();
        }
        private void txtFindBy_TextChanged(object sender, EventArgs e)
        {
            if (txtFindBy.Text == "")
            {
                _DT.DefaultView.RowFilter = "";
                lbRecord.Text = dgvLDLA.Rows.Count.ToString();
                return;
            }

            string columnName = cbFindBy.SelectedItem.ToString();

            if(columnName == "LDLApp ID")
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = {1}",
                        columnName, txtFindBy.Text.Trim());
            }
            else
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'",
                    columnName, txtFindBy.Text.Trim());
            }

            lbRecord.Text = dgvLDLA.Rows.Count.ToString();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);

            Form frm = new frmAddEditLDLApp(lDLAppId);
            frm.ShowDialog();
            _LoadData();
        }
        private void txtFindBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFindBy.SelectedItem.ToString() == "LDLApp ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);

            Form frm = new frmLDLAppDetails(lDLAppId);
            frm.ShowDialog();
            _LoadData();
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            clsUtil.ShowResult(clsLDLApp.Delete(lDLAppId), "Deleted");
            _LoadData();
        }
        private void CancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            clsUtil.ShowResult(clsLDLApp.Find(lDLAppId).
                ChangeStatus(clsLDLApp.enStatus.Cancel), "Canceled");
            _LoadData();
        }
        private void cmsLDLA_Opening(object sender, CancelEventArgs e)
        {
            int lDLAppId = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            clsLDLApp lDLApp =clsLDLApp.Find(lDLAppId);

            int passedTests = (int)dgvLDLA.CurrentRow.Cells[5].Value;

            bool licenseExists = lDLApp.IsLicenseIssued();

            EssueDrivinglToolStripMenuItem.Enabled = (passedTests == 3) && !licenseExists;
            ShowLicenseToolStripMenuItem.Enabled = licenseExists;
            editToolStripMenuItem.Enabled = !licenseExists &&
                lDLApp.Status == clsApplication.enStatus.New;
            SheduleTestToolStripMenuItem.Enabled = !licenseExists;

            CancelToolStripMenuItem.Enabled = 
                lDLApp.Status == clsApplication.enStatus.New;

            deleteToolStripMenuItem.Enabled =
                lDLApp.Status == clsApplication.enStatus.New;


            bool PassedVisionTest = lDLApp.DoesPaassedTestType(enTestType.Vision); ;
            bool PassedWrittenTest = lDLApp.DoesPaassedTestType(enTestType.Written);
            bool PassedStreetTest =  lDLApp.DoesPaassedTestType (enTestType.Street);

            SheduleTestToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest
                || !PassedStreetTest) && (lDLApp.Status == clsApplication.enStatus.New);

            if (SheduleTestToolStripMenuItem.Enabled)
            {
                visionTestToolStripMenuItem.Enabled = !PassedVisionTest;
                writtingTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;
                streetTestToolStripMenuItem.Enabled = PassedVisionTest && 
                    PassedWrittenTest && !PassedStreetTest;
            }
        }
        private void visionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            Form frm = new frmTestAppointmentList(lDLAppId, enTestType.Vision);
            frm.ShowDialog();
            _LoadData();
        }
        private void writtingTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            Form frm = new frmTestAppointmentList(lDLAppId, enTestType.Written);
            frm.ShowDialog();
            _LoadData();
        }
        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            Form frm = new frmTestAppointmentList(lDLAppId, enTestType.Street);
            frm.ShowDialog();
            _LoadData();
        }
        private void EssueDrivinglToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            Form frm = new frmIssueLicenseFirstTime(lDLAppId);
            frm.ShowDialog();
            _LoadData();
        }
        private void ShowLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            Form frm = new frmLicenseDetails(clsLDLApp.GetLicenseID(lDLAppId));
            frm.ShowDialog();
            _LoadData();
        }
        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int lDLAppId = Convert.ToInt32(dgvLDLA.CurrentRow.Cells[0].Value);
            int personID = clsLDLApp.Find(lDLAppId)?.ApplicantPersonID ?? -1;
            Form frm = new frmPersonLicensesHistory(personID);
            frm.ShowDialog();
        }
    }
}
