using LicenseData;
using System;
using System.Data;
using D = LicenseData.clsLicenseData;

namespace LicenseBusiness
{
    public class clsLicense
    {
        public static int GetID(int personID, enLicenseClass licenseClass)
        {
            return D.GetID(personID, (byte)licenseClass);
        }
        public int Detain(decimal fineFees, int createdByUserID)
        {
            clsDetainedLicense detainedLicense = new clsDetainedLicense();

            detainedLicense.DetainDate = DateTime.Now;
            detainedLicense.FineFees = fineFees;
            detainedLicense.CreatedByUserID = -1;

            if(detainedLicense.Save() && D.SetActive(LicenseID, false))
            {
                return detainedLicense.DetainID;
            }
            return -1;
        }
        static public DataTable GetAllLocalDriverLicenses(int applicantPersonID)
        {
            return D.GetAllLocalDriverLicenses(applicantPersonID);
        }
        static public DataTable GetAllInternationalDriverLicenses(int applicantPersonID)
        {
            return D.GetAllInternationalDriverLicenses(applicantPersonID);
        }
        public static clsLicense FindByAppID(int applicationID)
        {
            int licenseID = -1, driverID = -1, createdByUserID = -1;
            byte licenseClassID = 0, issueReasonID = 0;
            DateTime issueDate = new DateTime(2000, 01, 01);
            DateTime expirationDate = new DateTime(2000, 01, 01);
            string notes = "";
            decimal paidFees = 0m;
            bool isActive = true;
            if (D.Find(ref licenseID, applicationID, ref driverID, ref licenseClassID,
                ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive,
                ref issueReasonID, ref createdByUserID))
            {
                return new clsLicense(licenseID, applicationID, driverID,
                    (enLicenseClass)licenseClassID, issueDate, expirationDate, notes, paidFees,
                    isActive, (enLicenseIssueReason)issueReasonID, createdByUserID);
            }
            else
            {
                return null;
            }
        }
        public static clsLicense Find(int licenseID)
        {
            int applicationID = -1, driverID = -1, createdByUserID = -1;
            byte licenseClassID = 0, issueReasonID = 0;
            DateTime issueDate = new DateTime(2000, 01, 01);
            DateTime expirationDate = new DateTime(2000, 01, 01);
            string notes = "";
            decimal paidFees = 0m;
            bool isActive = true;
            if(D.Find(licenseID, ref applicationID, ref driverID, ref licenseClassID,
                ref issueDate, ref expirationDate, ref notes, ref paidFees, ref isActive,
                ref issueReasonID, ref createdByUserID))
            {
                return new clsLicense(licenseID, applicationID, driverID,
                    (enLicenseClass)licenseClassID, issueDate, expirationDate, notes, paidFees,
                    isActive, (enLicenseIssueReason)issueReasonID, createdByUserID);
            }
            else
            {
                return null;
            }
        }
        public int DriverActiveInterLicense()
        {
            return D.DriverActiveInterLicense(DriverID);
        }
        public bool IsDetained()
        {
            return D.IsDetained(LicenseID);
        }
        bool _Add()
        {
            LicenseID = clsLicenseData.Add(ApplicationID, DriverID, (byte)LicenseClass, IssueDate,
                ExpirationDate, Notes, PaidFees, IsActive, (byte)IssueReason, CreatedByUserID);
            return LicenseID != -1;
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
        public clsLicense()
        {
            LicenseID = -1;
            ApplicationID = -1;
            DriverID = -1;
            LicenseClass = 0;
            IssueDate = new DateTime(2000,01,01);
            ExpirationDate = new DateTime(2000, 01, 01);
            Notes = "";
            PaidFees = 0m;
            IsActive = true;
            IssueReason = enLicenseIssueReason.FirstTime;
            CreatedByUserID = -1;

            _Mode = enMode.AddNew;
        }
        public clsLicense(int licenseID, int applicationID, int driverID, enLicenseClass licenseClass,
            DateTime issueDate, DateTime expirationDate, string notes, decimal paidFees,
            bool isActive, enLicenseIssueReason issueReason, int createdByUserID)
        {
            LicenseID = licenseID;
            ApplicationID = applicationID;
            ApplicationInfo = clsApplication.Find(applicationID);
            DriverID = driverID;
            DriverInfo = clsDriver.Find(driverID);
            LicenseClass = licenseClass;
            LicenseClassInfo = clsLicenseClass.Find(licenseClass);
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            Notes = notes;
            PaidFees = paidFees;
            IsActive = isActive;
            IssueReason = issueReason;
            CreatedByUserID = createdByUserID;
            UserInfo = clsUser.Find(createdByUserID);

            _Mode = enMode.Update;
        }
        enum enMode { AddNew, Update}
        enMode _Mode;
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public clsApplication ApplicationInfo;
        public int DriverID { get; set; }
        public clsDriver DriverInfo;
        public enLicenseClass LicenseClass { get; set; }
        public clsLicenseClass LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsExpired
        {
            get
            {
                return DateTime.Compare(ExpirationDate, DateTime.Now) < 0;
            }
        }
        public string Notes { get; set; }
        public decimal PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enLicenseIssueReason IssueReason { get; set; }
        public string IssueReasonName
        {
            get
            {
                switch (IssueReason)
                {
                    case enLicenseIssueReason.FirstTime:
                        return "First Time";
                    case enLicenseIssueReason.Renew:
                        return "Renew";
                    case enLicenseIssueReason.Lost:
                        return "Replace For Lost";
                    default:
                        return "Replace For Damage";
                }
            }
        }
        public int CreatedByUserID { get; set; }
        public clsUser UserInfo;
    }
}