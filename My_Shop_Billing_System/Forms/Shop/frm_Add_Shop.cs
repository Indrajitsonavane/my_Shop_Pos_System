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
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Text(sender, e);

        }

        private void frm_Add_Shop_KeyPress(object sender, KeyPressEventArgs e)
        {
            My_Shop_Billing_System.Helper.cls_helper.KeyPress_Only_Numric(sender, e);
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            ImageConverter Ic = new ImageConverter();

            byte[] imgarray = (byte[])Ic.ConvertTo(Pb_Shop_Logo.Image, typeof(byte[]));

         string query = "insert into Shop_Details " +
                "(Shop_ID , Shop_Name , Owner_Name,  City , Shop_Phone_No , Owner_Mobile_No , GSTIN , FSSAI_No ,  Shop_Logo , Account_Name , Account_No ,Bank_Name , Branch ,IFSC_Code) " +
                "values " +
                "('"+tb_Shop_ID.Text+"' " +
                ", '"+tb_Shop_Name.Text+"'" +
                ", '"+tb_Owner_Name.Text+"' " +
                ", '"+tb_city.Text+"' " +
                ", '"+tb_Shop_Phone_No.Text+"' " +
                ", '"+tb_Owner_Mobile_No.Text+"' " +
                ", '"+tb_GSTIN.Text+"' " +
                ", '"+tb_fssai_no.Text+"' " +
                ",'"+ imgarray + "' "+
               ", '" + tb_Account_Name.Text + "' " +
               ", '" + tb_Account_No.Text + "' " +
               ", '" + cmb_Bink_Name.Text + "' " +
               ", '" + tb_Branch.Text + "' " +
               ", '" + tb_IFSC_Code.Text + "')  ";


            if (tb_Shop_ID.Text != "" &&  tb_Shop_Name.Text != "" && tb_Owner_Name.Text != "" && tb_city.Text != "" && tb_Shop_Phone_No.Text != "" && tb_Owner_Mobile_No.Text != ""  && Pb_Shop_Logo.Image != null)
            {
                Model.cls_execute_function.Excuteint(query);

                My_Shop_Billing_System.Helper.cls_helper.ResetControls(this);
                this.OnLoad(EventArgs.Empty);
                Pb_Shop_Logo.Image = null;

                MessageBox.Show("information", "save successful", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                

            }
            else
            {

                MessageBox.Show("ERROR", "fill all filds", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            }   
            
            }

        private void frm_Add_Shop_Load(object sender, EventArgs e)
        {

            int Shop_id = My_Shop_Billing_System.Helper.cls_helper.Find_id("select shop_id from Shop_Details");

            if (Shop_id < 0)
            {
                this.Enabled = false;


                MessageBox.Show("shop details alredy added", "Information", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            }



            tb_Shop_ID.Text = Convert.ToString(My_Shop_Billing_System.Helper.cls_helper.Auto_Incr("Shop_Details", "Shop_ID", 1));

            JsonHelper.Loaditems(cmb_Bink_Name, "json/banks.json");
        }

        private void btn_brows_Click(object sender, EventArgs e)
        {

            OpenFileDialog odf = new OpenFileDialog();

            odf.Filter = "Image Files(*.jpg;*jpeg; *.Png)|*.jpg;*jpeg; *.Png";

            if (odf.ShowDialog() == DialogResult.OK)
            {
                Pb_Shop_Logo.Image = new Bitmap(odf.FileName);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {

        }

        private void cb_Copy_as_No_CheckedChanged(object sender, EventArgs e)
        {
            if (cb_Copy_as_No.Checked)
            {
                tb_Owner_Mobile_No.Text = tb_Shop_Phone_No.Text;

            }
        }
    }
}
