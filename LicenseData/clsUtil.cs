using System;
using System.Windows.Forms;
using System.IO;

namespace LicenseData
{
    internal class clsUtil
    {
        public static void ThrowException(Exception ex, string message = "")
        {
            if (message != "")
            {
                message = $"Data Access Layer: An error occurred while {message}, Error:";
            }

            string path = @"D:\Programming\Projects\Driver_License\LicenseData\Eroor.txt";
            File.AppendAllText(path, $"{message} {ex.Message}" + "\n");

            MessageBox.Show($"{message} {ex.Message} ", "Error", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
