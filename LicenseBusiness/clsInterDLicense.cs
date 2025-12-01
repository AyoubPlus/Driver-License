using LicenseData;
using System;
using System.Data;
using D = LicenseData.clsInterDLicenseData;

namespace LicenseBusiness
{
    public class clsInterDLicense : clsApplication
    {
        public static DataTable GetAll()
        {
            return D.GetAll();
        }
        static new public clsInterDLicense Find(int id)
        {
            int internationalLicenseID = -1;
            int driverID = -1;
            int issuedUsingLocalLicenseID = -1;
            int applicationId = -1;
            DateTime issueDate = new DateTime(2000, 01, 01);
            DateTime expirationDate = new DateTime(2000, 01, 01);
            bool isActive = true;

            if (D.Find(internationalLicenseID, ref driverID, ref issuedUsingLocalLicenseID,
                ref issueDate, ref expirationDate, ref isActive, ref applicationId))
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
                    return new clsInterDLicense(internationalLicenseID, driverID,
                        issuedUsingLocalLicenseID, issueDate, expirationDate, isActive, 
                        applicationId, (enStatus)applicationStatus, applicantPersonID,
                        createdByUserID, (enAppType)appliactionTypeID, paidFees,applicationDate, lastStatusDate);
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }

        }
        bool _Add()
        {
            InterID = D.Add(DriverID, IssuedUsingLocalLicenseID, IssueDate,
                ExpirationDate, IsActive, base.ID, CreatedByUserID);
            return InterID != -1;
        }
        public override bool Save()
        {
            base._Mode = _Mode;
            if (!base.Save())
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

                case enMode.Update: return true;
            }

            return false;
        }
        public clsInterDLicense()
        {
            InterID = -1;
            DriverID = -1;
            IssuedUsingLocalLicenseID = -1;
            IssueDate = new DateTime(2000,01,01);
            ExpirationDate = new DateTime(2000, 01, 01);
            IsActive = true;

            _Mode = enMode.AddNew;
        }
        clsInterDLicense(int interID, int driverID,
            int issuedUsingLocalLicenseID, DateTime issueDate, DateTime expirationDate,
            bool isActive, int applicationId, enStatus applicationstatus, int applicantPersonID,
            int createdByUserID, enAppType applicationTypeId, decimal paidFees,
            DateTime applicationDate,DateTime lastStatusDate) : 
            base(applicationId, applicationstatus, applicantPersonID,
            createdByUserID, applicationTypeId, paidFees, applicationDate, lastStatusDate)
        {
            InterID = interID;
            DriverID = driverID;
            IssuedUsingLocalLicenseID = issuedUsingLocalLicenseID;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;

            _Mode = enMode.Update;
        }
        new enMode _Mode;

        public int InterID { get; set; }
        public int DriverID { get; set; }
        public int IssuedUsingLocalLicenseID { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
