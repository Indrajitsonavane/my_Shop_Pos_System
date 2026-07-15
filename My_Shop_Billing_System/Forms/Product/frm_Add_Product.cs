using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System.Forms.Product
{
    public partial class frm_Add_Product : Form
    {
        public frm_Add_Product()
        {
            InitializeComponent();
        }

        private void frm_Add_Product_Load(object sender, EventArgs e)
        {

        }

        private void btn_Genrate_Barcode_Click(object sender, EventArgs e)
        {
            Forms.Brcode.frm_Barcode_Genration obj = new Brcode.frm_Barcode_Genration();
            obj.Show();
            
        }

       
    }
}
