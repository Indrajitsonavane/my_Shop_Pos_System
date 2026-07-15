
namespace My_Shop_Billing_System.Forms.Stock
{
    partial class frm_View_Stock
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
            this.lbl_Header = new System.Windows.Forms.Label();
            this.dtp_Merchant_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.gb_Export = new System.Windows.Forms.GroupBox();
            this.btn_Delete = new System.Windows.Forms.Button();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.tb_Bink_Details = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_Pag = new System.Windows.Forms.TabPage();
            this.gb_Add_Add_Marchant_Details = new System.Windows.Forms.GroupBox();
            this.gb_View_Stock = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gb_Product_Name = new System.Windows.Forms.GroupBox();
            this.lbl_Product_Name = new System.Windows.Forms.Label();
            this.tb_Product_Name = new System.Windows.Forms.TextBox();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.gb_Export.SuspendLayout();
            this.tb_Bink_Details.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tab_Pag.SuspendLayout();
            this.gb_Add_Add_Marchant_Details.SuspendLayout();
            this.gb_View_Stock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gb_Product_Name.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Header.Location = new System.Drawing.Point(97, 13);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(284, 39);
            this.lbl_Header.TabIndex = 0;
            this.lbl_Header.Text = "VIEW PRODUCT";
            // 
            // dtp_Merchant_Date
            // 
            this.dtp_Merchant_Date.CalendarForeColor = System.Drawing.Color.Black;
            this.dtp_Merchant_Date.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.dtp_Merchant_Date.Dock = System.Windows.Forms.DockStyle.Right;
            this.dtp_Merchant_Date.Enabled = false;
            this.dtp_Merchant_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Merchant_Date.Location = new System.Drawing.Point(1376, 0);
            this.dtp_Merchant_Date.Name = "dtp_Merchant_Date";
            this.dtp_Merchant_Date.Size = new System.Drawing.Size(190, 26);
            this.dtp_Merchant_Date.TabIndex = 4;
            // 
            // lbl_Date
            // 
            this.lbl_Date.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_Date.AutoSize = true;
            this.lbl_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Date.ForeColor = System.Drawing.Color.White;
            this.lbl_Date.Location = new System.Drawing.Point(1319, 5);
            this.lbl_Date.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(50, 20);
            this.lbl_Date.TabIndex = 10;
            this.lbl_Date.Text = "Date ";
            // 
            // gb_Export
            // 
            this.gb_Export.Controls.Add(this.btn_Delete);
            this.gb_Export.Controls.Add(this.btn_Edit);
            this.gb_Export.Dock = System.Windows.Forms.DockStyle.Right;
            this.gb_Export.Location = new System.Drawing.Point(1379, 21);
            this.gb_Export.Name = "gb_Export";
            this.gb_Export.Size = new System.Drawing.Size(183, 608);
            this.gb_Export.TabIndex = 23;
            this.gb_Export.TabStop = false;
            // 
            // btn_Delete
            // 
            this.btn_Delete.BackColor = System.Drawing.Color.Crimson;
            this.btn_Delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Delete.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Delete.ForeColor = System.Drawing.Color.White;
            this.btn_Delete.Location = new System.Drawing.Point(19, 76);
            this.btn_Delete.Name = "btn_Delete";
            this.btn_Delete.Size = new System.Drawing.Size(158, 40);
            this.btn_Delete.TabIndex = 26;
            this.btn_Delete.Text = "Delete";
            this.btn_Delete.UseVisualStyleBackColor = false;
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Edit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(19, 22);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(158, 40);
            this.btn_Edit.TabIndex = 25;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.UseVisualStyleBackColor = false;
            // 
            // tb_Bink_Details
            // 
            this.tb_Bink_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.tb_Bink_Details.Controls.Add(this.lbl_Header);
            this.tb_Bink_Details.Controls.Add(this.dtp_Merchant_Date);
            this.tb_Bink_Details.Controls.Add(this.lbl_Date);
            this.tb_Bink_Details.Dock = System.Windows.Forms.DockStyle.Top;
            this.tb_Bink_Details.Location = new System.Drawing.Point(3, 3);
            this.tb_Bink_Details.Name = "tb_Bink_Details";
            this.tb_Bink_Details.Size = new System.Drawing.Size(1566, 63);
            this.tb_Bink_Details.TabIndex = 11;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_Pag);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1580, 731);
            this.tabControl1.TabIndex = 4;
            // 
            // tab_Pag
            // 
            this.tab_Pag.Controls.Add(this.gb_Add_Add_Marchant_Details);
            this.tab_Pag.Controls.Add(this.tb_Bink_Details);
            this.tab_Pag.Location = new System.Drawing.Point(4, 25);
            this.tab_Pag.Name = "tab_Pag";
            this.tab_Pag.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Pag.Size = new System.Drawing.Size(1572, 702);
            this.tab_Pag.TabIndex = 0;
            this.tab_Pag.Text = "View Stock";
            this.tab_Pag.UseVisualStyleBackColor = true;
            // 
            // gb_Add_Add_Marchant_Details
            // 
            this.gb_Add_Add_Marchant_Details.BackColor = System.Drawing.Color.White;
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_View_Stock);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Product_Name);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Export);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.btn_Submit);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.btn_Refresh);
            this.gb_Add_Add_Marchant_Details.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_Add_Add_Marchant_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Add_Add_Marchant_Details.Location = new System.Drawing.Point(3, 66);
            this.gb_Add_Add_Marchant_Details.Margin = new System.Windows.Forms.Padding(4);
            this.gb_Add_Add_Marchant_Details.Name = "gb_Add_Add_Marchant_Details";
            this.gb_Add_Add_Marchant_Details.Padding = new System.Windows.Forms.Padding(4);
            this.gb_Add_Add_Marchant_Details.Size = new System.Drawing.Size(1566, 633);
            this.gb_Add_Add_Marchant_Details.TabIndex = 12;
            this.gb_Add_Add_Marchant_Details.TabStop = false;
            // 
            // gb_View_Stock
            // 
            this.gb_View_Stock.Controls.Add(this.dataGridView1);
            this.gb_View_Stock.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_View_Stock.Location = new System.Drawing.Point(4, 97);
            this.gb_View_Stock.Name = "gb_View_Stock";
            this.gb_View_Stock.Size = new System.Drawing.Size(1375, 410);
            this.gb_View_Stock.TabIndex = 26;
            this.gb_View_Stock.TabStop = false;
            this.gb_View_Stock.Text = "View Stock";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(3, 20);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1369, 387);
            this.dataGridView1.TabIndex = 0;
            // 
            // gb_Product_Name
            // 
            this.gb_Product_Name.Controls.Add(this.lbl_Product_Name);
            this.gb_Product_Name.Controls.Add(this.tb_Product_Name);
            this.gb_Product_Name.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Product_Name.Location = new System.Drawing.Point(4, 21);
            this.gb_Product_Name.Name = "gb_Product_Name";
            this.gb_Product_Name.Size = new System.Drawing.Size(1375, 76);
            this.gb_Product_Name.TabIndex = 25;
            this.gb_Product_Name.TabStop = false;
            this.gb_Product_Name.Text = "Product Name";
            // 
            // lbl_Product_Name
            // 
            this.lbl_Product_Name.AutoSize = true;
            this.lbl_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product_Name.Location = new System.Drawing.Point(17, 29);
            this.lbl_Product_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Product_Name.Name = "lbl_Product_Name";
            this.lbl_Product_Name.Size = new System.Drawing.Size(175, 29);
            this.lbl_Product_Name.TabIndex = 12;
            this.lbl_Product_Name.Text = "Product Name";
            // 
            // tb_Product_Name
            // 
            this.tb_Product_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Product_Name.Enabled = false;
            this.tb_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Product_Name.Location = new System.Drawing.Point(199, 26);
            this.tb_Product_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Product_Name.MaxLength = 5;
            this.tb_Product_Name.Name = "tb_Product_Name";
            this.tb_Product_Name.Size = new System.Drawing.Size(674, 36);
            this.tb_Product_Name.TabIndex = 11;
            // 
            // btn_Submit
            // 
            this.btn_Submit.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Submit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Submit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Submit.ForeColor = System.Drawing.Color.White;
            this.btn_Submit.Location = new System.Drawing.Point(261, 555);
            this.btn_Submit.Name = "btn_Submit";
            this.btn_Submit.Size = new System.Drawing.Size(143, 54);
            this.btn_Submit.TabIndex = 7;
            this.btn_Submit.Text = "Submit";
            this.btn_Submit.UseVisualStyleBackColor = false;
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Refresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Refresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Refresh.ForeColor = System.Drawing.Color.White;
            this.btn_Refresh.Location = new System.Drawing.Point(45, 555);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(149, 54);
            this.btn_Refresh.TabIndex = 8;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            // 
            // frm_View_Stock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1580, 731);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_View_Stock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "View Stock";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.gb_Export.ResumeLayout(false);
            this.tb_Bink_Details.ResumeLayout(false);
            this.tb_Bink_Details.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tab_Pag.ResumeLayout(false);
            this.gb_Add_Add_Marchant_Details.ResumeLayout(false);
            this.gb_View_Stock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gb_Product_Name.ResumeLayout(false);
            this.gb_Product_Name.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.DateTimePicker dtp_Merchant_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.GroupBox gb_Export;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.Panel tb_Bink_Details;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_Pag;
        private System.Windows.Forms.GroupBox gb_Add_Add_Marchant_Details;
        private System.Windows.Forms.Button btn_Submit;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.GroupBox gb_View_Stock;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.GroupBox gb_Product_Name;
        private System.Windows.Forms.Label lbl_Product_Name;
        private System.Windows.Forms.TextBox tb_Product_Name;
        private System.Windows.Forms.Button btn_Delete;
    }
}