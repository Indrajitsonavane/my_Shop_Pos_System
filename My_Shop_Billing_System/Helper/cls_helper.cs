using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System.Helper
{
    internal class cls_helper
    {
        private static void KeyPress_Only_Numric(object sender, KeyPressEventArgs e) // KEYPRESS 
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back))
            {
                e.Handled = true;
            }
        }
        private static void KeyPress_Only_Text(object sender, KeyPressEventArgs e)   // KEYPRESS 
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Space) || (e.KeyChar == (char)Keys.ShiftKey) || (e.KeyChar == (char)Keys.CapsLock)))
            {
                e.Handled = true;
            }
        }


        private static int Auto_Incr(string Table_Name, string ColName, int Spt) // AUTOINCRIMENT
        {
            Model.cls_connection.Con_Open();

            int Cnt = 0;

            SqlCommand Cmd = new SqlCommand();

            Cmd.Connection = Model.cls_connection.Con;
            Cmd.CommandText = "Select Count(*) From " + Table_Name + "";

            Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            if (Cnt > 0)
            {
                Cmd.Dispose();

                Cmd.Connection = Model.cls_connection.Con;
                Cmd.CommandText = "Select Max(" + ColName + ") From " + Table_Name + "";

                Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

                Cnt += 1;
            }
            else
            {
                Cnt = Spt;
            }

            Model.cls_connection.Con_Close();

            return Cnt;
        }
    }
}
