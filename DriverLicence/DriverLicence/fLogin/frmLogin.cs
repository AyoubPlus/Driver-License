using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;

namespace DriverLicence.fLogin
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            clsUser user = clsUser.Find(txtUserName.Text, txtPassword.Text);

            if( user == null)
            {
                MessageBox.Show("Username Or Password Is Not Correct");
                return;
            }

            if(chbRememberMe.Checked)
            {
                SaveCredentialsToRegistry(txtUserName.Text, txtPassword.Text);
            }
            else
            {
                DeleteCredentialsFromRegistry();
            }

                CurrentUser = user;

            Hide();
            Form frm = new frmMain(this);
            frm.ShowDialog();

            frmLogin_Load(null, null);
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;

            string username = "";
            string password = "";

            if (GetCredentialsFromRegistry(ref username, ref password))
            {
                txtUserName.Text = username;
                txtPassword.Text = password;

                chbRememberMe.Checked = true;
            }
            else
            {
                txtUserName.Text = "";
                txtPassword.Text = "";
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
