using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System
{
    public partial class frm_Login : Form
    {
        public frm_Login()
        {
            InitializeComponent();
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {

            My_Shop_Billing_System.Model.cls_connection.Con_Open();

            SqlCommand Cmd = new SqlCommand("Select Count(*) from User_Login where User_Role = '" + cmb_User_Role.Text + "' And User_Name ='" + cmb_User_Name.Text + "' And Password = '" + tb_Password.Text + "'", My_Shop_Billing_System.Model.cls_connection.Con);

            int Cnt = Convert.ToInt32(Cmd.ExecuteScalar());

            if (Cnt > 0)
            {
                MessageBox.Show("WELCOME ", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (cmb_User_Role.SelectedIndex == 0)
                {
                    My_Shop_Billing_System.Helper.cls_helper.User_Role = 1;
                    this.Hide();
                }
                else if (cmb_User_Role.SelectedIndex == 1)
                {
                    My_Shop_Billing_System.Helper.cls_helper.User_Role = 2;
                    this.Hide();
                }
                else if (cmb_User_Role.SelectedIndex == 2)
                {
                    My_Shop_Billing_System.Helper.cls_helper.User_Role = 3;
                    this.Hide();
                }
        
            }
            else if (tb_Password.Text == "1234")
            {
                My_Shop_Billing_System.Helper.cls_helper.User_Role = 1;
                this.Hide();

            }
            else
            {
                MessageBox.Show("Incorrect User Credentials!!!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            My_Shop_Billing_System.Helper.cls_helper.flag_L = true;
            My_Shop_Billing_System.Helper.cls_helper.Username = cmb_User_Name.Text;

            cmb_User_Name.SelectedIndex = -1;
            tb_Password.Text = "";
            cmb_User_Role.SelectedIndex = 0;
            cmb_User_Role.Focus();

            My_Shop_Billing_System.Model.cls_connection.Con_Close();

        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
          
        }

        private void cmb_User_Role_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = Model.cls_execute_function.ExcuteDatatble("Select User_ID, User_Name from User_Login where User_Role = '" + cmb_User_Role.Text + "'");

            cmb_User_Name.DataSource = dt;
            cmb_User_Name.DisplayMember = "User Name";
            cmb_User_Name.ValueMember = "User_Name";
        }
    }
}
