using Driver_License.fGlobal;
using LicenseBusiness;
using System;
using System.Windows.Forms;

namespace DriverLicence.fTest.fControl
{
    public partial class ctrScheduleTest : UserControl
    {
        enum enMode { AddNew = 0, Update };
        enMode _Mode = enMode.AddNew;
        enum enCreationMode { FirstTime = 0, RetakeTest };
        enCreationMode _CreationMode = enCreationMode.FirstTime;
        enCreationMode CreationMode 
        {  
            get
            {
                return _CreationMode;
            } 
            set
            {
                _CreationMode = value;

                if (value == enCreationMode.RetakeTest)
                {
                    lblRetakeAppFees.Text = clsApplicationType.
                        GetFees(enAppType.RetakeTest).ToString();
                    gbRetakeTestInfo.Enabled = true;
                    lblTitle.Text = "Schedule Retake Test";
                    lblRetakeTestAppID.Text = "0";
                }
                else
                {
                    gbRetakeTestInfo.Enabled = false;
                    lblTitle.Text = "Schedule Test";
                    lblRetakeAppFees.Text = "0";
                    lblRetakeTestAppID.Text = "N/A";
                }
            }
        }

        enTestType _TestType = enTestType.Vision;
        clsLDLApp _LDLApp;
        clsTestAppointment _TestAppointment;
        int _TestAppointmentID = -1;
        public enTestType TestType
        {
            get { return _TestType; }
            set
            {
                _TestType = value;

                switch (_TestType)
                {
                    case enTestType.Vision:
                        {
                            gbTestAppintment.Text = "Vision Test";
                            break;
                        }

                    case enTestType.Written:
                        {
                            gbTestAppintment.Text = "Written Test";
                            break;
                        }
                    case enTestType.Street:
                        {
                            gbTestAppintment.Text = "Street Test";
                            break;
                        }
                }
            }
        }
        void _ChangeEnable(bool enable)
        {
            btnSave.Enabled = enable;
            dtpTestAppointmentDate.Enabled = enable;
        }
        bool _HandleActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && _LDLApp.IsThereAnActiveScheduledTest(_TestType))
            {
                _ChangeEnable(false);
                return false;
            }
            else
                return true;
        }
        bool _HandleAppointmentLockedConstraint()
        {
            if (_TestAppointment.IsLocked)
            {
                _ChangeEnable(false);
                return false;
            }
            else
                return true;
        }
        bool _HandlePrviousTestConstraint()
        {
            switch (TestType)
            {
                case enTestType.Vision:
                    return true;

                case enTestType.Written:
                    if (!_LDLApp.DoesPaassedTestType(enTestType.Vision))
                    {
                        _ChangeEnable(false);
                        return false;
                    }
                    else
                    {
                        _ChangeEnable(true);
                        return true;
                    }

                case enTestType.Street:
                    if (!_LDLApp.DoesPaassedTestType(enTestType.Written))
                    {
                        _ChangeEnable(false);
                        return false;
                    }
                    else
                    {
                        _ChangeEnable(true);
                        return true;
                    }
            }
            return true;

        }
        bool _HandleRetakeApplication()
        {
            if (_Mode == enMode.AddNew && CreationMode == enCreationMode.RetakeTest)
            {
                clsApplication Application = new clsApplication();

                Application.ApplicantPersonID = _LDLApp.ApplicantPersonID;
                Application.Date = DateTime.Now;
                Application.Type = enAppType.RetakeTest;
                Application.Status = clsApplication.enStatus.New;
                Application.LastStatusDate = DateTime.Now;
                Application.Fees = clsApplicationType.GetFees(enAppType.RetakeTest);
                Application.CreatedByUserID = clsGlobal.CurrentUser.UserId;

                if (!Application.Save())
                {
                    _TestAppointment.RetakeTestApplicationId = -1;
                    MessageBox.Show("Faild to Create application");
                    return false;
                }

                _TestAppointment.RetakeTestApplicationId = Application.ID;

            }
            return true;
        }
        bool _LoadTestAppointmentData()
        {
            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if (_TestAppointment == null)
            {
                MessageBox.Show($"No Appointment with ID = {_TestAppointmentID}");
                _ChangeEnable(false);
                return false;
            }

            lbFees.Text = _TestAppointment.PaidFees.ToString();

            dtpTestAppointmentDate.MinDate = (DateTime.Compare(DateTime.Now, _TestAppointment.
                AppointmentDate) < 0) ? DateTime.Now : _TestAppointment.AppointmentDate;

            dtpTestAppointmentDate.Value = _TestAppointment.AppointmentDate;

            if (_TestAppointment.RetakeTestApplicationId == -1)
            {
                lblRetakeAppFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
            }
            else
            {
                lblRetakeAppFees.Text = _TestAppointment.RetakeTestApplicationInfo?.Fees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppID.Text = _TestAppointment.RetakeTestApplicationId.ToString();

            }
            return true;
        }
        public void LoadInfo(int lDLAppId, int appointmentId = -1)
        {
            _Mode = (appointmentId == -1) ? enMode.AddNew : enMode.Update;

            _TestAppointmentID = appointmentId;
            _LDLApp = clsLDLApp.Find(lDLAppId);

            if (_LDLApp == null)
            {
                MessageBox.Show($"No Local Driving License Application with ID = {lDLAppId}");
                _ChangeEnable(false);
                return;
            }
            lbLDLAppID.Text = _LDLApp.LDLAppID.ToString();
            lbLicenseClass.Text = _LDLApp.LicenseClassInfo?.Name ?? "None";
            lbPersonFullName.Text = _LDLApp.ApplicantPersonInfo?.FullName ?? "None";
            lbTotalTrial.Text = _LDLApp.GetTestTrials(_TestType).ToString();

            CreationMode = (_LDLApp.GetLastTestAppointmentID(_TestType) != -1) ?
                enCreationMode.RetakeTest : enCreationMode.FirstTime;

            if (_Mode == enMode.AddNew)
            {
                lbFees.Text = clsTestType.GetFees(_TestType).ToString();
                dtpTestAppointmentDate.MinDate = DateTime.Now;
                lblRetakeTestAppID.Text = "[N/A]";
                _TestAppointment = new clsTestAppointment();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                    return;
            }


            lblTotalFees.Text = (Convert.ToSingle(lbFees.Text) 
                + Convert.ToSingle(lblRetakeAppFees.Text)).ToString();


            if (!_HandleActiveTestAppointmentConstraint())
                return;

            if (!_HandleAppointmentLockedConstraint())
                return;

            if (!_HandlePrviousTestConstraint())
                return;

        }
        public ctrScheduleTest()
        {
            InitializeComponent();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            {
                if (!_HandleRetakeApplication())
                    return;

                _TestAppointment.TestType = _TestType;
                _TestAppointment.LDLAppId = _LDLApp.LDLAppID;
                _TestAppointment.AppointmentDate = dtpTestAppointmentDate.Value;
                _TestAppointment.PaidFees = Convert.ToDecimal(lbFees.Text);
                _TestAppointment.CreatedByUserId = clsGlobal.CurrentUser.UserId;

                if (_TestAppointment.Save())
                {
                    _Mode = enMode.Update;
                    MessageBox.Show("Data Saved Successfully.");
                }
                else
                {
                    MessageBox.Show("Error: Data Is not Saved Successfully.");
                }

                _ChangeEnable(false);
            }
        }
    }
}
