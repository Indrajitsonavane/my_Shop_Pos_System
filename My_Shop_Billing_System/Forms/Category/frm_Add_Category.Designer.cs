
namespace My_Shop_Billing_System.Forms.Category
{
    partial class frm_Add_Category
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbl_Header = new System.Windows.Forms.Label();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_Bink_Details = new System.Windows.Forms.Panel();
            this.dtp_Category_Date = new System.Windows.Forms.DateTimePicker();
            this.gb_Export = new System.Windows.Forms.GroupBox();
            this.btn_Edit = new System.Windows.Forms.Button();
            this.btn_View = new System.Windows.Forms.Button();
            this.btn_Export = new System.Windows.Forms.Button();
            this.btn_Import = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_Pag = new System.Windows.Forms.TabPage();
            this.gb_Add_Add_Marchant_Details = new System.Windows.Forms.GroupBox();
            this.gb_View_Supplier = new System.Windows.Forms.GroupBox();
            this.dgv_Category = new System.Windows.Forms.DataGridView();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.category_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.supplier_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_Add = new System.Windows.Forms.Button();
            this.tb_Category_Name = new System.Windows.Forms.TextBox();
            this.lbl_Category_ID = new System.Windows.Forms.Label();
            this.cmb_Supplier_Name = new System.Windows.Forms.ComboBox();
            this.lbl_Category_Name = new System.Windows.Forms.Label();
            this.lbl_Supplier_Name = new System.Windows.Forms.Label();
            this.tb_Catagory_ID = new System.Windows.Forms.TextBox();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.tb_Bink_Details.SuspendLayout();
            this.gb_Export.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tab_Pag.SuspendLayout();
            this.gb_Add_Add_Marchant_Details.SuspendLayout();
            this.gb_View_Supplier.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Category)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Header.Location = new System.Drawing.Point(97, 13);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(290, 39);
            this.lbl_Header.TabIndex = 0;
            this.lbl_Header.Text = "ADD CATEGORY";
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
            // tb_Bink_Details
            // 
            this.tb_Bink_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.tb_Bink_Details.Controls.Add(this.lbl_Header);
            this.tb_Bink_Details.Controls.Add(this.dtp_Category_Date);
            this.tb_Bink_Details.Controls.Add(this.lbl_Date);
            this.tb_Bink_Details.Dock = System.Windows.Forms.DockStyle.Top;
            this.tb_Bink_Details.Location = new System.Drawing.Point(3, 3);
            this.tb_Bink_Details.Name = "tb_Bink_Details";
            this.tb_Bink_Details.Size = new System.Drawing.Size(1566, 63);
            this.tb_Bink_Details.TabIndex = 11;
            // 
            // dtp_Category_Date
            // 
            this.dtp_Category_Date.CalendarForeColor = System.Drawing.Color.Black;
            this.dtp_Category_Date.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.dtp_Category_Date.Dock = System.Windows.Forms.DockStyle.Right;
            this.dtp_Category_Date.Enabled = false;
            this.dtp_Category_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Category_Date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_Category_Date.Location = new System.Drawing.Point(1376, 0);
            this.dtp_Category_Date.Name = "dtp_Category_Date";
            this.dtp_Category_Date.Size = new System.Drawing.Size(190, 26);
            this.dtp_Category_Date.TabIndex = 4;
            // 
            // gb_Export
            // 
            this.gb_Export.Controls.Add(this.btn_Edit);
            this.gb_Export.Controls.Add(this.btn_View);
            this.gb_Export.Controls.Add(this.btn_Export);
            this.gb_Export.Controls.Add(this.btn_Import);
            this.gb_Export.Dock = System.Windows.Forms.DockStyle.Right;
            this.gb_Export.Location = new System.Drawing.Point(1379, 21);
            this.gb_Export.Name = "gb_Export";
            this.gb_Export.Size = new System.Drawing.Size(183, 608);
            this.gb_Export.TabIndex = 23;
            this.gb_Export.TabStop = false;
            // 
            // btn_Edit
            // 
            this.btn_Edit.BackColor = System.Drawing.Color.Orange;
            this.btn_Edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Edit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Edit.ForeColor = System.Drawing.Color.White;
            this.btn_Edit.Location = new System.Drawing.Point(19, 172);
            this.btn_Edit.Name = "btn_Edit";
            this.btn_Edit.Size = new System.Drawing.Size(158, 40);
            this.btn_Edit.TabIndex = 27;
            this.btn_Edit.Text = "Edit";
            this.btn_Edit.UseVisualStyleBackColor = false;
            // 
            // btn_View
            // 
            this.btn_View.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_View.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_View.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_View.ForeColor = System.Drawing.Color.White;
            this.btn_View.Location = new System.Drawing.Point(19, 241);
            this.btn_View.Name = "btn_View";
            this.btn_View.Size = new System.Drawing.Size(158, 40);
            this.btn_View.TabIndex = 26;
            this.btn_View.Text = "View";
            this.btn_View.UseVisualStyleBackColor = false;
            // 
            // btn_Export
            // 
            this.btn_Export.BackColor = System.Drawing.Color.DarkOrange;
            this.btn_Export.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Export.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Export.ForeColor = System.Drawing.Color.White;
            this.btn_Export.Location = new System.Drawing.Point(19, 100);
            this.btn_Export.Name = "btn_Export";
            this.btn_Export.Size = new System.Drawing.Size(158, 40);
            this.btn_Export.TabIndex = 25;
            this.btn_Export.Text = "Export";
            this.btn_Export.UseVisualStyleBackColor = false;
            // 
            // btn_Import
            // 
            this.btn_Import.BackColor = System.Drawing.Color.Peru;
            this.btn_Import.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Import.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Import.ForeColor = System.Drawing.Color.White;
            this.btn_Import.Location = new System.Drawing.Point(19, 31);
            this.btn_Import.Name = "btn_Import";
            this.btn_Import.Size = new System.Drawing.Size(158, 40);
            this.btn_Import.TabIndex = 24;
            this.btn_Import.Text = "Import";
            this.btn_Import.UseVisualStyleBackColor = false;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_Pag);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1580, 731);
            this.tabControl1.TabIndex = 1;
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
            this.tab_Pag.Text = "Add Supplier";
            this.tab_Pag.UseVisualStyleBackColor = true;
            // 
            // gb_Add_Add_Marchant_Details
            // 
            this.gb_Add_Add_Marchant_Details.BackColor = System.Drawing.Color.White;
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_View_Supplier);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.groupBox1);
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
            // gb_View_Supplier
            // 
            this.gb_View_Supplier.Controls.Add(this.dgv_Category);
            this.gb_View_Supplier.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_View_Supplier.Location = new System.Drawing.Point(4, 162);
            this.gb_View_Supplier.Name = "gb_View_Supplier";
            this.gb_View_Supplier.Size = new System.Drawing.Size(1375, 293);
            this.gb_View_Supplier.TabIndex = 32;
            this.gb_View_Supplier.TabStop = false;
            // 
            // dgv_Category
            // 
            this.dgv_Category.AllowUserToAddRows = false;
            this.dgv_Category.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            this.dgv_Category.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_Category.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_Category.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Category.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Category.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.category_name,
            this.supplier_name});
            this.dgv_Category.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Category.Location = new System.Drawing.Point(3, 20);
            this.dgv_Category.Name = "dgv_Category";
            this.dgv_Category.RowHeadersWidth = 51;
            this.dgv_Category.RowTemplate.Height = 24;
            this.dgv_Category.Size = new System.Drawing.Size(1369, 270);
            this.dgv_Category.TabIndex = 0;
            this.dgv_Category.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_Category_CellContentClick);
            // 
            // ID
            // 
            this.ID.HeaderText = "cat ID";
            this.ID.MinimumWidth = 6;
            this.ID.Name = "ID";
            // 
            // category_name
            // 
            this.category_name.HeaderText = "Category Name";
            this.category_name.MinimumWidth = 6;
            this.category_name.Name = "category_name";
            // 
            // supplier_name
            // 
            this.supplier_name.HeaderText = "Supplier Name";
            this.supplier_name.MinimumWidth = 6;
            this.supplier_name.Name = "supplier_name";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_Add);
            this.groupBox1.Controls.Add(this.tb_Category_Name);
            this.groupBox1.Controls.Add(this.lbl_Category_ID);
            this.groupBox1.Controls.Add(this.cmb_Supplier_Name);
            this.groupBox1.Controls.Add(this.lbl_Category_Name);
            this.groupBox1.Controls.Add(this.lbl_Supplier_Name);
            this.groupBox1.Controls.Add(this.tb_Catagory_ID);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Location = new System.Drawing.Point(4, 21);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1375, 141);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Add Category";
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(498, 86);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(95, 43);
            this.btn_Add.TabIndex = 30;
            this.btn_Add.Text = "ADD";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // tb_Category_Name
            // 
            this.tb_Category_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Category_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Category_Name.Location = new System.Drawing.Point(230, 98);
            this.tb_Category_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Category_Name.MaxLength = 40;
            this.tb_Category_Name.Name = "tb_Category_Name";
            this.tb_Category_Name.Size = new System.Drawing.Size(227, 36);
            this.tb_Category_Name.TabIndex = 26;
            // 
            // lbl_Category_ID
            // 
            this.lbl_Category_ID.AutoSize = true;
            this.lbl_Category_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Category_ID.Location = new System.Drawing.Point(18, 39);
            this.lbl_Category_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Category_ID.Name = "lbl_Category_ID";
            this.lbl_Category_ID.Size = new System.Drawing.Size(160, 29);
            this.lbl_Category_ID.TabIndex = 28;
            this.lbl_Category_ID.Text = "Category ID :";
            // 
            // cmb_Supplier_Name
            // 
            this.cmb_Supplier_Name.BackColor = System.Drawing.SystemColors.Info;
            this.cmb_Supplier_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Supplier_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Supplier_Name.FormattingEnabled = true;
            this.cmb_Supplier_Name.Location = new System.Drawing.Point(685, 31);
            this.cmb_Supplier_Name.Name = "cmb_Supplier_Name";
            this.cmb_Supplier_Name.Size = new System.Drawing.Size(273, 37);
            this.cmb_Supplier_Name.TabIndex = 25;
            // 
            // lbl_Category_Name
            // 
            this.lbl_Category_Name.AutoSize = true;
            this.lbl_Category_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Category_Name.Location = new System.Drawing.Point(18, 98);
            this.lbl_Category_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Category_Name.Name = "lbl_Category_Name";
            this.lbl_Category_Name.Size = new System.Drawing.Size(204, 29);
            this.lbl_Category_Name.TabIndex = 27;
            this.lbl_Category_Name.Text = "Category Name :";
            // 
            // lbl_Supplier_Name
            // 
            this.lbl_Supplier_Name.AutoSize = true;
            this.lbl_Supplier_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Supplier_Name.Location = new System.Drawing.Point(476, 34);
            this.lbl_Supplier_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Supplier_Name.Name = "lbl_Supplier_Name";
            this.lbl_Supplier_Name.Size = new System.Drawing.Size(195, 29);
            this.lbl_Supplier_Name.TabIndex = 29;
            this.lbl_Supplier_Name.Text = "Supplier Name :";
            // 
            // tb_Catagory_ID
            // 
            this.tb_Catagory_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Catagory_ID.Enabled = false;
            this.tb_Catagory_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Catagory_ID.Location = new System.Drawing.Point(230, 36);
            this.tb_Catagory_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Catagory_ID.MaxLength = 5;
            this.tb_Catagory_ID.Name = "tb_Catagory_ID";
            this.tb_Catagory_ID.Size = new System.Drawing.Size(227, 36);
            this.tb_Catagory_ID.TabIndex = 24;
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
            this.btn_Submit.Click += new System.EventHandler(this.btn_Submit_Click);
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
            // frm_Add_Category
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1580, 731);
            this.Controls.Add(this.tabControl1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_Category";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Category";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_Add_Category_Load);
            this.tb_Bink_Details.ResumeLayout(false);
            this.tb_Bink_Details.PerformLayout();
            this.gb_Export.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tab_Pag.ResumeLayout(false);
            this.gb_Add_Add_Marchant_Details.ResumeLayout(false);
            this.gb_View_Supplier.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Category)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Panel tb_Bink_Details;
        private System.Windows.Forms.DateTimePicker dtp_Category_Date;
        private System.Windows.Forms.GroupBox gb_Export;
        private System.Windows.Forms.Button btn_View;
        private System.Windows.Forms.Button btn_Export;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_Pag;
        private System.Windows.Forms.GroupBox gb_Add_Add_Marchant_Details;
        private System.Windows.Forms.Button btn_Submit;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.ComboBox cmb_Supplier_Name;
        private System.Windows.Forms.Label lbl_Supplier_Name;
        private System.Windows.Forms.TextBox tb_Catagory_ID;
        private System.Windows.Forms.TextBox tb_Category_Name;
        private System.Windows.Forms.Label lbl_Category_Name;
        private System.Windows.Forms.Label lbl_Category_ID;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox gb_View_Supplier;
        private System.Windows.Forms.DataGridView dgv_Category;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Import;
        private System.Windows.Forms.Button btn_Edit;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn category_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn supplier_name;
    }
}