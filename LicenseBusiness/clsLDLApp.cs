using LicenseData;
using System;
using System.Data;
using D = LicenseData.clsLDLAppData;

namespace LicenseBusiness
{
    public class clsLDLApp:clsApplication
    {
        public static int GetLicenseID(int lDLAppId)
        {
            return D.GetLicenseId(lDLAppId);
        }
        public bool IsThereAnActiveScheduledTest(enTestType testType)
        {
            return D.IsThereAnActiveScheduledTest(LDLAppID, (byte)testType);
        }
        public int GetTestTrials(enTestType testType)
        {
            return D.GetTestTrials(LDLAppID, (byte)testType);
        }
        public bool DoesPaassedTestType(enTestType testType)
        {
            return D.IsPaassedTestType(LDLAppID, (byte)testType);
        }
        public int GetLastTestAppointmentID(enTestType testType)
        {
            return D.GetLastTestAppointmentID(LDLAppID, (byte)testType);
        }
        static public DataTable GetAll()
        {
            return D.GetAll();
        }
        public DataTable GetAllTestAppointment(enTestType testType)
        {
            return clsTestAppointment.GetAllTestAppointment(LDLAppID, testType);
        }
        static public bool Delete(int lDLAppId)
        {
            return D.Delete(lDLAppId);
        }
        static public short GetPassedTests(int lDLAppId)
        {
            return D.GetPassedTests(lDLAppId);
        }
        public short GetPassedTests()
        {
            return D.GetPassedTests(LDLAppID);
        }
        public static new clsLDLApp Find(int lDLAppId)
        {
            byte licenseClassId = 0;
            int applicationId = -1;

            if (D.Find(lDLAppId, ref applicationId, ref licenseClassId))
            {
                byte applicationStatus = 0;
                byte appliactionTypeID = 0;
                int applicantPersonID = -1;
                int createdByUserID = -1;
                decimal paidFees = 0m;
                DateTime applicationDate = new DateTime(2000, 01, 01);
                DateTime lastStatusDate = new DateTime(2000, 01, 01);

                if (clsApplicationData.Find(applicationId, ref applicationStatus,
                    ref applicantPersonID, ref createdByUserID, ref appliactionTypeID,
                    ref paidFees, ref applicationDate, ref lastStatusDate))
                {
                    return new clsLDLApp(lDLAppId, applicationId, (enLicenseClass)licenseClassId,
                       (enStatus)applicationStatus, applicantPersonID, createdByUserID,
                       (enAppType)appliactionTypeID, paidFees, applicationDate, lastStatusDate);
                }
                else
                    return null;
            }
            else
            {
                return null;
            }

        }
        bool _Add()
        {
            LDLAppID = D.Add(ID, (byte)LicenseClass);
            return LDLAppID != -1;
        }
        public bool _Update()
        {
            return D.Update(LDLAppID, ID, (byte)LicenseClass);
        }
        public override bool Save()
        {
            base._Mode = (clsApplication.enMode)_Mode;

            if(!base.Save())
            {
                return false;
            }
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_Add())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else return false;

                case enMode.Update:  return _Update();
            }

            return false;
        }
        public clsLDLApp() : base()
        {
            LDLAppID = -1;
            LicenseClass = 0;

            _Mode = enMode.AddNew;
        }
        clsLDLApp(int lDLAppID, int applicationId, enLicenseClass licenseClass, 
            enStatus applicationstatus, int applicantPersonID, int createdByUserID,
            enAppType applicationTypeId,  decimal paidFees, DateTime applicationDate,
            DateTime lastStatusDate) : base(applicationId, applicationstatus, applicantPersonID,
            createdByUserID, applicationTypeId, paidFees, applicationDate, lastStatusDate)
        {
            LDLAppID = lDLAppID;
            LicenseClass = licenseClass;
            LicenseClassInfo = clsLicenseClass.Find(licenseClass);

            _Mode = enMode.Update;
        }
        new enMode _Mode;
        public int LDLAppID { get; set; }
        public enLicenseClass LicenseClass { get; set; }
        public clsLicenseClass LicenseClassInfo;
    }
}
