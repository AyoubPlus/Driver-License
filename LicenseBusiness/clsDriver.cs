using LicenseData;
using System;
using System.Data;
using D = LicenseData.clsDriverData;

namespace LicenseBusiness
{
    public class clsDriver
    {
        public static int GetClass3DriverLicesneID(int driverID)
        {
            return D.GetClass3DriverLicesneID(driverID);
        }
        public static DataTable GetAllDrivers()
        {
            return D.GetAllDrivers();
        }
        bool _Add()
        {
            DriverID = D.Add(PersonID, CreatedByUserID, CreatedDate);
            return DriverID != -1;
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
                    return true;
            }

            return false;
        }
        public static clsDriver Find(int driverID)
        {
            int personID = -1, createdByUserID = -1;
            DateTime createdDate = new DateTime(2000, 01, 01);

            if(D.Find(driverID,ref personID,ref createdByUserID,ref createdDate))
            {
                return new clsDriver(driverID, personID, createdByUserID, createdDate);
            }
            else
            {
                return null;
            }
        }
        public clsDriver()
        {
            DriverID = -1;
            PersonID = -1;
            CreatedByUserID = -1;
            CreatedDate = new DateTime(2000, 01, 01);

            _Mode = enMode.AddNew;
        }
        public clsDriver(int driverID, int personID, int createdByUserID,
            DateTime createdDate)
        {
            DriverID = driverID;
            PersonID = personID;
            PersonInfo = clsPerson.Find(personID);
            CreatedByUserID = createdByUserID;
            CreatedByUserInfo = clsUser.Find(createdByUserID);
            CreatedDate = createdDate;

            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update };
        enMode _Mode;
        public int DriverID { get; set; }
        public int PersonID { get; set; }
        public clsPerson PersonInfo;
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo;
        public DateTime CreatedDate { get; set; }
    }
}