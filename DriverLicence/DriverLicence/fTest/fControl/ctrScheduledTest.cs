using LicenseBusiness;
using System.Windows.Forms;

namespace DriverLicence.fTest.fControl
{
    public partial class ctrScheduledTest : UserControl
    {
        clsTestAppointment _Appointment;
        public clsTestAppointment TestAppointment
        {
            get
            {
                return _Appointment;
            }
        }
        void _SetAppointment()
        {
            lbClass.Text = _Appointment.LDLAppInfo.LicenseClassInfo.Name;
            lbDate.Text = _Appointment.AppointmentDate.ToShortDateString();
            lbFees.Text = _Appointment.PaidFees.ToString();
            lbLDLAppID.Text = _Appointment.LDLAppId.ToString();
            lbName.Text = _Appointment.TestTypeInfo.Description; ;
            lbTrial.Text = _Appointment.LDLAppInfo.GetTestTrials
                (_Appointment.TestType).ToString();
        }
        public void _Reset()
        {
            lbClass.Text = "????";
            lbDate.Text = "[yy/mm/dd]";
            lbFees.Text = "[$$$]";
            lbLDLAppID.Text = "[N/A]";
            lbName.Text = "????";
            lbTrial.Text = "0";
        }
        public bool LoadAppointmentInfo(int testAppointmentId)
        {
            _Appointment = clsTestAppointment.Find(testAppointmentId);

            if (_Appointment == null)
            {
                _Reset();
                return false;
            }

            _SetAppointment();

            return true;
        }
        public ctrScheduledTest()
        {
            InitializeComponent();
        }
    }
}
