using LicenseBusiness;
using System;
using System.Windows.Forms;
using static Driver_License.fGlobal.clsGlobal;
using static Driver_License.fGlobal.clsUtil;

namespace DriverLicence.fTest
{
    public partial class frmTakeTest : Form
    {
        int _TestAppointmentId = -1;
        public frmTakeTest(int testAppointmentId)
        {
            InitializeComponent();
            _TestAppointmentId = testAppointmentId; 
        }
        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            if(!ctrScheduledTest1.LoadAppointmentInfo(_TestAppointmentId))
            {
                MessageBox.Show("There is No Test Appointment With Id" +
                    $" = {_TestAppointmentId} Found");
                btnSave.Enabled = false;    
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            clsTestAppointment testAppointment = ctrScheduledTest1.TestAppointment;

            testAppointment.IsLocked = true;
            if (!testAppointment.Save())
            {
                MessageBox.Show("Saved Data Is Failed");
                return;
            }

            clsTest test = new clsTest();
            test.TestResult = rbPass.Checked;
            test.Notes = txtNotes.Text;
            test.CreatedByUserId = CurrentUser.UserId;
            test.TestAppointmentId = testAppointment.TestAppointmentId;

            if (!test.Save())
            {
                MessageBox.Show("Saved Data Is Failed");
                return;
            }

            if (testAppointment.RetakeTestApplicationId == -1)
            {
                MessageBox.Show("Data Saved Suuccesfully");
            }
            else if(testAppointment.RetakeTestApplicationInfo.ChangeStatus
                    (clsApplication.enStatus.Complet))
            {
                MessageBox.Show("Data Saved Suuccesfully");
            }
            else
            {
                MessageBox.Show("Saved Data Is Failed");
            }

            btnSave.Enabled = false;
            txtNotes.Enabled = false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
