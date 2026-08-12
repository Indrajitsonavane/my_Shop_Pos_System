using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing.QrCode.Internal;

namespace My_Shop_Billing_System.Forms.Helper
{
    public partial class frm_Search : Form
    {
        int ret_Flag = 0;
        int cs = 0;


        public frm_Search(int flag )
        {
            ret_Flag = flag;
            InitializeComponent();
        }


        private void frm_Search_Load(object sender, EventArgs e)
        {
            dgv_Search.MultiSelect = false;
            dgv_Search.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void tb_Product_Name_TextChanged(object sender, EventArgs e)
        {

            if (ret_Flag == 1)
            {
              DataTable dt = My_Shop_Billing_System.Model.cls_execute_function.ExcuteDatatble("\t\tselect  Product_Name ,Purchase_price  , Sale_Price , Unit , Current_Stock , MRP  from Product_Details where Product_Name like '" + tb_Product_Name.Text + "'");

                dgv_Search.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                     cs = Convert.ToInt16(dt.Rows[0]["Current_Stock"]);
                }

               dt.Columns.RemoveAt(4);

                dgv_Search.Columns["Product_Name"].HeaderText = "Product Name";
                dgv_Search.Columns["Purchase_price"].HeaderText = "Purchase price";
                dgv_Search.Columns["Sale_Price"].HeaderText = "Sale Price";
                dgv_Search.Columns["Unit"].HeaderText = "Unit";
                dgv_Search.Columns["MRP"].HeaderText = "MRP";

            }
            else if (ret_Flag == 2)
            {
                DataTable dt = My_Shop_Billing_System.Model.cls_execute_function.ExcuteDatatble("\t\tselect  Product_Name ,Purchase_price  , Sale_Price , Unit , Current_Stock , MRP  from Product_Details where Product_Name like '%" + tb_Product_Name.Text + "%'");

                dgv_Search.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    cs = Convert.ToInt16(dt.Rows[0]["Current_Stock"]);
                }
                

                dt.Columns.RemoveAt(4);

                dgv_Search.Columns["Product_Name"].HeaderText = "Product Name";
                dgv_Search.Columns["Sale_Price"].HeaderText = "Sale Price";
                dgv_Search.Columns["Unit"].HeaderText = "Unit";
                dgv_Search.Columns["MRP"].HeaderText = "MRP";

            }


        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
        }

        private void dgv_Search_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           int index =  dgv_Search.CurrentRow.Index;

            My_Shop_Billing_System.Helper.cls_global_search.product_name =  dgv_Search.Rows[index].Cells["Product_Name"].Value.ToString();
            My_Shop_Billing_System.Helper.cls_global_search.Purchase_Price = Convert.ToInt16(dgv_Search.Rows[index].Cells["Purchase_price"].Value);
            My_Shop_Billing_System.Helper.cls_global_search.sale_price = Convert.ToInt16(dgv_Search.Rows[index].Cells["Sale_Price"].Value);
            My_Shop_Billing_System.Helper.cls_global_search.unit = dgv_Search.Rows[index].Cells["Unit"].Value.ToString();
            My_Shop_Billing_System.Helper.cls_global_search.current_stock = cs;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Enter:

                    int index = dgv_Search.CurrentRow.Index;

                    My_Shop_Billing_System.Helper.cls_global_search.product_name = dgv_Search.Rows[index].Cells["Product_Name"].Value.ToString();
                    My_Shop_Billing_System.Helper.cls_global_search.Purchase_Price = Convert.ToInt16(dgv_Search.Rows[index].Cells["Purchase_price"].Value);
                    My_Shop_Billing_System.Helper.cls_global_search.sale_price = Convert.ToInt16(dgv_Search.Rows[index].Cells["Sale_Price"].Value);
                    My_Shop_Billing_System.Helper.cls_global_search.unit = dgv_Search.Rows[index].Cells["Unit"].Value.ToString();
                    My_Shop_Billing_System.Helper.cls_global_search.current_stock = cs;
                    My_Shop_Billing_System.Helper.cls_global_search.mrp = Convert.ToInt16(dgv_Search.Rows[index].Cells["MRP"].Value);


                    this.Hide();

                    return true;

                    //case Keys.F3:
                    //    MessageBox.Show("Customer Search");
                    //    return true;

            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
     }
}
