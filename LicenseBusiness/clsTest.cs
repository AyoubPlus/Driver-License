using LicenseData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using D = LicenseData.clsTestData;

namespace LicenseBusiness
{
    public class clsTest
    {
        bool _Add()
        {
            TestId = D.Add(CreatedByUserId, Notes,  TestAppointmentId, TestResult);

            return TestId != -1;
        }
        bool _Update()
        {
            return D.Update(TestId, CreatedByUserId, TestAppointmentId,
                Notes, TestResult);
        }
        public bool Save()
        {

            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_Add())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _Update();
            }

            return false;
        }
        public bool Delete(int testId)
        {
            return D.Delete(testId);
        }
        static public clsTest Find(int testId)
        {
            int createdByUserId = -1, testAppointmentId = -1;
            bool testResult = false;
            string notes = "";

            if (D.Find(testId, ref createdByUserId, ref testAppointmentId,
                ref notes, ref testResult))
            {
                return new clsTest(testId, createdByUserId, notes, testAppointmentId,testResult);
            }
            else
            {
                return null;
            }
        }
        public clsTest()
        {
            TestId = -1;
            CreatedByUserId = -1;
            Notes = "";
            TestAppointmentId = -1;
            TestResult = false;
            _Mode = enMode.AddNew;
        }
        clsTest(int testId, int createdByUserId, string notes, int testAppointmentId,
            bool testResult)
        {
            TestId = testId;
            CreatedByUserId = createdByUserId;
            CreatedByUserInfo = clsUser.Find(createdByUserId);
            Notes = notes;
            TestAppointmentId = testAppointmentId;
            TestAppointmentInfo = clsTestAppointment.Find(testAppointmentId); ;
            TestResult = testResult;
            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update }
        enMode _Mode;
        public enum enTestCase { Failed = 0, Succed, NotTaken }
        public bool TestResult {  get; set; }
        public int TestId {  get; set; }    
        public int CreatedByUserId {  get; set; }
        public clsUser CreatedByUserInfo;
        public string Notes { get; set; }
        public int TestAppointmentId {  get; set; }
        public clsTestAppointment TestAppointmentInfo;
    }
}
