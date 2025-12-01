using LicenseBusiness;
using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Windows.Forms;

namespace DriverLicence.fApplication.fInterDrivingApp
{
    public partial class frmInterDrivingAppList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsInterDLicense.GetAll();
            dgvIDLA.DataSource = _DT;
            lbRecord.Text = dgvIDLA.Rows.Count.ToString();
        }
        public frmInterDrivingAppList()
        {
            InitializeComponent();
        }
        private void frmInterDrivingAppList_Load(object sender, EventArgs e)
        {
            _LoadData();
            cbFindBy.Items.AddRange(new[] { "None", "International License ID", "Application ID",
                "Driver ID", "Local License ID", "Is Active" });

            cbIsActive.Items.AddRange(new[] { "All", "Yes", "No" });
            cbFindBy.SelectedIndex = 0;
        }
        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            _DT.DefaultView.RowFilter = "";
            switch (cbFindBy.SelectedItem)
            {
                case "None":
                    cbIsActive.Visible = false;
                    txtFindBy.Visible = false;
                    return;

                case "Is Active":
                    cbIsActive.SelectedIndex = 0;
                    cbIsActive.Visible = true;
                    txtFindBy.Visible = false;
                    return;

                default:
                    txtFindBy.Text = "";
                    cbIsActive.Visible = false;
                    txtFindBy.Visible = true;
                    return;
            }
        }
        private void txtFindBy_TextChanged(object sender, EventArgs e)
        {
            if (txtFindBy.Text == "")
            {
                _DT.DefaultView.RowFilter = "";
                lbRecord.Text = dgvIDLA.Rows.Count.ToString();
                return;
            }

            string columnName = cbFindBy.SelectedItem.ToString();

            _DT.DefaultView.RowFilter = string.Format("[{0}] = {1}",
                    columnName, txtFindBy.Text.Trim());

            lbRecord.Text = dgvIDLA.Rows.Count.ToString();
        }
        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbIsActive.SelectedIndex == 0)
            {
                _DT.DefaultView.RowFilter = "";
                return;
            }

            _DT.DefaultView.RowFilter = string.Format("[{0}] = '{1}'",
                "Is Active", cbIsActive.SelectedItem);

            lbRecord.Text = dgvIDLA.Rows.Count.ToString();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int driverID = Convert.ToInt32(dgvIDLA.CurrentRow.Cells[2].Value);
            int personID = clsDriver.Find(driverID)?.PersonID ?? -1;

            Form frm = new frmInterDrivingAppList();
            frm.ShowDialog();
        }
        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void showPersonLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void txtFindBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void btnAddIDLA_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditInterDL();
            frm.ShowDialog();
            _LoadData();
        }
    }
}
