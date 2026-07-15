using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop_Billing_System.Model
{
    internal class cls_execute_function
    {
        private static DataTable Data_read(string query)
        {
            DataTable dt =new DataTable();

            Model.cls_connection.Con_Open();
            
            SqlCommand cmd = new SqlCommand( query , Model.cls_connection.Con);

            SqlDataReader dr = cmd.ExecuteReader();

            return dt;
        }
    }
}
