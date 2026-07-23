using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;

namespace My_Shop_Billing_System.Forms.Brcode
{
    public partial class frm_Barcode_Genration : Form
    {
        
        public frm_Barcode_Genration(string p_name )
        {
            InitializeComponent();
            tb_Product_Name.Text = p_name;
     
        }

        string barcode_text;
        private void frm_Barcode_Genration_Load(object sender, EventArgs e)
        {
            tb_Catagory_ID.Text = Convert.ToString(Helper.cls_helper.Auto_Incr("Barcode", "Barcode_ID", 1));
            Helper.cls_helper obj = new Helper.cls_helper();

            int productId = Helper.cls_helper.Find_id("select isnull(max(Product_ID),0) + 1 from Product_Details");

            barcode_text = $"P{productId:D5}";
             tb_Barcode_text.Text = barcode_text;
            Helper.cls_helper.barcode_text = barcode_text;


        }

        private void btn_generate_Click(object sender, EventArgs e)
        {

            if (tb_Barcode_text.Text != "" && tb_Product_Name.Text != "")
            {
                BarcodeWriter writer = new BarcodeWriter();

                writer.Format = BarcodeFormat.CODE_128;

                writer.Options = new EncodingOptions
                {
                    Width = 400,
                    Height = 100,
                    Margin = 10
                };

                Bitmap bitmap = writer.Write(tb_Barcode_text.Text);

                pb_Barcode_Image.Image = bitmap;
            }
            else
            {
                MessageBox.Show("chack!!!", "Fill All filds", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            }

        }

        private void btn_Download__Click(object sender, EventArgs e)
        {

            if (pb_Barcode_Image.Image == null)
            {
                MessageBox.Show("No image available.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            sfd.FileName = tb_Product_Name.Text + tb_Barcode_text.Text;

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(sfd.FileName).ToLower() == ".png")
                    pb_Barcode_Image.Image.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                else
                    pb_Barcode_Image.Image.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Jpeg);

                MessageBox.Show("Image saved successfully.");
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
           
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            Helper.cls_helper obj = new Helper.cls_helper();
         
            obj.flag_barcode = true;
            this.Close();

        }

        private void frm_Barcode_Genration_FormClosed(object sender, FormClosedEventArgs e)
        {
           
        }
    }
}
