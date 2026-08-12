using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System.Forms.POS
{
    public partial class frm_Add_Sales : Form
    {
        public frm_Add_Sales()
        {
            InitializeComponent();

        }
        int current_stock = 0;
        int bill_count = 1;
        
        void fill_data()
        {
            tb_Product_Name.Text = My_Shop_Billing_System.Helper.cls_global_search.product_name;
            current_stock =  Convert.ToInt16(My_Shop_Billing_System.Helper.cls_global_search.current_stock);
            tb_MRP.Text = My_Shop_Billing_System.Helper.cls_global_search.mrp.ToString();
            tb_Quantity.Text = "1";
            

        }
        private void frm_Add_Sales_Load(object sender, EventArgs e)
        {
         
            DataTable dt = Model.cls_execute_function.ExcuteDatatble("select Category_Id, Category_Name from Category_Details where Status = 1");

            tb_Recent_Bill.Text = Convert.ToString(My_Shop_Billing_System.Helper.cls_helper.Find_id("select max(Final_Bill) from Bill"));

            tb_Tot_Bills_Today.Text += Convert.ToString(Convert.ToInt16(tb_Tot_Bills_Today.Text) + Convert.ToInt16(bill_count) ); 

            //cmb_Category.DataSource = dt;
            //cmb_Category.DisplayMember = "Category_Name";
            //cmb_Category.ValueMember = "Category_Id";


        }
        private void btn_Submit_Click(object sender, EventArgs e)
        {

        }

        private void tb_Barcode_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = My_Shop_Billing_System.Model.cls_execute_function.ExcuteDatatble("\tselect prod.Product_Name , prod.Current_Stock , prod.MRP ,Barcode_Text from Product_Details as prod \r\n\tinner join\r\n\tBarcode bar on bar.Barcode_ID = prod.Barcode_id where Barcode_Text = '" + tb_Barcode.Text + "'");

            if (dt.Rows.Count > -1 && dt == null)
            {
                My_Shop_Billing_System.Helper.cls_global_search.product_name = dt.Rows[0]["Product_Name"].ToString();
                My_Shop_Billing_System.Helper.cls_global_search.current_stock = Convert.ToInt16(dt.Rows[0]["current_stock"]);
                My_Shop_Billing_System.Helper.cls_global_search.mrp = Convert.ToInt16(dt.Rows[0]["MRP"]);

                fill_data();
                fill_gread();
            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }



        }
        private DateTime lastKeyTime = DateTime.MinValue;
        private const int MaxIntervalMs = 10; // tune this for your scanner's speed

        private void tb_Barcode_KeyPress(object sender, KeyPressEventArgs e)
        {

            var now = DateTime.Now;
            var elapsed = (now - lastKeyTime).TotalMilliseconds;
            lastKeyTime = now;


            if (e.KeyChar == (char)Keys.Back)
            {
                e.Handled = true;
            }

            // Allow Enter (most scanners send Enter at the end) 
            if (e.KeyChar == (char)Keys.Return)
                return;

            // If the gap since the last keystroke is too long, it's a human -> block it
            if (elapsed > MaxIntervalMs)
            {
                e.Handled = true; // suppress the character
            }

        }

        private void tb_Barcode_Click(object sender, EventArgs e)
        {

        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {   
            bool flag = false;

            switch (keyData)
            {
                case Keys.F6:

                    this.Enabled = false;
                    flag = true;

                    Helper.frm_Search obj =new Helper.frm_Search(2);
                    obj.ShowDialog();

                    if (flag == true)
                    {
                        this.Enabled = true;
                    }
                    fill_data();
                    return true;

                //case Keys.F2:
                //    MessageBox.Show("New Bill");
                //    return true;

                //case Keys.F3:
                //    MessageBox.Show("Customer Search");
                //    return true;

            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void tb_Quantity_TextChanged(object sender, EventArgs e)
        {
           

            if(tb_Quantity.Text == "")
            {
                tb_Quantity.Text = "0";
            }
            fill_gread();


        }

        void fill_gread()
        {
            bool flag1 = true;
            int i = 0;
            double Qty = Convert.ToInt16(tb_Quantity.Text);

            double product_total = Convert.ToDouble(tb_Quantity.Text) * Convert.ToDouble(tb_MRP.Text);
            tb_Product_Total.Text = Convert.ToString(product_total);

            double Tot_Price = product_total;

            if (tb_Product_Name.Text != "" && tb_Product_Total.Text != "" && tb_Recent_Bill.Text != "")
            {
                for (i = 0; i <= dgv_bill.Rows.Count - 1; i++)
                {
                    if (tb_Product_Name.Text == Convert.ToString(dgv_bill.Rows[i].Cells[0].Value))
                    {
                        int rowIndex = dgv_bill.CurrentRow.Index;

                        dgv_bill.Rows[i].Cells[1].Value = Qty;
                        Tot_Price = Convert.ToDouble(Qty) * Convert.ToDouble(tb_MRP.Text);

                        dgv_bill.Rows[i].Cells[1].Value = Qty;
                        dgv_bill.Rows[i].Cells[3].Value = Tot_Price;

                        dgv_bill.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Aqua;

                        flag1 = false;

                    }
                }
                if (flag1 != false)
                {
                    dgv_bill.Rows.Add(tb_Product_Name.Text, tb_Quantity.Text, tb_MRP.Text, tb_Product_Total.Text);

                }
            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }

            tb_Product_Name.Text = "";
            tb_Product_Total.Text = "";
            //tb_Quantity.Text = "";
            tb_MRP.Text = "";
            tb_Barcode.Text = "";

        }

        private void tb_Product_Total_TextChanged(object sender, EventArgs e)
        {
        }

        private void tb_MRP_TextChanged(object sender, EventArgs e)
        {

        

        }

        private void tb_Product_Name_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
