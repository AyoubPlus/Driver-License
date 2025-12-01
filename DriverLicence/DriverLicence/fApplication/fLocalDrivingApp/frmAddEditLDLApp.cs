using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsUtil;

namespace DriverLicence.fApplication.fLocalDrivingApp
{
    public partial class frmAddEditLDLApp : Form
    {
        enum enMode { AddNew = 0,Update}
        enMode _Mode;
        clsLDLApp _LDLApp;
        void _Reset()
        {
            btnNext.Enabled = false;
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbFees.Text = clsApplicationType.GetFees(enAppType.NewLocalDLicense).ToString();
            lbCreatedByUser.Text = clsGlobal.CurrentUser.Username;
            cbLicenseClass.SelectedIndex = 0;
        }
        void _SetLDLApp()
        {
            lbApplicationDate.Text = _LDLApp.Date.ToShortDateString();
            lbCreatedByUser.Text = _LDLApp.CreatedByUserInfo?.Username ?? "";
            lbFees.Text = _LDLApp.Fees.ToString();  
            lbLDLAppId.Text  = _LDLApp.LDLAppID.ToString();
            cbLicenseClass.SelectedIndex = (int)_LDLApp.LicenseClass - 1;

            ctrPersonCardWithFilter1.LoadPersonInfo(_LDLApp.ApplicantPersonID);
        }
        void _GetLDLApp()
        {
            if (_Mode == enMode.AddNew)
            {
                _LDLApp.Status = clsApplication.enStatus.New;
                _LDLApp.CreatedByUserID = clsGlobal.CurrentUser.UserId;
                _LDLApp.Fees = Convert.ToDecimal(lbFees.Text);
                _LDLApp.Type = enAppType.NewLocalDLicense;
                _LDLApp.Date = DateTime.Now;
                _LDLApp.LastStatusDate = DateTime.Now;
            }

            _LDLApp.ApplicantPersonID = ctrPersonCardWithFilter1.ID;
            _LDLApp.LicenseClass = (enLicenseClass)(cbLicenseClass.SelectedIndex + 1);
        }
        public frmAddEditLDLApp()
        {
            InitializeComponent();
            _LDLApp = new clsLDLApp();
            _Mode = enMode.AddNew;

            ctrPersonCardWithFilter1.OnPersonFind +=
                setEnable => { btnNext.Enabled = setEnable; };
            
            tcApplicationInfo.Selecting += (s, ev) =>
            {
                if (ev.TabPage == tpApplicationInfo && !btnNext.Enabled)
                {
                    ev.Cancel = true;
                }
            };
        }
        public frmAddEditLDLApp(int lDLAppId)
        {
            InitializeComponent();
            _LDLApp =  clsLDLApp.Find(lDLAppId);
            _Mode = enMode.Update;
        }
        private void frmAddEditLDLApp_Load(object sender, EventArgs e)
        {
            cbLicenseClass.DataSource = clsLicenseClass.GetAllNames();

            switch(_Mode)
            {
                case enMode.AddNew:
                    lbTitle.Text = "Add";
                    _Reset();
                    break;

                case enMode.Update:
                    lbTitle.Text = "Update";
                    ctrPersonCardWithFilter1.EnableFilter = false;
                    if(_LDLApp == null)
                    {
                        MessageBox.Show("This Local Driving License Appliaction is Not Exist");
                        this.Close();
                        return;
                    }
                    _SetLDLApp();

                    break;
            }

            lbTitle.Text += " Local Driving License Appliaction";
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            _GetLDLApp();

            int personID = _LDLApp.ApplicantPersonID;
            enLicenseClass licenseClass = _LDLApp.LicenseClass;

            int licenseID = clsLicense.GetID(personID, licenseClass);
            
            if(licenseID != -1)
            {
                MessageBox.Show("This Person Already Have License in" +
                    $" {licenseClass.ToString()} with ID {licenseID}");
                return;
            }

            int appID = clsApplication.GetActiveAppID(personID, licenseClass);

            if (appID != -1)
            {
                MessageBox.Show("This Person Already Have An Active Appliaction in" +
                    $" {licenseClass.ToString()} with ID {appID}");
                return;
            }

            if (ShowResult(_LDLApp.Save()))
            {
                lbLDLAppId.Text = _LDLApp.LDLAppID.ToString();
                _Mode = enMode.Update;
            }
        }
        private void btnNext_Click(object sender, EventArgs e)
        {
            tcApplicationInfo.SelectedIndex = 1;
        }
        private void tcApplicationInfo_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = (tcApplicationInfo.SelectedIndex == 1);
        }
    }
}
