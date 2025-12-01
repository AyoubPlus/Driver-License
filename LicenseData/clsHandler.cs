using System;
using System.Data.SqlClient;

namespace LicenseData
{
    internal class clsHandler
    {
        static internal string Str(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                return (string)Ob;
            }
            else
            {
                return "";
            }
        }
        static internal bool Bool(object Ob)
        {
            bool value = false;

            if (Ob != DBNull.Value && Ob != null)
            {
                try
                {
                    value = Convert.ToBoolean(Ob);
                }
                catch(Exception ex)
                {
                    clsUtil.ThrowException(ex, $"{Ob} can not be converted To boolean");
                }
                return value;
            }
            else
            {
                return false;
            }
        }
        static internal short Short(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                return Convert.ToInt16(Ob);
            }
            else
            {
                return -1;
            }
        }
        static internal byte Byte(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                return Convert.ToByte(Ob);
            }
            else
            {
                return 2;
            }
        }
        static internal int Int(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                return Convert.ToInt32(Ob);
            }
            else
            {
                return -1;
            }
        }
        static internal DateTime Date(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                return (DateTime)Ob;
            }
            else
            {
                return DateTime.Now;
            }
        }
        static internal char Char(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                string Str = (string)Ob;
                return Str[0];
            }
            else
            {
                return 'M';
            }
        }
        static internal decimal Dec(object Ob)
        {
            if (Ob != DBNull.Value && Ob != null)
            {
                return Convert.ToDecimal(Ob);
            }
            else
            {
                return -1m;
            }
        }
        static internal void Str(SqlCommand Cmd, string Str, string Ob)
        {
            if (Ob != "")
            {
                Cmd.Parameters.AddWithValue(Str, Ob);
            }
            else
            {
                Cmd.Parameters.AddWithValue(Str, DBNull.Value);
            }
        }
        static internal void Int(SqlCommand Cmd, string Str, int Ob)
        {
            if (Ob != -1)
            {
                Cmd.Parameters.AddWithValue(Str, Ob);
            }
            else
            {
                Cmd.Parameters.AddWithValue(Str, DBNull.Value);
            }
        }
    }
}
