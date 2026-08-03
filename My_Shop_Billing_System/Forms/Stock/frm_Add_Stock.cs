using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System.Forms.Stock
{
    public partial class frm_Add_Stock : Form
    {
        public frm_Add_Stock()
        {
            InitializeComponent();
        }

        private void tb_Product_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Text(sender, e);
        }

        private void tb_Stock_ID_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void frm_Add_Stock_Load(object sender, EventArgs e)
        {

        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            int i = 0;
            bool flag = true, flag1 = true;

            if (tb_Stock_ID.Text != "" && tb_Product_Name.Text != "" && tb_Purchase_Price.Text != "" && tb_Sales_Prise.Text != "" && tb_QTY.Text != "" && cmb_Transaction_Type.Text != "")
            {
                for (i = 0; i <= dgv_Add_stock.Rows.Count - 1; i++)
                {
                    if (tb_Product_Name.Text == Convert.ToString(dgv_Add_stock.Rows[i].Cells[1].Value))
                    {
                        MessageBox.Show("plase chack ", "The item alredy added", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        flag1 = false;
                        flag = false;
                    }
                }
                if (flag1 != false)
                {
                    dgv_Add_stock.Rows.Add(tb_Stock_ID.Text, tb_Product_Name.Text, tb_Unit.Text, tb_Purchase_Price.Text, tb_Sales_Prise.Text, tb_MRP.Text, tb_QTY.Text, cmb_Transaction_Type.Text, tb_bill_No.Text);
                }

                if (flag != false)
                {
                    tb_Stock_ID.Text = Convert.ToString(Convert.ToInt16(dgv_Add_stock.Rows[i].Cells[0].Value) + 1);
                }
            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
        }

        private void tb_Product_Name_TextChanged(object sender, EventArgs e)
        {
            Forms.Helper.frm_Search obj = new Helper.frm_Search(1);
            obj.Show();
        }

        private void tb_Product_Name_MouseClick(object sender, MouseEventArgs e)
        {
            Forms.Helper.frm_Search obj = new Helper.frm_Search(1);
            obj.Show();
            fill_data();

        }

        private void tb_Product_Name_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Forms.Helper.frm_Search obj = new Helper.frm_Search(1);
            obj.Show();
            fill_data();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            Forms.Helper.frm_Search obj = new Helper.frm_Search(1);
            obj.Show();
            fill_data();
        }

        void fill_data()
        {
            tb_Product_Name.Text =   My_Shop_Billing_System.Helper.cls_global_search.product_name;
            tb_Unit.Text =           My_Shop_Billing_System.Helper.cls_global_search.unit;
            tb_Purchase_Price.Text = My_Shop_Billing_System.Helper.cls_global_search.Purchase_Price.ToString();
            tb_Sales_Prise.Text =    My_Shop_Billing_System.Helper.cls_global_search.sale_price.ToString();
            tb_MRP.Text =            My_Shop_Billing_System.Helper.cls_global_search.mrp.ToString();
        }
    }
}
