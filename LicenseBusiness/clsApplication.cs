using System;
using D = LicenseData.clsApplicationData;

namespace LicenseBusiness
{
    public partial class clsApplication
    {
        public static int GetActiveAppID(int personId, enLicenseClass licenseClass)
        {
            return D.GetActiveAppID(personId, (byte)licenseClass);
        }
        public bool IsLicenseIssued()
        {
            return D.IsLicenseIssued(ID);
        }
        bool _Add()
        {
            ID = D.Add((byte)Status, ApplicantPersonID,
                CreatedByUserID, (byte)Type, Fees, Date, LastStatusDate);
            return ID != -1;
        }
        public virtual bool Save()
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
        public bool Delete()
        {
            return D.Delete(ID);
        }
        public bool ChangeStatus(enStatus applicationStatus)
        {
            return D.ChangeStatus(ID, (byte)applicationStatus);
        }
        static public clsApplication Find(int id)
        {
            byte status = 0;
            byte type = 0;
            int applicantPersonID = -1;
            int createdByUserID = -1;
            decimal fees = 0m;
            DateTime date = new DateTime(2000, 01, 01);
            DateTime lastStatusDate = new DateTime(2000, 01, 01);

            if (D.Find(id, ref status, ref applicantPersonID,
                ref createdByUserID, ref type, ref fees, ref date, ref lastStatusDate))
            {
                return new clsApplication(id, (enStatus)status, applicantPersonID,
                    createdByUserID, (enAppType)type, fees, date, lastStatusDate);
            }
            else
            {
                return null;
            }
        }
        public clsApplication()
        {
            ID = -1;
            Status = enStatus.New;
            ApplicantPersonID = -1;
            CreatedByUserID = -1;
            Fees = 0m;
            Type = enAppType.NewLocalDLicense;
            Date = new DateTime(2000, 01, 01);
            LastStatusDate = new DateTime(2000, 01, 01);

            _Mode = enMode.AddNew;
        }
        public clsApplication(int id, enStatus status, int applicantPersonID,
            int createdByUserID, enAppType type, 
            decimal fees,DateTime date, DateTime lastStatusDate)
        {
            ID = id;
            Status = status;
            ApplicantPersonID = applicantPersonID;
            ApplicantPersonInfo = clsPerson.Find(ApplicantPersonID);
            CreatedByUserID = createdByUserID;
            CreatedByUserInfo = clsUser.Find(CreatedByUserID);
            Fees = fees;
            Type = type;
            TypeInfo = clsApplicationType.Find(type);
            Date = date;
            LastStatusDate = lastStatusDate;

            _Mode = enMode.Update;
        }
        protected enum enMode { AddNew = 0, Update }
        public enum enStatus { New = 1, Cancel, Complet }
        protected enMode _Mode;
        public int ID { get; set; }
        public int ApplicantPersonID { get; set; }
        public clsPerson ApplicantPersonInfo;
        public int CreatedByUserID { get; set; }
        public clsUser CreatedByUserInfo;
        public decimal Fees { get; set; }
        public enAppType Type { get; set; }
        public clsApplicationType TypeInfo;
        public enStatus Status { get; set; }
        public string StatusName
        {
            get
            {
                switch(Status)
                {
                    case enStatus.New:
                        return "New";
                    case enStatus.Cancel:
                        return "Cancel";
                    default:
                        return "Complet";
                }
            }
        }
        public DateTime Date { get; set; }
        public DateTime LastStatusDate { get; set; }
    }
}
