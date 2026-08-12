using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace My_Shop_Billing_System.Forms.User
{
    public partial class frm_View_User : Form
    {
        public frm_View_User()
        {
            InitializeComponent();
        }
        private void frm_View_User_Load(object sender, EventArgs e)
        {
            dgv_user.DataSource =   My_Shop_Billing_System.Model.cls_execute_function.ExcuteDatatble("select User_ID , User_Role, User_Name  from User_Login");
            dgv_user.Columns["User_ID"].HeaderText = "User_ID";
            dgv_user.Columns["User_Role"].HeaderText = "User_Role";
            dgv_user.Columns["User_Name"].HeaderText = "User_Name";

        }

        private void btn_Add_Click(object sender, EventArgs e)
        {
            this.Enabled = false;

            frm_Add_New_User obj= new frm_Add_New_User();
            obj.ShowDialog();

            if (My_Shop_Billing_System.Helper.cls_helper.flag_L == false)
            {
                this.Enabled = true;
            }
            this.OnLoad(e);

        }

     

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            frm_Edit_User obj = new frm_Edit_User();
            this.Show();
            this.Enabled = false;
            this.OnLoad(e);
        }
    }
}
