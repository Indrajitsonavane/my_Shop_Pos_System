using My_Shop_Billing_System.Forms.Shop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System
{
    public partial class frm_MDI : Form
    {
        public frm_MDI()
        {
            InitializeComponent();
        }

        private void addSuppliertoolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Supplier.frm_Add_Supplier obj = new Forms.Supplier.frm_Add_Supplier();
            obj.MdiParent = this;
            obj.Show();
        }

        private void addCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.POS.frm_Add_Sales obj = new Forms.POS.frm_Add_Sales();
            obj.MdiParent = this;
            obj.Show();
        }

        private void viewCustomerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.POS.frm_Edit_Bills obj = new Forms.POS.frm_Edit_Bills();
            obj.MdiParent = this;
            obj.Show();
        }

        private void addProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Product.frm_Add_Product obj = new Forms.Product.frm_Add_Product();
            obj.MdiParent = this;
            obj.Show();
        }

        private void updateProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Product.frm_Edit_Product obj = new Forms.Product.frm_Edit_Product();
            obj.MdiParent = this;
            obj.Show();
        }

        private void viewProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Product.frm_View_Product obj = new Forms.Product.frm_View_Product();
            obj.MdiParent = this;
            obj.Show();
        }

        private void addCetegoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Category.frm_Add_Category obj = new Forms.Category.frm_Add_Category();
            obj.MdiParent = this;
            obj.Show();
        }



        private void viewCAtegoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Category.frm_View_Category obj = new Forms.Category.frm_View_Category();
            obj.MdiParent = this;
            obj.Show();
        }

        private void addStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Stock.frm_Add_Stock obj = new Forms.Stock.frm_Add_Stock();
            obj.MdiParent = this;
            obj.Show();
        }

        private void viewStockToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Stock.frm_View_Stock obj = new Forms.Stock.frm_View_Stock();
            obj.MdiParent = this;
            obj.Show();
        }

        private void updateSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Supplier.frm_Edit_Supplier obj = new Forms.Supplier.frm_Edit_Supplier();
            obj.MdiParent = this;
            obj.Show();
        }

        private void viewSupplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Supplier.frm_Add_Supplier obj = new Forms.Supplier.frm_Add_Supplier();
            obj.MdiParent = this;
            obj.Show();
        }

        private void addUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.User.frm_View_User obj = new Forms.User.frm_View_User();
            obj.MdiParent = this;
            obj.Show();
        }

        private void viewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.User.frm_View_User obj = new Forms.User.frm_View_User();
            obj.MdiParent = this;
            obj.Show();
        }

        private void addShopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Shop.frm_Add_Shop obj = new Forms.Shop.frm_Add_Shop();
            obj.MdiParent = this;
            obj.Show();
        }

        private void viewShopToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            Forms.Shop.frm_View_Shop obj = new Forms.Shop.frm_View_Shop();
            obj.MdiParent = this;
            obj.Show();
        }

        // for clear MDI Container
        public void Mdi_Clear()
        {
            foreach (Form frm in this.MdiChildren)
            {
                frm.Close();   // or frm.Dispose();
            }
        }

        private void frm_MDI_Load(object sender, EventArgs e)
        {

            mnu_Sale.Visible = false;
            mnu_Product.Visible = false;
            mnu_Category.Visible = false;
            mnu_Stock.Visible = false;
            mnu_Supplier.Visible = false;
            mnu_User.Visible = false;
            mnu_Shop.Visible= false;
            mnu_setting.Visible = false;

            Mdi_Clear();
            frm_Login obj = new frm_Login();
            obj.ShowDialog();

            ts_User.Text = "User Name : "+ My_Shop_Billing_System.Helper.cls_helper.Username;
            
            if (My_Shop_Billing_System.Helper.cls_helper.flag_L == true)
            {
                mnu_Sale.Visible = false;
                mnu_Product.Visible = false;
                mnu_Category.Visible = false;
                mnu_Stock.Visible = false;
                mnu_Supplier.Visible = false;
                mnu_User.Visible = false;
                mnu_Shop.Visible = false;
                mnu_setting.Visible = false;
            }

         
            if (My_Shop_Billing_System.Helper.cls_helper.User_Role == 2) //casher
            {
                mnu_Sale.Visible = true;
                mnu_Product.Visible = false;
                mnu_Category.Visible = false;
                mnu_Stock.Visible = true;
                mnu_Supplier.Visible = false;
                mnu_User.Visible = false;
                mnu_Shop.Visible = false;
                mnu_setting.Visible = true;

            }
            else if(My_Shop_Billing_System.Helper.cls_helper.User_Role == 3)  // manager
            {
                mnu_Sale.Visible = true;
                mnu_Product.Visible = true;
                mnu_Category.Visible = true;
                mnu_Stock.Visible = true;
                mnu_Supplier.Visible = true;
                mnu_User.Visible = true;
                mnu_Shop.Visible = false;
                mnu_setting.Visible = true;

            }
            else if (My_Shop_Billing_System.Helper.cls_helper.User_Role == 1) // admin
            {
                mnu_Sale.Visible = true;
                mnu_Product.Visible = true;
                mnu_Category.Visible = true;
                mnu_Stock.Visible = true;
                mnu_Supplier.Visible = true;
                mnu_User.Visible = true;
                mnu_Shop.Visible = true;
                mnu_setting.Visible = true;

            }

        }

        private void lOGOUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void homeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
        }

        private void lOGINToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mdi_Clear();
            frm_Login obj = new frm_Login();
            obj.ShowDialog();
        }
    }
}
