using My_Shop_Billing_System.Forms.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace My_Shop_Billing_System.controller
{
    internal class cls_product
    {
       public int inseart_product(string query)
        {
            try
            {
                Model.cls_execute_function.Excuteint(query);
            }
            catch (Exception)
            {

                throw;
            }

            return 0;
        }

       

    }
}
