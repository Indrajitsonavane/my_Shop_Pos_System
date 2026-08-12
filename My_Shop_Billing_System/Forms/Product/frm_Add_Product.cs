using System;
using System.Data;
using System.Windows.Forms;
using static My_Shop_Billing_System.Helper.cls_helper;

namespace My_Shop_Billing_System.Forms.Product
{
    public partial class frm_Add_Product : Form
    {
        public frm_Add_Product()
        {
            InitializeComponent();
            //this.KeyPreview = true;
            //this.KeyDown += frm_Add_Product_KeyDown;

        }

        private void frm_Add_Product_Load(object sender, EventArgs e)
        {

            btn_Genrate_Barcode.Enabled = true;
            JsonHelper.Loaditems(cmb_Unit , "json/units.json");

            tb_Product_ID.Text = Convert.ToString(My_Shop_Billing_System.Helper.cls_helper.Auto_Incr("Product_Details", "Product_ID", 1));

            DataTable dt = Model.cls_execute_function.ExcuteDatatble("select Category_Id, Category_Name from Category_Details where Status = 1");

            cmb_Category.DataSource = dt;
            cmb_Category.DisplayMember = "Category_Name";
            cmb_Category.ValueMember = "Category_Id";

            DataTable dt1 = Model.cls_execute_function.ExcuteDatatble("select Supplier_ID, Supplier_Name from Supplier_Details where Status = 1");

            cmb_supplier_Name.DataSource = dt1;
            cmb_supplier_Name.DisplayMember = "Supplier_Name";
            cmb_supplier_Name.ValueMember = "Supplier_ID";

        }

        int cat_id = 0;
        int sup_id = 0;
        int bar_id = 0;


        private void btn_Submit_Click(object sender, EventArgs e)
        {
            int i = 0;

            for (i = 0; i <= dgv_add_product.Rows.Count -1 ; i++)
            {
                Model.cls_execute_function.Excuteint("insert into Product_Details " +
                " (Product_ID , Category_ID ,  Supplier_ID , Barcode_id, Product_Name , Purchase_price ,  Sale_Price , Current_Stock , Unit , MRP , RegDate)" +
                " values ('" + dgv_add_product.Rows[i].Cells[0].Value + "' " +
                ", '" + cat_id + "' " +
                ", '" + sup_id + "' " +
                ", '" + bar_id + "' " +
                ", '" + dgv_add_product.Rows[i].Cells[1].Value + "' " +
                ", '" + dgv_add_product.Rows[i].Cells[3].Value + "' " +
                ", '" + dgv_add_product.Rows[i].Cells[4].Value + "' " +
                ", '" + dgv_add_product.Rows[i].Cells[5].Value + "' " +
                ", '" + dgv_add_product.Rows[i].Cells[6].Value + "' " +
                ", '" + dgv_add_product.Rows[i].Cells[7].Value + "' " +
                ", '" + dtp_Product_Date.Value +"')");


            }

            MessageBox.Show("save", "save successful", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            dgv_add_product.Rows.Clear();
        }


        private void btn_Add_Click(object sender, EventArgs e)
        {
            int i = 0;
            bool flag = true, flag1 = true;

       
            if (tb_Product_ID.Text != "" && cmb_Category.Text != "" && tb_Product_Name.Text != "" && tb_Purchase_Price.Text != "" && tb_Sales_Prise.Text != "" && tb_Opening_Stock.Text != "" && tb_Barcode.Text != "")
            {
                cat_id = My_Shop_Billing_System.Helper.cls_helper.Find_id("select category_id from Category_Details where Category_Name = '" + cmb_Category.Text + "'");
                sup_id = My_Shop_Billing_System.Helper.cls_helper.Find_id("select supplier_id from Supplier_Details where Supplier_Name = '" + cmb_supplier_Name.Text + "'");
                bar_id = My_Shop_Billing_System.Helper.cls_helper.Find_id("select max(Barcode_ID) from Barcode");

                for (i = 0; i <= dgv_add_product.Rows.Count - 1; i++)
                {
                    if (tb_Product_Name.Text == Convert.ToString(dgv_add_product.Rows[i].Cells[1].Value))
                    {
                        MessageBox.Show("plase chack ", "The item alredy added", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        flag1 = false;
                        flag = false;
                    }
                }
                if (flag1 != false)
                {
                    dgv_add_product.Rows.Add(tb_Product_ID.Text, tb_Product_Name.Text, cmb_Category.Text, tb_Purchase_Price.Text, tb_Sales_Prise.Text, tb_Opening_Stock.Text, cmb_Unit.Text, tb_MRP.Text, tb_Barcode.Text);
                
                }

                if (flag != false)
                {
                    tb_Product_ID.Text = Convert.ToString(Convert.ToInt16(dgv_add_product.Rows[i].Cells[0].Value) + 1);
                }
            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }


            cmb_Category.SelectedIndex = -1;
            cmb_Unit.SelectedIndex = -1;
            cmb_supplier_Name.SelectedIndex = -1;
            tb_Product_Name.Text = "";
            tb_Purchase_Price.Text = "";
            tb_Sales_Prise.Text = "";
            tb_Opening_Stock.Text = "";
            tb_Barcode.Text = "";
            tb_MRP.Text = "";


        }

       
        private void tb_Product_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Text(sender, e);
        }

        private void tb_Purchase_Price_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void tb_Sales_Prise_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void tb_MRP_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        //private void dgv_add_product_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (dgv_add_product.Rows.Count > -1)
        //    {
        //        dgv_add_product.Rows.RemoveAt(e.RowIndex);
        //        My_Shop_Billing_System.Helper.cls_helper.ResetControls(this);
        //    }

        //}

        private void btn_Add_KeyDown(object sender, KeyEventArgs e)
        {


        }

        private void btn_Genrate_Barcode_Click(object sender, EventArgs e)
        {
            if (tb_Product_ID.Text != "" && cmb_Category.Text != "" && tb_Product_Name.Text != "" )
            {

                this.Enabled = false;

                Forms.Brcode.frm_Barcode_Genration obj = new Brcode.frm_Barcode_Genration(tb_Product_Name.Text ,Convert.ToInt16(tb_Product_ID.Text));
                obj.Show();


                My_Shop_Billing_System.Helper.cls_helper obj1 = new My_Shop_Billing_System.Helper.cls_helper();

                if (obj1.flag_barcode == true)
                {
                    this.Enabled = true;
                }


                tb_Barcode.Text = My_Shop_Billing_System.Helper.cls_helper.barcode_text;
                
            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }

        }

        private void tb_Barcode_TextChanged(object sender, EventArgs e)
        {
           // btn_Genrate_Barcode.Enabled = false;
        }

        private DateTime lastKeyTime = DateTime.MinValue;
        private const int MaxIntervalMs = 5; // tune this for your scanner's speed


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
            if (e.KeyChar == (char)Keys.Return )
                return;

            // If the gap since the last keystroke is too long, it's a human -> block it
            if (elapsed > MaxIntervalMs)
            {
                e.Handled = true; // suppress the character
            }
        }



        //private void frm_Add_Product_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyCode == Keys.Enter)
        //    {

        //        e.Handled = true;
        //        e.SuppressKeyPress = true;

        //        btn_Add.PerformClick();

        //    }
        //}
    }
}
