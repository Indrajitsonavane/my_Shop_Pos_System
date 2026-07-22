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

            JsonHelper.Loaditems(cmb_Unit , "json/units.json");

            tb_Product_ID.Text = Convert.ToString(Helper.cls_helper.Auto_Incr("Product_Details", "Product_ID", 1));

            DataTable dt = Model.cls_execute_function.ExcuteDatatble("select Category_Id, Category_Name from Category_Details where Status = 1");

            cmb_Category.DataSource = dt;
            cmb_Category.DisplayMember = "Category_Name";
            cmb_Category.ValueMember = "Category_Id";

            DataTable dt1 = Model.cls_execute_function.ExcuteDatatble("select Supplier_ID, Supplier_Name from Supplier_Details where Status = 1");

            cmb_supplier_Name.DataSource = dt1;
            cmb_supplier_Name.DisplayMember = "Supplier_Name";
            cmb_supplier_Name.ValueMember = "Supplier_ID";

        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            string catq = "select category_id from Category_Details where Category_Name = '" + cmb_Category.Text + "'\r\n";
            string supq = "select supplier_id from Supplier_Details where Supplier_Name = '" + cmb_supplier_Name.Text + "'";

            string query = "insert into Product_Details " +
                " (Product_ID , Category_ID ,  Supplier_ID , Product_Name , Purchase_price ,  Sale_Price , Opening_Stock , Unit , MRP , RegDate)" +
                " values ()";


            controller.cls_product obj = new controller.cls_product();
            // obj.inseart_product(query);


        }


        private void btn_Add_Click(object sender, EventArgs e)
        {
            if (tb_Product_ID.Text != "" && cmb_Category.Text != "" && tb_Product_Name.Text != "" && tb_Purchase_Price.Text != "" && tb_Sales_Prise.Text != "" && tb_Opening_Stock.Text != "" && tb_Barcode.Text != "")
            {
                for (int i = 0; i <= dgv_add_product.Rows.Count - 1; i++)
                {
                    if (tb_Product_Name.Text == Convert.ToString(dgv_add_product.Rows[i].Cells[1].Value))
                    {
                        MessageBox.Show("plase chack ", "The item alredy added", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        Helper.cls_helper.ResetControls(this);
                        this.OnLoad(EventArgs.Empty);
                        dgv_add_product.Rows.RemoveAt(i);
                    }
                }

                dgv_add_product.Rows.Add(tb_Product_ID.Text, tb_Product_Name.Text, cmb_Category.Text, tb_Purchase_Price.Text, tb_Sales_Prise.Text, tb_Opening_Stock.Text, cmb_Unit.Text, tb_MRP.Text, tb_Barcode.Text);

            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }

            Helper.cls_helper.ResetControls(this);
            this.OnLoad(EventArgs.Empty);

        }


        private void btn_Genrate_Barcode_Click(object sender, EventArgs e)
        {
            this.Enabled = false;

            Forms.Brcode.frm_Barcode_Genration obj = new Brcode.frm_Barcode_Genration();
            obj.Show();
        }

        private void tb_Product_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            Helper.cls_helper.KeyPress_Only_Text(sender, e);
        }

        private void tb_Purchase_Price_KeyPress(object sender, KeyPressEventArgs e)
        {
            Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void tb_Sales_Prise_KeyPress(object sender, KeyPressEventArgs e)
        {
            Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void tb_MRP_KeyPress(object sender, KeyPressEventArgs e)
        {
            Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void dgv_add_product_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_add_product.Rows.Count > -1)
            {
                dgv_add_product.Rows.RemoveAt(e.RowIndex);
                Helper.cls_helper.ResetControls(this);
            }

        }

        private void btn_Add_KeyDown(object sender, KeyEventArgs e)
        {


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
