
namespace My_Shop_Billing_System.Forms.Brcode
{
    partial class frm_Barcode_Genration
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn_Download_ = new System.Windows.Forms.Button();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.lbl_Barcode_Text = new System.Windows.Forms.Label();
            this.tb_Category_Name = new System.Windows.Forms.TextBox();
            this.lbl_BarcodeID = new System.Windows.Forms.Label();
            this.lbl_Product_Name = new System.Windows.Forms.Label();
            this.tb_Catagory_ID = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Download_
            // 
            this.btn_Download_.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Download_.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Download_.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Download_.ForeColor = System.Drawing.Color.White;
            this.btn_Download_.Location = new System.Drawing.Point(409, 268);
            this.btn_Download_.Name = "btn_Download_";
            this.btn_Download_.Size = new System.Drawing.Size(143, 54);
            this.btn_Download_.TabIndex = 54;
            this.btn_Download_.Text = "Download";
            this.btn_Download_.UseVisualStyleBackColor = false;
            // 
            // btn_Submit
            // 
            this.btn_Submit.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Submit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Submit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Submit.ForeColor = System.Drawing.Color.White;
            this.btn_Submit.Location = new System.Drawing.Point(607, 268);
            this.btn_Submit.Name = "btn_Submit";
            this.btn_Submit.Size = new System.Drawing.Size(143, 54);
            this.btn_Submit.TabIndex = 55;
            this.btn_Submit.Text = "Submit";
            this.btn_Submit.UseVisualStyleBackColor = false;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Refresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Refresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.White;
            this.btn_Refresh.Location = new System.Drawing.Point(199, 268);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(149, 54);
            this.btn_Refresh.TabIndex = 56;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.SystemColors.Info;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(788, 159);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4);
            this.textBox1.MaxLength = 40;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(227, 36);
            this.textBox1.TabIndex = 52;
            // 
            // lbl_Barcode_Text
            // 
            this.lbl_Barcode_Text.AutoSize = true;
            this.lbl_Barcode_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Barcode_Text.Location = new System.Drawing.Point(574, 159);
            this.lbl_Barcode_Text.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Barcode_Text.Name = "lbl_Barcode_Text";
            this.lbl_Barcode_Text.Size = new System.Drawing.Size(176, 29);
            this.lbl_Barcode_Text.TabIndex = 53;
            this.lbl_Barcode_Text.Text = "Barcode Text :";
            // 
            // tb_Category_Name
            // 
            this.tb_Category_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Category_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Category_Name.Location = new System.Drawing.Point(788, 94);
            this.tb_Category_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Category_Name.MaxLength = 40;
            this.tb_Category_Name.Name = "tb_Category_Name";
            this.tb_Category_Name.Size = new System.Drawing.Size(227, 36);
            this.tb_Category_Name.TabIndex = 49;
            // 
            // lbl_BarcodeID
            // 
            this.lbl_BarcodeID.AutoSize = true;
            this.lbl_BarcodeID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_BarcodeID.Location = new System.Drawing.Point(574, 31);
            this.lbl_BarcodeID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_BarcodeID.Name = "lbl_BarcodeID";
            this.lbl_BarcodeID.Size = new System.Drawing.Size(152, 29);
            this.lbl_BarcodeID.TabIndex = 51;
            this.lbl_BarcodeID.Text = "Barcode ID :";
            // 
            // lbl_Product_Name
            // 
            this.lbl_Product_Name.AutoSize = true;
            this.lbl_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product_Name.Location = new System.Drawing.Point(574, 94);
            this.lbl_Product_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Product_Name.Name = "lbl_Product_Name";
            this.lbl_Product_Name.Size = new System.Drawing.Size(189, 29);
            this.lbl_Product_Name.TabIndex = 50;
            this.lbl_Product_Name.Text = "Product Name :";
            // 
            // tb_Catagory_ID
            // 
            this.tb_Catagory_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Catagory_ID.Enabled = false;
            this.tb_Catagory_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Catagory_ID.Location = new System.Drawing.Point(788, 28);
            this.tb_Catagory_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Catagory_ID.MaxLength = 5;
            this.tb_Catagory_ID.Name = "tb_Catagory_ID";
            this.tb_Catagory_ID.Size = new System.Drawing.Size(227, 36);
            this.tb_Catagory_ID.TabIndex = 48;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Location = new System.Drawing.Point(21, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(488, 132);
            this.pictureBox1.TabIndex = 47;
            this.pictureBox1.TabStop = false;
            // 
            // frm_Barcode_Genration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1043, 370);
            this.Controls.Add(this.btn_Download_);
            this.Controls.Add(this.btn_Submit);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.lbl_Barcode_Text);
            this.Controls.Add(this.tb_Category_Name);
            this.Controls.Add(this.lbl_BarcodeID);
            this.Controls.Add(this.lbl_Product_Name);
            this.Controls.Add(this.tb_Catagory_ID);
            this.Controls.Add(this.pictureBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Barcode_Genration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_Barcode_Genration";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Download_;
        private System.Windows.Forms.Button btn_Submit;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lbl_Barcode_Text;
        private System.Windows.Forms.TextBox tb_Category_Name;
        private System.Windows.Forms.Label lbl_BarcodeID;
        private System.Windows.Forms.Label lbl_Product_Name;
        private System.Windows.Forms.TextBox tb_Catagory_ID;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}