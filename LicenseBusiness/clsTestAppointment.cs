using System;
using System.Data;
using D = LicenseData.clsTestAppointmentData;

namespace LicenseBusiness
{
    public class clsTestAppointment
    {
        public static bool IsAppointmentLocked(int testAppointmentId)
        {
            return D.IsAppointmentLocked(testAppointmentId);
        }
        public static DataTable GetAllTestAppointment(int lDlAppId,
            enTestType testType)
        {
            return D.GetAllTestAppointment(lDlAppId, (byte)testType);
        }
        bool _Add()
        {
            TestAppointmentId = D.Add((byte)TestType, LDLAppId, AppointmentDate, PaidFees,
                CreatedByUserId, IsLocked, RetakeTestApplicationId);

            return TestAppointmentId != -1;
        }
        bool _Update()
        {
            return D.Update(TestAppointmentId, (byte)TestType, LDLAppId, AppointmentDate,
                PaidFees, CreatedByUserId, IsLocked);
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
        public bool Delete(int testAppointmentId)
        {
            return D.Delete(testAppointmentId);
        }
        static public clsTestAppointment Find(int testAppointmentId)
        {
            byte testTypeId = 0;
            int lDLAppId = -1, createdByUserId = -1, retakeTestApplicationId = -1;
            DateTime appointmentDate = DateTime.Now;
            decimal paidFees = 0;
            bool isLocked = true; 

            if (D.Find(testAppointmentId, ref testTypeId, ref lDLAppId, ref appointmentDate,
                ref paidFees, ref createdByUserId, ref isLocked, ref retakeTestApplicationId))
            {
                return new clsTestAppointment(testAppointmentId, (enTestType)testTypeId,
                    lDLAppId, appointmentDate,  paidFees, createdByUserId, isLocked,
                    retakeTestApplicationId);
            }
            else
            {
                return null;
            }
        }
        public clsTestAppointment()
        {
            TestAppointmentId = -1;
            TestType = enTestType.Vision;
            LDLAppId = -1;
            AppointmentDate = new DateTime(2000, 1, 1);
            PaidFees = 0;
            CreatedByUserId = -1;
            IsLocked = false;
            RetakeTestApplicationId = -1;

            _Mode = enMode.AddNew;
        }
        clsTestAppointment(int testAppointmentId, enTestType testType, int lDLAppId,
            DateTime appointmentDate, decimal paidFees, int createdByUserId,
            bool isLocked, int retakeTestApplicationId)
        {
            TestAppointmentId = testAppointmentId;
            TestType = testType;
            TestTypeInfo = clsTestType.Find(testType);
            LDLAppId = lDLAppId;
            LDLAppInfo = clsLDLApp.Find(lDLAppId);
            AppointmentDate = appointmentDate;
            PaidFees = paidFees;
            CreatedByUserId = createdByUserId;
            CreatedByUserInfo = clsUser.Find(createdByUserId);
            IsLocked = isLocked;
            RetakeTestApplicationId = retakeTestApplicationId;
            RetakeTestApplicationInfo = clsApplication.Find(retakeTestApplicationId);
            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update }
        enMode _Mode;
        public int TestAppointmentId { get; set; }
        public enTestType TestType {  get; set; }
        public clsTestType TestTypeInfo;
        public int LDLAppId { get; set; }
        public clsLDLApp LDLAppInfo;
        public DateTime AppointmentDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserId { get; set; }
        clsUser CreatedByUserInfo;
        public bool IsLocked { get; set; }
        public int RetakeTestApplicationId { get; set; }
        public clsApplication RetakeTestApplicationInfo;
    }
}
/*
TestAppointmentId 
TestTypeId  
LDLAppId 
AppointmentDate 
PaidFees  
CreatedByUserId 
IsLocked  
RetakeTestApplicationId
*/