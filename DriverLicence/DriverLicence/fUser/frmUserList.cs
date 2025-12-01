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

namespace DriverLicence.fUser
{
    public partial class frmUserList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsUser.GetAllUsers();
            dgvUser.DataSource = _DT;
        }
        public frmUserList()
        {
            InitializeComponent();
        }
        private void frmUserList_Load(object sender, EventArgs e)
        {
            _LoadData();
            cbFindBy.Items.AddRange(new[] { "None", "User ID", "Full Name", "Username", "Is Active" });
            cbIsActive.Items.AddRange(new[] { "All", "Yes", "No" });
            cbIsActive.SelectedIndex = 0;
            cbFindBy.SelectedIndex = 0;
            lbRecord.Text = dgvUser.Rows.Count.ToString();
            cbFindBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsActive.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFindBy.SelectedIndex == 0)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                cbIsActive.Visible = false;
                _DT.DefaultView.RowFilter = "";
            }
            else if (cbFindBy.SelectedItem.ToString() != "Is Active")
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = true;
                cbIsActive.Visible = false;
            }
            else
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;
            }
        }
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string columnName = cbFindBy.SelectedItem.ToString();

            if (txtFilterValue.Text == "")
            {
                _DT.DefaultView.RowFilter = "";
            }
            else if (columnName == "User ID")
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = {1}", columnName,
                    txtFilterValue.Text.Trim());
            }
            else
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] like '{1}%'",
                    columnName, txtFilterValue.Text.Trim());
            }

            lbRecord.Text = dgvUser.Rows.Count.ToString();
        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFindBy.SelectedIndex == 1)
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Index = cbIsActive.SelectedIndex;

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

            lbRecord.Text = dgvUser.Rows.Count.ToString();
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditUser();
            frm.ShowDialog();
            _LoadData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value);

            Form frm = new frmUserDetails(id);
            frm.ShowDialog();
            _LoadData();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value);

            Form frm = new frmAddEditUser(id);
            frm.ShowDialog();
            _LoadData();
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvUser.CurrentRow.Cells[0].Value);

            if (clsUser.Delete(id))
            {
                MessageBox.Show("User Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Deleted Failed");
            }
        }
        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form frm = new frmAddEditUser();
            frm.ShowDialog();
            _LoadData();
        }
        private void emailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Working Yet");
        }
        private void phoneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Working Yet");
        }
    }
}
