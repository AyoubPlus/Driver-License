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

namespace DriverLicence.fApplication.fControl
{
    public partial class ctrApplicationCard : UserControl
    {

        clsApplication _App;
        public clsApplication App
        {
            get
            {
                return _App;
            }
        }
        public int AppId
        {
            get
            {
                return _App?.ID ?? -1;
            }
        }
        public void _Reset()
        {
            lblApplicationID.Text = "[????]";
            lblStatus.Text = "[????]";
            lblType.Text = "[????]";
            lblFees.Text = "[????]";
            lblApplicant.Text = "[????]";
            lblDate.Text = "[????]";
            lblStatusDate.Text = "[????]";
            lblCreatedByUser.Text = "[????]";

            llViewPersonInfo.Enabled = false;
        }
        void _SetApp()
        {
            lblApplicationID.Text = _App.ID.ToString();
            lblStatus.Text = _App.StatusName;
            lblType.Text = _App.TypeInfo?.Name ?? "";
            lblFees.Text = _App.Fees.ToString();
            lblApplicant.Text = _App.ApplicantPersonInfo?.FullName ?? "";
            lblDate.Text = _App.Date.ToShortDateString();
            lblStatusDate.Text = _App.LastStatusDate.ToShortDateString();
            lblCreatedByUser.Text = _App.CreatedByUserInfo?.Username ?? "";

            llViewPersonInfo.Enabled = true;
        }
        public bool LoadAppInfo(int appId)
        {
            _App = clsApplication.Find(appId);
            if (_App == null)
            {
                _Reset();
                return false;
            }

            _SetApp();

            return true;
        }
        public ctrApplicationCard()
        {
            InitializeComponent();
        }
        private void llViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form frm = new frmAddEditPerson(_App.ApplicantPersonID);
            frm.ShowDialog();
            LoadAppInfo(AppId);
        }
    }
}
