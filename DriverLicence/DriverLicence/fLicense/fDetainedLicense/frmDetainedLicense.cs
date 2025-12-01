using Driver_License.fGlobal;
using DriverLicence.fLicense.fLocalLicense;
using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;

namespace DriverLicence.fLicense.fDetainedLicense
{
    public partial class frmDetainedLicense : Form
    {
        clsLicense _License;
        void _HandleLocalLicense(bool isFound)
        {
            llShowLicenseHistory.Enabled = isFound;
            llShowLicenseInfo.Enabled = isFound;

            if (!isFound)
            {
                lblLicenseID.Text = "[N/A]";
                txtFineFees.Text = "";
                txtFineFees.Enabled = false;
                btnDetain.Enabled = false;
                MessageBox.Show("there is No License Found");
                return;
            }
            _License = ctrDriverLicenseCardWithFilter1.License;


            if (_License.IsDetained())
            {
                MessageBox.Show("this License Is Already Detained");
                return;
            }

            txtFineFees.Enabled = true;
            btnDetain.Enabled = true;
        }
        public frmDetainedLicense()
        {
            InitializeComponent();
            ctrDriverLicenseCardWithFilter1.OnLicenseFind += _HandleLocalLicense;
        }
        private void frmDetainedLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = DateTime.Now.ToShortDateString();
            lblCreatedByUser.Text = CurrentUser.Username;
            lblLicenseID.Text = "[N/A]";

            txtFineFees.Enabled = false;
            btnDetain.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            llShowLicenseInfo.Enabled = false;
        }
        private void btnDetain_Click(object sender, EventArgs e)
        {
            decimal fees = Convert.ToDecimal(txtFineFees.Text);
            if(_License.Detain(fees,CurrentUser.UserId) != -1)
            {
                MessageBox.Show("Data Saved Suuseefullly");
                btnDetain.Enabled = false;
            }
            else
            {
                MessageBox.Show("Savd Data Failed");
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {

        }
        private void llShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmLicenseDetails(_License.LicenseID);
            frm.ShowDialog();
        }
        private void llShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmPersonLicensesHistory(_License.DriverInfo.PersonID);
            frm.ShowDialog();
        }
        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '.')
            {
                e.Handled = clsUtil.IsStringContain(txtFineFees.Text, '.') > 0;
            }
            else
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }
    }
}
