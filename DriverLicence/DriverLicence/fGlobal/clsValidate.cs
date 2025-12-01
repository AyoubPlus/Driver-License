using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Driver_License.fGlobal
{
    internal class clsValidate
    {
        public static bool ValidateEmptyText(object sender, ErrorProvider ep)
        {
            TextBox txtBox = sender as TextBox;

            if (string.IsNullOrEmpty(txtBox.Text))
            {
                ep.SetError(txtBox, "This Filed Should Not Be Empty");
                return false;
            }
            else
            {
                ep.SetError(txtBox, "");
                return true;
            }
        }
        public static bool ValidateValue(object sender, ErrorProvider ep,
            bool IsValid, string message = "")
        {
            TextBox txtBox = sender as TextBox;
            if(!IsValid)
            {
                ep.SetError(txtBox, message);
                return false;
            }
            if (string.IsNullOrEmpty(txtBox.Text))
            {
                ep.SetError(txtBox, "This Filed Should Not Be Empty");
                return false;
            }
            else
            {
                ep.SetError(txtBox, "");
                return true;
            }
        }
        public static bool ValidateEmail(string emailAddress)
        {
            var pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(emailAddress);
        }
        public static bool ValidateDecimal(string DecimalText)
        {
            var pattern = @"^[0-9]+.[0-9]*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(DecimalText);
        }

    }
}
