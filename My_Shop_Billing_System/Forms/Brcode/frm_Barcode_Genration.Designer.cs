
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
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.tb_Barcode_text = new System.Windows.Forms.TextBox();
            this.lbl_Barcode_Text = new System.Windows.Forms.Label();
            this.tb_Product_Name = new System.Windows.Forms.TextBox();
            this.lbl_BarcodeID = new System.Windows.Forms.Label();
            this.lbl_Product_Name = new System.Windows.Forms.Label();
            this.tb_Barcode_ID = new System.Windows.Forms.TextBox();
            this.pb_Barcode_Image = new System.Windows.Forms.PictureBox();
            this.btn_save = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pb_Barcode_Image)).BeginInit();
            this.SuspendLayout();
            // 
            // btn_Download_
            // 
            this.btn_Download_.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Download_.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Download_.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Download_.ForeColor = System.Drawing.Color.White;
            this.btn_Download_.Location = new System.Drawing.Point(519, 259);
            this.btn_Download_.Name = "btn_Download_";
            this.btn_Download_.Size = new System.Drawing.Size(143, 54);
            this.btn_Download_.TabIndex = 54;
            this.btn_Download_.Text = "Download";
            this.btn_Download_.UseVisualStyleBackColor = false;
            this.btn_Download_.Click += new System.EventHandler(this.btn_Download__Click);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Refresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Refresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.White;
            this.btn_Refresh.Location = new System.Drawing.Point(161, 259);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(149, 54);
            this.btn_Refresh.TabIndex = 56;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
            // 
            // tb_Barcode_text
            // 
            this.tb_Barcode_text.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Barcode_text.Enabled = false;
            this.tb_Barcode_text.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Barcode_text.Location = new System.Drawing.Point(788, 159);
            this.tb_Barcode_text.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Barcode_text.MaxLength = 40;
            this.tb_Barcode_text.Name = "tb_Barcode_text";
            this.tb_Barcode_text.Size = new System.Drawing.Size(227, 36);
            this.tb_Barcode_text.TabIndex = 52;
            this.tb_Barcode_text.TextChanged += new System.EventHandler(this.tb_Barcode_text_TextChanged);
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
            // tb_Product_Name
            // 
            this.tb_Product_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Product_Name.Enabled = false;
            this.tb_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Product_Name.Location = new System.Drawing.Point(788, 94);
            this.tb_Product_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Product_Name.MaxLength = 40;
            this.tb_Product_Name.Name = "tb_Product_Name";
            this.tb_Product_Name.Size = new System.Drawing.Size(227, 36);
            this.tb_Product_Name.TabIndex = 49;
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
            // tb_Barcode_ID
            // 
            this.tb_Barcode_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Barcode_ID.Enabled = false;
            this.tb_Barcode_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Barcode_ID.Location = new System.Drawing.Point(788, 28);
            this.tb_Barcode_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Barcode_ID.MaxLength = 5;
            this.tb_Barcode_ID.Name = "tb_Barcode_ID";
            this.tb_Barcode_ID.Size = new System.Drawing.Size(227, 36);
            this.tb_Barcode_ID.TabIndex = 48;
            // 
            // pb_Barcode_Image
            // 
            this.pb_Barcode_Image.BackColor = System.Drawing.Color.White;
            this.pb_Barcode_Image.Location = new System.Drawing.Point(21, 24);
            this.pb_Barcode_Image.Name = "pb_Barcode_Image";
            this.pb_Barcode_Image.Size = new System.Drawing.Size(508, 164);
            this.pb_Barcode_Image.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pb_Barcode_Image.TabIndex = 47;
            this.pb_Barcode_Image.TabStop = false;
            // 
            // btn_save
            // 
            this.btn_save.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_save.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.ForeColor = System.Drawing.Color.White;
            this.btn_save.Location = new System.Drawing.Point(334, 259);
            this.btn_save.Name = "btn_save";
            this.btn_save.Size = new System.Drawing.Size(143, 54);
            this.btn_save.TabIndex = 57;
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = false;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Close.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.Location = new System.Drawing.Point(693, 259);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(149, 54);
            this.btn_Close.TabIndex = 58;
            this.btn_Close.Text = "Close";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // frm_Barcode_Genration
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1043, 370);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.btn_Download_);
            this.Controls.Add(this.btn_Refresh);
            this.Controls.Add(this.tb_Barcode_text);
            this.Controls.Add(this.lbl_Barcode_Text);
            this.Controls.Add(this.tb_Product_Name);
            this.Controls.Add(this.lbl_BarcodeID);
            this.Controls.Add(this.lbl_Product_Name);
            this.Controls.Add(this.tb_Barcode_ID);
            this.Controls.Add(this.pb_Barcode_Image);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frm_Barcode_Genration";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_Barcode_Genration";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frm_Barcode_Genration_FormClosed);
            this.Load += new System.EventHandler(this.frm_Barcode_Genration_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pb_Barcode_Image)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Download_;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.TextBox tb_Barcode_text;
        private System.Windows.Forms.Label lbl_Barcode_Text;
        private System.Windows.Forms.TextBox tb_Product_Name;
        private System.Windows.Forms.Label lbl_BarcodeID;
        private System.Windows.Forms.Label lbl_Product_Name;
        private System.Windows.Forms.TextBox tb_Barcode_ID;
        private System.Windows.Forms.PictureBox pb_Barcode_Image;
        private System.Windows.Forms.Button btn_save;
        private System.Windows.Forms.Button btn_Close;
    }
}