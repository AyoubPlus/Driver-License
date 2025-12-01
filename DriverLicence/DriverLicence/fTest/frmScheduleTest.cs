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

namespace DriverLicence.fTest
{
    public partial class frmScheduleTest : Form
    {
        int _AppointmentID = -1;
        int _LDLAppId = -1;
        enTestType _TestType = enTestType.Vision;
        public frmScheduleTest(int lDLAppID, enTestType testType, int appointmentId = -1)
        {
            InitializeComponent();
            _AppointmentID = appointmentId;
            _LDLAppId = lDLAppID;
            _TestType =testType;
        }
        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrScheduleTest1.TestType = _TestType;
            ctrScheduleTest1.LoadInfo(_LDLAppId, _AppointmentID);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
