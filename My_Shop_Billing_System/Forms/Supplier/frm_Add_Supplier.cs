using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static My_Shop_Billing_System.Helper.cls_helper;

namespace My_Shop_Billing_System.Forms.Supplier
{
    public partial class frm_Add_Supplier : Form
    {
        public frm_Add_Supplier()
        {
            InitializeComponent();

        }


        private void tb_Bink_Info_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            string quary = "insert into Supplier_Details " +
                "(Supplier_ID ," +
                " Supplier_Name ,Mobile_No ," +
                "  Opening_Balance , " +
                " WhatsApp_No ," +
                " Credit_Max_Limit ," +
                " RegDate ," +
                " Status) values" +
                " ( '"+ tb_Supplier_ID.Text+"' " +
                ", '"+tb_Supplier_Name.Text+"' " +
                ", '"+tb_Supplier_Mobile_No.Text+"' " +
                ", '"+tb_Opening_Balence.Text+"' " +
                ", '"+tb_WhatsApp_No.Text+"' " +
                ", '"+tb_credit_Max_limit.Text+"' " +
                ", '"+dtp_Merchant_Date.Value+"' " +
                ", '1'  )   ";

            string quary1 = "insert into Supplier_Account_Details" +
                " (Supplier_ID " +
                ", Account_Name " +
                ",  Account_No " +
                ", Bank_Name " +
                ", Branch " +
                ",  IFSC_Code) " +
                "values" +
                " ('"+tb_Supplier_ID.Text+"' " +
                ", '"+tb_Account_Name.Text+"' " +
                ", '"+tb_Account_No.Text+"' " +
                ", '"+cmb_Bink_Name.Text+"' " +
                ", '"+tb_Branch.Text+"' " +
                ", '"+tb_IFSC_Code.Text+"')  ";


            if(  tb_Supplier_ID.Text!= "" && tb_Supplier_Name.Text!= "" && tb_Supplier_Mobile_No.Text!= "" &&  tb_Opening_Balence.Text!= "" && tb_WhatsApp_No.Text!= "" && tb_credit_Max_limit.Text!= "" )
            {
                Model.cls_execute_function.Excuteint(quary);
                Model.cls_execute_function.Excuteint(quary1);

                My_Shop_Billing_System.Helper.cls_helper.ResetControls(this);
                this.OnLoad(EventArgs.Empty);

                MessageBox.Show("information" , "save successful" , MessageBoxButtons.YesNo , MessageBoxIcon.Information);
            }

            this.OnLoad(EventArgs.Empty);

        }

        private void frm_Add_Supplier_Load(object sender, EventArgs e)
        {
            JsonHelper.Loaditems(cmb_Bink_Name , "json/banks.json");

            tb_Supplier_ID.Text = Convert.ToString(My_Shop_Billing_System.Helper.cls_helper.Auto_Incr("Supplier_Details", "Supplier_ID", 1));
        }

        private void tb_Supplier_ID_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_Supplier_Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Text(sender, e);
        }

        private void tb_Supplier_Mobile_No_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void tb_Branch_TextChanged(object sender, EventArgs e)
        {

        }

        private void tb_Branch_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Text(sender, e);

        }

        private void cb_Copy_as_No_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Copy_as_No.Checked)
            {
              tb_WhatsApp_No.Text =  tb_Supplier_Mobile_No.Text;
                tb_WhatsApp_No.Enabled = false;
            }
        }

        private void tb_IFSC_Code_KeyPress(object sender, KeyPressEventArgs e)
        {
        
        }
    }
}
