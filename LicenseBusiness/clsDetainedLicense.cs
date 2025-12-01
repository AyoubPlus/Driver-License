using LicenseData;
using System;
using System.ComponentModel;
using System.Data;
using D = LicenseData.clsDetainedLicenseData;

namespace LicenseBusiness
{
    public class clsDetainedLicense
    {
        public bool Release()
        {
            return D.Release(LicenseID, ReleasedByUserID, ReleaseApplicationID);
        }
        public static DataTable GetAllDetainedLicenses()
        {
            return D.GetAllDetainedLicenses();
        }
        public bool ReleaseDetainedLicense()
        {
            return D.ReleaseDetainedLicense(LicenseID);
        }
        public static clsDetainedLicense FindByLicenseID(int licenseID)
        {
            int detainID = -1;
            DateTime detainDate = new DateTime(2000, 01, 01); ;
            decimal fineFees = 0m;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime releaseDate = new DateTime(2000, 01, 01);
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            if (D.Find(ref detainID, licenseID, ref detainDate, ref fineFees,
                ref createdByUserID, ref isReleased, ref releaseDate, ref releasedByUserID,
                ref releaseApplicationID))
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees,
                createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }
            else
            {
                return null;
            }
        }
        public static clsDetainedLicense FindByDetainID(int detainID)
        {
            int licenseID = -1;
            DateTime detainDate = new DateTime(2000, 01, 01); ;
            decimal fineFees = 0m;
            int createdByUserID = -1;
            bool isReleased = false;
            DateTime releaseDate = new DateTime(2000, 01, 01);
            int releasedByUserID = -1;
            int releaseApplicationID = -1;

            if (D.Find(detainID,ref licenseID, ref detainDate, ref fineFees, 
                ref createdByUserID,ref isReleased, ref releaseDate, ref releasedByUserID,
                ref releaseApplicationID))
            {
                return new clsDetainedLicense(detainID, licenseID, detainDate, fineFees,
                createdByUserID, isReleased, releaseDate, releasedByUserID, releaseApplicationID);
            }
            else
            {
                return null;
            }
        }
        bool _Add()
        {
            DetainID = D.Add(LicenseID, FineFees, CreatedByUserID);
            return DetainID != -1;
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
        public clsDetainedLicense()
        {
            DetainID = -1;
            LicenseID = -1;
            DetainDate = new DateTime(2000,01,01);
            FineFees = -1;
            CreatedByUserID = -1;
            IsReleased = false;
            ReleaseDate = new DateTime(2000, 01, 01);
            ReleasedByUserID = -1;
            ReleaseApplicationID = -1;

            _Mode = enMode.AddNew;
        }
        clsDetainedLicense(int detainID, int licenseID, DateTime detainDate,
            decimal fineFees, int createdByUserID, bool isReleased, DateTime releaseDate, 
            int releasedByUserID, int releaseApplicationID)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            LicenseInfo = clsLicense.Find(licenseID);
            DetainDate = detainDate;
            FineFees = fineFees;
            CreatedByUserID = createdByUserID;
            IsReleased = isReleased;
            ReleaseDate = releaseDate;
            ReleasedByUserID = releasedByUserID;
            ReleaseApplicationID = releaseApplicationID;

            _Mode = enMode.Update;
        }
        enum enMode { AddNew, Update }
        enMode _Mode;
        public int DetainID { get; set; }
        public int LicenseID { get; set; }
        public clsLicense LicenseInfo;
        public DateTime DetainDate { get; set; }
        public Decimal FineFees { get; set; }
        public int CreatedByUserID { get; set; }
        public bool IsReleased { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int ReleasedByUserID { get; set; }
        public int ReleaseApplicationID { get; set; }
    }
}
/*
detainID            
licenseID           
detainDate          
fineFees            
createdByUserID     
isReleased          
releaseDate         
releasedByUserID    
releaseApplicationID

 */