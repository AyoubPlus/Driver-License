using Driver_License.fGlobal;
using DriverLicence.fApplication.fInterDrivingApp;
using DriverLicence.fApplication.fLocalDrivingApp;
using DriverLicence.fLogin;
using DriverLicence.fTest;
using LicenseBusiness;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DriverLicence
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            clsGlobal.CurrentUser = clsUser.Find(1);
            //Application.Run(new frmLocalDrivingAppList());
            //Application.Run(new frmInterDrivingAppList());
            Application.Run(new frmLogin());
        }
    }
}
