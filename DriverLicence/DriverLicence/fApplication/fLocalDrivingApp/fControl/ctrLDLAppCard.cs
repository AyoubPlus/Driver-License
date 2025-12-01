using LicenseBusiness;
using System.Windows.Forms;

namespace DriverLicence.fApplication.fLocalDrivingApp.fControl
{
    public partial class ctrLDLAppCard : UserControl
    {

        clsLDLApp _LDLApp;
        public clsLDLApp LDLApp
        {
            get
            {
                return _LDLApp;
            }
        }
        public int LDLAppId
        {
            get
            {
                return _LDLApp?.LDLAppID ?? -1;
            }
        }
        public void _Reset()
        {
            lbLDLAppId.Text = "[???]";
            lbLicenseClass.Text = "[???]";
            lblPassedTests.Text = "[0]";

            ctrApplicationCard1.LoadAppInfo(-1);
        }
        void _SetPerson()
        {
            lbLDLAppId.Text = _LDLApp.LDLAppID.ToString();
            lbLicenseClass.Text = _LDLApp.LicenseClassInfo?.Name ?? "";
            lblPassedTests.Text = _LDLApp.GetPassedTests().ToString();

            ctrApplicationCard1.LoadAppInfo(_LDLApp.ID);

        }
        public bool LoadLDLAppInfo(int lDLAppId)
        {
            _LDLApp = clsLDLApp.Find(lDLAppId);
            if (_LDLApp == null)
            {
                _Reset();
                return false;
            }

            _SetPerson();

            return true;
        }
        public ctrLDLAppCard(int lDLAppId)
        {
            InitializeComponent();
            _LDLApp = clsLDLApp.Find(lDLAppId);
        }
        public ctrLDLAppCard()
        {
            InitializeComponent();
        }
        private void llShowLicenceInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Is Not Implemented Yet");
        }
    }
}
