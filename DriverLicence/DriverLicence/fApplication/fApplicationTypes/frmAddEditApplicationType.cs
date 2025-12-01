using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsValidate;
using static Driver_License.fGlobal.clsUtil;

namespace DriverLicence.fApplication.fApplicationTypes
{
    public partial class frmAddEditApplicationType : Form
    {
        clsApplicationType _AppType;
        enAppType _Type;
        public frmAddEditApplicationType(enAppType type)
        {
            InitializeComponent();
            _Type = type;   
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmAddEditApplicationType_Shown(object sender, EventArgs e)
        {
            _AppType = clsApplicationType.Find(_Type);

            if(_AppType == null)
            {
                MessageBox.Show($"Application Type With id: {_Type} is Not Found");
                Close();
                return;
            } 
                
            lbID.Text = _AppType.AppType.ToString();
            txtFees.Text = _AppType.Fees.ToString();
            txtTitle.Text = _AppType.Name.ToString();
        }
        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = !ValidateEmptyText(sender, epAppType);
        }
        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
            e.Cancel = !ValidateEmptyText(sender, epAppType);
        }
        private void txtFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '.')
            {
                e.Handled = IsStringContain(txtFees.Text, '.') > 0;
            }
            else
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!ValidateChildren())
            {
                MessageBox.Show("Some Field Are Not Valid");
                return;
            }

            _AppType.Name = txtTitle.Text;
            _AppType.Fees = Convert.ToDecimal(txtFees.Text);

            ShowResult(_AppType.Save());

            Close();
        }
    }
}
