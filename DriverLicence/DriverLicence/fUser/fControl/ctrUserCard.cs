using DriverLicence.fPerson;
using DriverLicence.Properties;
using LicenseBusiness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static LicenseBusiness.clsPerson;

namespace DriverLicence.fUser.fControl
{
    public partial class ctrUserCard : UserControl
    {
        clsUser _User;
        public clsUser User
        {
            get
            {
                return _User;
            }
        }
        public int ID
        {
            get
            {
                return _User?.UserId ?? -1;
            }
        }
        void _SetPerson()
        {
            if (!ctrPersonCard1.LoadPersonInfo(_User.PersonID))
            {
                MessageBox.Show($"Person With ID {_User.PersonID} Is Not Found");
                return;
            }

            llEditUserInfo.Enabled = true;
            lbIsActive.Text = (_User.IsActive) ? "Yes" : "No";
            lbID.Text = _User.UserId.ToString();
            lbUsername.Text = _User.Username;
        }
        public void _Reset()
        {
            llEditUserInfo.Enabled = false;
            lbIsActive.Text = "?????";
            lbID.Text = "[N/A]";
            lbUsername.Text = "?????";

            ctrPersonCard1.LoadPersonInfo(-1);
        }
        public bool LoadUserInfo(int id)
        {
            _User = clsUser.Find(id);
            if (_User == null)
            {
                _Reset();
                return false;
            }

            _SetPerson();

            return true;
        }
        public bool LoadUserInfo(string username)
        {
            _User = clsUser.Find(username);
            if (_User == null)
            {
                _Reset();
                return false;
            }

            _SetPerson();

            return true;
        }
        public ctrUserCard()
        {
            InitializeComponent();
        }
        private void llEditUserInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmAddEditUser(ID);
            frm.ShowDialog();
            LoadUserInfo(ID);
        }
    }
}
