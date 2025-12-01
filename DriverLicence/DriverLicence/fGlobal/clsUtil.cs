using Microsoft.Win32;
using System;
using System.IO;
using System.Windows.Forms;

namespace Driver_License.fGlobal
{
    internal class clsUtil
    {
        public static bool SetValueInRegistry(string valueName, string data)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\YourSoftware";
            bool isSaved = false;
            try
            {
                Registry.SetValue(keyPath, valueName, data, RegistryValueKind.String);
                isSaved = true;
            }
            catch { }
            return isSaved;
        }
        public static bool GetValueFromRegistry(string valueName, ref string data)
        {
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\YourSoftware";
            bool isGotten = false;
            try
            {
                data = Registry.GetValue(keyPath, valueName, null) as string;
                if(data != null)
                {
                    isGotten = true;
                }
            }
            catch { }
            return isGotten;
        }
        public static bool DeleteValueFromRegistry(string valueName)
        {
            string keyPath = @"SOFTWARE\YourSoftware";
            bool isDeleted = false;
            try
            {
                using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.CurrentUser,
                    RegistryView.Registry64))
                {
                    using (RegistryKey key = baseKey.OpenSubKey(keyPath, true))
                    {
                        if (key != null)
                        {
                            key.DeleteValue(valueName);
                            isDeleted = true;
                        }
                    }
                }
            }
            catch { }
            return isDeleted;
        }
        public static bool CreateFolderIfNotExist(string FolderPath)
        {
            if (!Directory.Exists(FolderPath))
            {
                try
                {
                    // If it doesn't exist, create the folder
                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating folder: " + ex.Message);
                    return false;
                }
            }

            return true;

        }
        public static string GenerateGUID() => Guid.NewGuid().ToString();
        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            string fileName = sourceFile;
            FileInfo fi = new FileInfo(fileName);
            string extn = fi.Extension;
            return GenerateGUID() + extn;
        }
        public static bool CopyImageToProjectImagesFolder(ref string sourceFile)
        {
            string DestinationFolder = @"D:\Programming\Projects\Driver_License\Images\";

            if (!CreateFolderIfNotExist(DestinationFolder))
            {
                return false;
            }

            string destinationFile = DestinationFolder + ReplaceFileNameWithGUID(sourceFile);
            try
            {
                File.Copy(sourceFile, destinationFile, true);
            }
            catch (IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            sourceFile = destinationFile;

            return true;
        }
        public static void DeleteImageIfExist(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        public static void ThrowException(Exception ex, string message = "")
        {
            if (message != "")
            {
                message = $"Presentation Layer An error occurred while {message} ";
            }
            MessageBox.Show(message + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public static bool ShowResult(bool IsSucced, string message = "Saved")
        {
            if(IsSucced)
            {
                MessageBox.Show($"Data {message} Suucessfully");
                return true;
            }
            else
            {
                MessageBox.Show($"{message} Data Failed");
                return false;
            }
        }
        public static int IsStringContain(string str, char ch)
        {
            int count = 0;
            for(int i = 0;i< str.Length; i++)
            {
                if(ch == str[i])
                    count++;
            }
            return count;
        }
    }
}
