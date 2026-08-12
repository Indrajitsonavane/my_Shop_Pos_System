using My_Shop_Billing_System.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace My_Shop_Billing_System.Helper
{
    internal class  cls_helper
    {
        public static bool flag_L = false;

        public bool flag_barcode = true;

        public static string barcode_text = null;

        public static DataTable dt = null;

        public static int shop_id = 0;

        public static int User_Role = 0;

        public static string Username = "";




        public static void KeyPress_Only_Numric(object sender, KeyPressEventArgs e) // KEYPRESS 
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back))
            {
                e.Handled = true;
            }
        }
        public static void KeyPress_Only_Text(object sender, KeyPressEventArgs e)   // KEYPRESS 
        {
            if (!(Char.IsLetter(e.KeyChar) || (e.KeyChar == (char)Keys.Back) || (e.KeyChar == (char)Keys.Space) || (e.KeyChar == (char)Keys.ShiftKey) || (e.KeyChar == (char)Keys.CapsLock)))
            {
                e.Handled = true;
            }
        }


        public static int Auto_Incr(string Table_Name, string ColName, int Spt) // AUTOINCRIMENT
        {
            int Cnt = 0;
      
                Model.cls_connection.Con_Open();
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


        public static int Find_id(string quary)
        {
            int id = 0;

          
                Model.cls_connection.Con.Open();

                SqlCommand Cmd = new SqlCommand();

                Cmd.Connection = Model.cls_connection.Con;

                Cmd.CommandText = quary;

            object result = Cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    id = Convert.ToInt32(result);
                }

                Model.cls_connection.Con_Close();

       
            return id;
        }


       public static void ResetControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox txt)
                    txt.Clear();

                else if (c is ComboBox cmb)
                    cmb.SelectedIndex = -1;

                else if (c is CheckBox chk)
                    chk.Checked = false;

                else if (c is RadioButton rb)
                    rb.Checked = false;

                else if (c is DateTimePicker dtp)
                    dtp.Value = DateTime.Now;

                if (c.HasChildren)
                    ResetControls(c);
            }
        }


        public static class JsonHelper
        {
            public static void Loaditems(ComboBox cmb , string pat)
            {
                string path = Path.Combine(Application.StartupPath, pat);

                if (!File.Exists(path))
                {
                    MessageBox.Show(".json not found.");
                    MessageBox.Show(path);
                    return;
                }

                string json = File.ReadAllText(path);

                List<Bank> data = JsonSerializer.Deserialize<List<Bank>>(json);

                cmb.DataSource = data;
                cmb.DisplayMember = "Name";
                cmb.ValueMember = "Id";
                cmb.SelectedIndex = -1;
            }
        }




    }
}
