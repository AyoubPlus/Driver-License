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
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }
        private void txtOldPassword_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = clsValidate.ValidateValue(sender, epPassword,
                clsGlobal.CurrentUser.IsPasswordCorrect(txtOldPassword.Text),
                "this Password Is Not Correct");
        }
        private void txtNewPass_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = clsValidate.ValidateEmptyText(sender, epPassword);
        }
        private void txtConfirmPass_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = clsValidate.ValidateValue(sender, epPassword,
                txtNewPass.Text == txtConfirmPass.Text,
                "the password is not the same");
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Filed Are Not Valid");
                return;
            }

            if(clsGlobal.CurrentUser.ChangePassword(txtNewPass.Text))
            {
                MessageBox.Show("Password Change Successfully");
                this.Close();
            }
            else
            {
                MessageBox.Show("Change Password Failed");
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
