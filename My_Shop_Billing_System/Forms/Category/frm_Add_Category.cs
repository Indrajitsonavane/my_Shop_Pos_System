using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using My_Shop_Billing_System.Helper;

namespace My_Shop_Billing_System.Forms.Category
{
    public partial class frm_Add_Category : Form
    {
        public frm_Add_Category()
        {
            InitializeComponent();
        }

        private void frm_Add_Category_Load(object sender, EventArgs e)
        {
            tb_Catagory_ID.Text = Convert.ToString(My_Shop_Billing_System.Helper.cls_helper.Auto_Incr("Category_Details", "Category_ID", 1));

            DataTable dt = Model.cls_execute_function.ExcuteDatatble("select Supplier_ID, Supplier_Name from Supplier_Details where Status = 1");

            cmb_Supplier_Name.DataSource = dt;
            cmb_Supplier_Name.DisplayMember = "Supplier_Name";
            cmb_Supplier_Name.ValueMember = "Supplier_ID";
        }
        private void btn_Add_Click(object sender, EventArgs e)
        {
            int i = 0;
            bool flag = true , flag1 = true;
           
            if (tb_Catagory_ID.Text!= "" && tb_Category_Name.Text != "" && cmb_Supplier_Name.Text != "")
            {
                for ( i = 0; i <= dgv_Category.Rows.Count - 1; i++)
                {
                    if (tb_Category_Name.Text == Convert.ToString(dgv_Category.Rows[i].Cells[1].Value))
                    {
                        MessageBox.Show("plase chack ", "The item alredy added", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                        flag1 = false;
                        flag = false;
                    }
                }
                if (flag1 != false)
                {
                    dgv_Category.Rows.Add(tb_Catagory_ID.Text, tb_Category_Name.Text, cmb_Supplier_Name.Text);
                }

                if (flag != false)
                {
                    tb_Catagory_ID.Text = Convert.ToString(Convert.ToInt16(dgv_Category.Rows[i].Cells[0].Value) + 1);
                }

                tb_Category_Name.Text = "";
                cmb_Supplier_Name.SelectedIndex = -1;

            }
            else
            {
                MessageBox.Show("plase chack ", "The supplier name alredy added", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }
        }

        private void dgv_Category_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_Category.Rows.Count > -1)
            {
                dgv_Category.Rows.RemoveAt(e.RowIndex);

                tb_Catagory_ID.Text = Convert.ToString(Convert.ToInt16(dgv_Category.Rows[e.RowIndex].Cells[0].Value) + 1);
            }
        }
        private void btn_Submit_Click(object sender, EventArgs e)
        {
            int i = 0;

            string qurey_id = "select Supplier_ID from Supplier_Details where Supplier_Name = '" + dgv_Category.Rows[i].Cells[2].Value + "' and status = 1  ";

          int id = My_Shop_Billing_System.Helper.cls_helper.Find_id(qurey_id);


            if (tb_Catagory_ID.Text != "" )
            {
                for (i = 0; i <= dgv_Category.Rows.Count - 1; i++)
                {
                    Model.cls_execute_function.Excuteint("insert into  Category_Details " +
             "(Category_ID , Category_Name , RegDate , Supplier_Name , Status  ) " +
             "values " +
             "('" + dgv_Category.Rows[i].Cells[0].Value.ToString() + "'" +
             ", '" + dgv_Category.Rows[i].Cells[1].Value.ToString() + "' " +
             ", '" + dtp_Category_Date.Text + "'" +
             " , '" + id + "'" +
             " , 1)");
                }

                My_Shop_Billing_System.Helper.cls_helper.ResetControls(this);
                this.OnLoad(EventArgs.Empty);

                MessageBox.Show("information", "save successful", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                dgv_Category.Rows.Clear();
            }
            else
            {

                MessageBox.Show("information", "fill all filds", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            }

        }
    }
}
