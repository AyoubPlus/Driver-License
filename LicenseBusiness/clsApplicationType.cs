using System.Data;
using D = LicenseData.clsApplicationTypeData;

namespace LicenseBusiness
{
    public enum enAppType
    {
        NewLocalDLicense = 1, 
        RenewLocalDLicense, 
        ReplaceLocalDLicenseForLost,
        ReplaceLocalDLicenseForDamage,
        ReleaseDetainedDLicense,
        NewInternationalDLicense, 
        RetakeTest
    }
    public class clsApplicationType
    {
        static public clsApplicationType Find(enAppType appType)
        {
            string title = "";
            decimal Fees = 0m;

            if (D.Find((byte)appType, ref title, ref Fees))
            {
                return new clsApplicationType(appType, title, Fees);
            }
            else
            {
                return null;
            }
        }
        bool _Update()
        {
            return D.Update((byte)AppType, Name, Fees);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    return true;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }
        static public string GetName(enAppType appType)
        {
            return D.GetName((byte)appType);
        }
        static public decimal GetFees(enAppType appType)
        {
            return D.GetFees((byte)appType);
        }
        static public DataTable GetAll()
        {
            return D.GetAll();
        }
        public clsApplicationType()
        {
            AppType = enAppType.NewLocalDLicense;
            Name = "";
            Fees = 0m;

            _Mode = enMode.AddNew;
        }
        clsApplicationType(enAppType appType, string name, decimal fees)
        {
            AppType = appType;
            Name = name;
            Fees = fees;

            _Mode = enMode.Update;
        }
        enum enMode { AddNew = 0, Update }
        enMode _Mode;
        public enAppType AppType { get; set; }
        public string Name { get; set; }
        public decimal Fees { get; set; }
    }
}
