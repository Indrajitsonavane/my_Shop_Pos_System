using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;

namespace My_Shop_Billing_System.Model
{
  internal class cls_execute_function
    {
        
        public static DataTable ExcuteDatatble(string query)      //get data      
        {

                DataTable dt = new DataTable();
           
                SqlDataAdapter adpter = new SqlDataAdapter(query, Model.cls_connection.Con);

                adpter.Fill(dt);         
                return dt;
        }


        public static int Excuteint(string query)                       //insret data
        {
            int Result = 0;
            
            Model.cls_connection.Con.Open();

            SqlCommand cmd = new SqlCommand(query, Model.cls_connection.Con);

            Result = Convert.ToInt32(cmd.ExecuteScalar());

            Model.cls_connection.Con.Close();
  
            return Result;

        }
    }
}
