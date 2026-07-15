using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace My_Shop_Billing_System.Model
{
    internal class cls_connection
    {
       private static string Conn = ConfigurationManager.ConnectionStrings["Connection"].ConnectionString;

        public static SqlConnection Con = new  SqlConnection(Conn);

        public static void Con_Open()
        {
            if (Con.State != ConnectionState.Open)
            {
                Con.Open();
            }

        }

        public static void Con_Close()
        {
            if (Con.State != ConnectionState.Closed)
            {
                Con.Close();

            }

        }


    }
}
