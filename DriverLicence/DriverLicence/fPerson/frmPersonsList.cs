using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.Data;
using System.Windows.Forms;

namespace DriverLicence.fPerson
{
    public partial class frmPersonsList : Form
    {
        DataTable _DT = new DataTable();
        void _LoadData()
        {
            _DT = clsPerson.GetAllPersons();
            dgvPeople.DataSource = _DT;
        }
        public frmPersonsList()
        {
            InitializeComponent();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmPersonsList_Load(object sender, EventArgs e)
        {
            _LoadData();
            cbFindBy.Items.AddRange(new[] {"None", "Person ID", "National No", "First Name",
                "Last Name", "Phone", "Email", "Nationality","Gender" });
            cbGender.Items.AddRange(new[] { "All", "Male", "Female" });
            cbFindBy.SelectedIndex = 0;
            lbRecord.Text = dgvPeople.Rows.Count.ToString();
            cbFindBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGender.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string columnName = cbFindBy.SelectedItem.ToString();


            if (txtFilterValue.Text == "")
            {
                _DT.DefaultView.RowFilter = "";
            }
            else if (columnName == "Person ID")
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
        private void cbGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Index = cbGender.SelectedIndex;

            if (Index == 0)
            {
                return;
            }

            string columnName = cbFindBy.SelectedItem.ToString();

            if (Index == 1)
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = 'Male'", columnName);
            }
            else
            {
                _DT.DefaultView.RowFilter = string.Format("[{0}] = 'Female'", columnName);
            }

            lbRecord.Text = dgvPeople.Rows.Count.ToString();
        }
        private void cbFindBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFindBy.SelectedIndex == 0)
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                cbGender.Visible = false;
                _DT.DefaultView.RowFilter = "";
            }
            else if (cbFindBy.SelectedItem.ToString() != "Gender")
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = true;
                cbGender.Visible = false;
            }
            else
            {
                txtFilterValue.Text = "";
                txtFilterValue.Visible = false;
                cbGender.Visible = true;
                cbGender.SelectedIndex = 0;
            }
        }
        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
            frm.ShowDialog();
            _LoadData();
        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFindBy.SelectedItem.ToString() == "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value);

            Form frm = new frmPersonDetails(id);
            frm.ShowDialog();
            _LoadData();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personId = Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value);

            frmAddEditPerson frm = new frmAddEditPerson(personId);
            frm.ShowDialog();
            _LoadData();
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int personId = Convert.ToInt32(dgvPeople.CurrentRow.Cells[0].Value);

            string imagePath = clsPerson.GetImagePath(personId);

            if(clsPerson.Delete(personId))
            {
                _LoadData();
                clsUtil.DeleteImageIfExist(imagePath);
                MessageBox.Show("Person Deleted Successfully");
            }
            else
            {
                MessageBox.Show("Deleted Failed");
            }
        }
        private void addToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditPerson frm = new frmAddEditPerson();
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
