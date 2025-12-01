using Driver_License.fGlobal;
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

namespace DriverLicence.fUser
{
    public partial class frmAddEditUser : Form
    {
        public event Predicate<int> OnUserSaved;
        enum enMode { AddNew = 0, Update = 1 }
        enMode _Mode;
        clsUser _User;
        void _LoadUserData()
        {
            lbID.Text= _User.UserId.ToString();
            txtUsername.Text = _User.Username;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            chbIsActive.Checked = _User.IsActive;

            ctrPersonCardWithFilter1.EnableFilter = false;
            ctrPersonCardWithFilter1.LoadPersonInfo(_User.PersonID);
        }
        public frmAddEditUser()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            _User = new clsUser();

            ctrPersonCardWithFilter1.OnPersonFind += (isFound) => btnSave.Enabled = isFound;

            tcUser.Selecting += (s, ev) =>
            {
                if (ev.TabPage == tpUserInfo && !btnSave.Enabled)
                    ev.Cancel = true;
            };
        }
        public frmAddEditUser(int id)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _User = clsUser.Find(id);
        }
        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            btnSave.Text = "Next";
            if (_Mode == enMode.AddNew)
            {
                btnSave.Enabled = false;
                lbTitle.Text = "Add User";
                ctrPersonCardWithFilter1.LoadPersonInfo(-1);
            }
            else
            {
                if (_User == null)
                {
                    MessageBox.Show($"This User Is Not Found");
                    this.Close();
                    return;
                }

                btnSave.Enabled = true;
                lbTitle.Text = "Edit User";
                _LoadUserData();
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void tcUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch(tcUser.SelectedIndex)
            {
                case 0:
                    btnSave.Text = "Next";
                    break;

                case 1:
                    btnSave.Text = "Save";
                    break;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(tcUser.SelectedIndex == 0)
            {
                tcUser.SelectedIndex = 1;
                return;
            }

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Filed Are Not Valid");
                return;
            }

            _User.Username = txtUsername.Text;
            _User.Password = txtPassword.Text;
            _User.IsActive = chbIsActive.Checked;
            _User.PersonID = ctrPersonCardWithFilter1.ID;

            if (_User.Save())
            {
                MessageBox.Show("Data Saved Suucessfully");
                lbTitle.Text = "Edit User";
                lbID.Text = _User.UserId.ToString();
                _Mode = enMode.Update;
                OnUserSaved?.Invoke(_User.UserId);
            }
            else
            {
                MessageBox.Show("Save Data Failed");
            }
        }
        private void txtUsername_Validating(object sender, CancelEventArgs e)
        {
            if (_Mode == enMode.Update && txtUsername.Text == _User.Username)
            {
                e.Cancel = false;
                epUser.SetError(txtUsername, "");
                return;
            }
            if (clsUser.IsUsernameExist(txtUsername.Text))
            {
                epUser.SetError(txtUsername, "This Username Is Already Exist");
                e.Cancel = true;
            }
            else
            {
                e.Cancel = !clsValidate.ValidateEmptyText(sender, epUser);
            }
        }
        private void txtPassword_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = !clsValidate.ValidateEmptyText(sender, epUser);
        }
        private void txtConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                epUser.SetError(txtConfirmPassword, "This Passowrds is Not the Same");
                e.Cancel = true;
            }
            else
            {
                e.Cancel = false;
                epUser.SetError(txtConfirmPassword, "");
            }
        }
    }
}
