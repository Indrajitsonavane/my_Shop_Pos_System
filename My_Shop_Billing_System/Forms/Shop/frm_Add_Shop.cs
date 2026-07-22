using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System.Forms.Shop
{
    public partial class frm_Add_Shop : Form
    {
        public frm_Add_Shop()
        {
            InitializeComponent();
        }

        private void tb_Shop_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            Helper.cls_helper.KeyPress_Only_Text(sender, e);

        }

        private void frm_Add_Shop_KeyPress(object sender, KeyPressEventArgs e)
        {
            Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }
    }
}
