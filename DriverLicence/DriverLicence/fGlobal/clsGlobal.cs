using LicenseBusiness;
using static Driver_License.fGlobal.clsUtil;

namespace Driver_License.fGlobal
{
    internal class clsGlobal
    {
        public static clsUser CurrentUser;
        public static bool SaveCredentialsToRegistry(string username, string password)
        {
            string valueName = "Credentials";

            string data = $"{username}#//#{password}";

            return SetValueInRegistry(valueName, data);
        }
        public static bool GetCredentialsFromRegistry(ref string username, ref string password)
        {
            bool isGotten = false;

            string valueName = "Credentials";

            string data = "";

            if(GetValueFromRegistry(valueName, ref data))
            {
                string[] Credentials = data.Split(new[] { "#//#" },
                    System.StringSplitOptions.RemoveEmptyEntries);
                username = Credentials[0];
                password = Credentials[1];
                isGotten =  true;
            }
            return isGotten;
        }
        public static bool DeleteCredentialsFromRegistry()
        {
            string valueName = "Credentials";
            return DeleteValueFromRegistry(valueName);
        }
    }
}
