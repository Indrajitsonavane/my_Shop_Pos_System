
namespace My_Shop_Billing_System.Forms.Product
{
    partial class frm_Add_Product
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.tab_Pag = new System.Windows.Forms.TabPage();
            this.gb_Add_Add_Marchant_Details = new System.Windows.Forms.GroupBox();
            this.gb_Gread = new System.Windows.Forms.GroupBox();
            this.dgv_add_product = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.product_name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.category = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.purchase_price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sale_price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.opening_stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mrp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bercode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.gb_Add_Produt = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Genrate_Barcode = new System.Windows.Forms.Button();
            this.cmb_supplier_Name = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Supplier_Name = new System.Windows.Forms.Label();
            this.lbl_MRP = new System.Windows.Forms.Label();
            this.tb_MRP = new System.Windows.Forms.TextBox();
            this.lbl_Barcode = new System.Windows.Forms.Label();
            this.tb_Barcode = new System.Windows.Forms.TextBox();
            this.lbl_Opening_Stock = new System.Windows.Forms.Label();
            this.tb_Opening_Stock = new System.Windows.Forms.TextBox();
            this.cmb_Unit = new System.Windows.Forms.ComboBox();
            this.lbl_Unit = new System.Windows.Forms.Label();
            this.lbl_Purchase_Price = new System.Windows.Forms.Label();
            this.lbl_Sales_Price = new System.Windows.Forms.Label();
            this.tb_Purchase_Price = new System.Windows.Forms.TextBox();
            this.tb_Sales_Prise = new System.Windows.Forms.TextBox();
            this.lbl_Product_Name = new System.Windows.Forms.Label();
            this.tb_Product_Name = new System.Windows.Forms.TextBox();
            this.cmb_Category = new System.Windows.Forms.ComboBox();
            this.lbl_Product_ID = new System.Windows.Forms.Label();
            this.lbl_Category = new System.Windows.Forms.Label();
            this.tb_Product_ID = new System.Windows.Forms.TextBox();
            this.tb_Bink_Details = new System.Windows.Forms.Panel();
            this.lbl_Header = new System.Windows.Forms.Label();
            this.dtp_Product_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_Pag.SuspendLayout();
            this.gb_Add_Add_Marchant_Details.SuspendLayout();
            this.gb_Gread.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_add_product)).BeginInit();
            this.gb_Add_Produt.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tb_Bink_Details.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.SuspendLayout();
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
            // tab_Pag
            // 
            this.tab_Pag.Controls.Add(this.gb_Add_Add_Marchant_Details);
            this.tab_Pag.Controls.Add(this.tb_Bink_Details);
            this.tab_Pag.Location = new System.Drawing.Point(4, 25);
            this.tab_Pag.Name = "tab_Pag";
            this.tab_Pag.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Pag.Size = new System.Drawing.Size(1572, 702);
            this.tab_Pag.TabIndex = 0;
            this.tab_Pag.Text = "Add Product";
            this.tab_Pag.UseVisualStyleBackColor = true;
            // 
            // gb_Add_Add_Marchant_Details
            // 
            this.gb_Add_Add_Marchant_Details.BackColor = System.Drawing.Color.White;
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Gread);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Add_Produt);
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
            // gb_Gread
            // 
            this.gb_Gread.Controls.Add(this.dgv_add_product);
            this.gb_Gread.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Gread.Location = new System.Drawing.Point(4, 221);
            this.gb_Gread.Name = "gb_Gread";
            this.gb_Gread.Size = new System.Drawing.Size(1558, 307);
            this.gb_Gread.TabIndex = 25;
            this.gb_Gread.TabStop = false;
            // 
            // dgv_add_product
            // 
            this.dgv_add_product.AllowUserToAddRows = false;
            this.dgv_add_product.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopLeft;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgv_add_product.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgv_add_product.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_add_product.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_add_product.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgv_add_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_add_product.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.product_name,
            this.category,
            this.purchase_price,
            this.sale_price,
            this.opening_stock,
            this.unit,
            this.mrp,
            this.bercode});
            this.dgv_add_product.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_add_product.Location = new System.Drawing.Point(3, 20);
            this.dgv_add_product.Name = "dgv_add_product";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgv_add_product.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgv_add_product.RowHeadersWidth = 51;
            this.dgv_add_product.RowTemplate.Height = 24;
            this.dgv_add_product.Size = new System.Drawing.Size(1552, 284);
            this.dgv_add_product.TabIndex = 0;
            this.dgv_add_product.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_add_product_CellContentClick);
            // 
            // id
            // 
            this.id.HeaderText = "ID";
            this.id.MinimumWidth = 6;
            this.id.Name = "id";
            // 
            // product_name
            // 
            this.product_name.HeaderText = "Product Name";
            this.product_name.MinimumWidth = 6;
            this.product_name.Name = "product_name";
            // 
            // category
            // 
            this.category.HeaderText = "Category";
            this.category.MinimumWidth = 6;
            this.category.Name = "category";
            // 
            // purchase_price
            // 
            this.purchase_price.HeaderText = "Purchase Price";
            this.purchase_price.MinimumWidth = 6;
            this.purchase_price.Name = "purchase_price";
            // 
            // sale_price
            // 
            this.sale_price.HeaderText = "Sale Price";
            this.sale_price.MinimumWidth = 6;
            this.sale_price.Name = "sale_price";
            // 
            // opening_stock
            // 
            this.opening_stock.HeaderText = "Opening Stock";
            this.opening_stock.MinimumWidth = 6;
            this.opening_stock.Name = "opening_stock";
            // 
            // unit
            // 
            this.unit.HeaderText = "Unit";
            this.unit.MinimumWidth = 6;
            this.unit.Name = "unit";
            // 
            // mrp
            // 
            this.mrp.HeaderText = "M.R.P";
            this.mrp.MinimumWidth = 6;
            this.mrp.Name = "mrp";
            // 
            // bercode
            // 
            this.bercode.HeaderText = "Barcode";
            this.bercode.MinimumWidth = 6;
            this.bercode.Name = "bercode";
            // 
            // gb_Add_Produt
            // 
            this.gb_Add_Produt.Controls.Add(this.groupBox1);
            this.gb_Add_Produt.Controls.Add(this.cmb_supplier_Name);
            this.gb_Add_Produt.Controls.Add(this.label3);
            this.gb_Add_Produt.Controls.Add(this.label2);
            this.gb_Add_Produt.Controls.Add(this.label1);
            this.gb_Add_Produt.Controls.Add(this.lbl_Supplier_Name);
            this.gb_Add_Produt.Controls.Add(this.lbl_MRP);
            this.gb_Add_Produt.Controls.Add(this.tb_MRP);
            this.gb_Add_Produt.Controls.Add(this.lbl_Barcode);
            this.gb_Add_Produt.Controls.Add(this.tb_Barcode);
            this.gb_Add_Produt.Controls.Add(this.lbl_Opening_Stock);
            this.gb_Add_Produt.Controls.Add(this.tb_Opening_Stock);
            this.gb_Add_Produt.Controls.Add(this.cmb_Unit);
            this.gb_Add_Produt.Controls.Add(this.lbl_Unit);
            this.gb_Add_Produt.Controls.Add(this.lbl_Purchase_Price);
            this.gb_Add_Produt.Controls.Add(this.lbl_Sales_Price);
            this.gb_Add_Produt.Controls.Add(this.tb_Purchase_Price);
            this.gb_Add_Produt.Controls.Add(this.tb_Sales_Prise);
            this.gb_Add_Produt.Controls.Add(this.lbl_Product_Name);
            this.gb_Add_Produt.Controls.Add(this.tb_Product_Name);
            this.gb_Add_Produt.Controls.Add(this.cmb_Category);
            this.gb_Add_Produt.Controls.Add(this.lbl_Product_ID);
            this.gb_Add_Produt.Controls.Add(this.lbl_Category);
            this.gb_Add_Produt.Controls.Add(this.tb_Product_ID);
            this.gb_Add_Produt.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Add_Produt.Location = new System.Drawing.Point(4, 21);
            this.gb_Add_Produt.Name = "gb_Add_Produt";
            this.gb_Add_Produt.Size = new System.Drawing.Size(1558, 200);
            this.gb_Add_Produt.TabIndex = 24;
            this.gb_Add_Produt.TabStop = false;
            this.gb_Add_Produt.Tag = "";
            this.gb_Add_Produt.Text = "Add Produt";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btn_Add);
            this.groupBox1.Controls.Add(this.btn_Genrate_Barcode);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox1.Location = new System.Drawing.Point(1355, 20);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 177);
            this.groupBox1.TabIndex = 48;
            this.groupBox1.TabStop = false;
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(17, 102);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(145, 48);
            this.btn_Add.TabIndex = 32;
            this.btn_Add.Text = "ADD";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_Genrate_Barcode
            // 
            this.btn_Genrate_Barcode.BackColor = System.Drawing.Color.IndianRed;
            this.btn_Genrate_Barcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Genrate_Barcode.ForeColor = System.Drawing.Color.White;
            this.btn_Genrate_Barcode.Location = new System.Drawing.Point(14, 25);
            this.btn_Genrate_Barcode.Name = "btn_Genrate_Barcode";
            this.btn_Genrate_Barcode.Size = new System.Drawing.Size(180, 56);
            this.btn_Genrate_Barcode.TabIndex = 33;
            this.btn_Genrate_Barcode.Text = "Genrate Barcode";
            this.btn_Genrate_Barcode.UseVisualStyleBackColor = false;
            this.btn_Genrate_Barcode.Click += new System.EventHandler(this.btn_Genrate_Barcode_Click);
            // 
            // cmb_supplier_Name
            // 
            this.cmb_supplier_Name.AutoCompleteCustomSource.AddRange(new string[] {
            "temp"});
            this.cmb_supplier_Name.BackColor = System.Drawing.SystemColors.Info;
            this.cmb_supplier_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_supplier_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_supplier_Name.FormattingEnabled = true;
            this.cmb_supplier_Name.Location = new System.Drawing.Point(1178, 26);
            this.cmb_supplier_Name.Name = "cmb_supplier_Name";
            this.cmb_supplier_Name.Size = new System.Drawing.Size(259, 37);
            this.cmb_supplier_Name.TabIndex = 46;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(1253, 144);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 39);
            this.label3.TabIndex = 44;
            this.label3.Text = "₹";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(826, 82);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 39);
            this.label2.TabIndex = 43;
            this.label2.Text = "₹";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(702, 28);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 39);
            this.label1.TabIndex = 42;
            this.label1.Text = "₹";
            // 
            // lbl_Supplier_Name
            // 
            this.lbl_Supplier_Name.AutoSize = true;
            this.lbl_Supplier_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Supplier_Name.Location = new System.Drawing.Point(966, 29);
            this.lbl_Supplier_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Supplier_Name.Name = "lbl_Supplier_Name";
            this.lbl_Supplier_Name.Size = new System.Drawing.Size(195, 29);
            this.lbl_Supplier_Name.TabIndex = 41;
            this.lbl_Supplier_Name.Text = "Supplier Name :";
            // 
            // lbl_MRP
            // 
            this.lbl_MRP.AutoSize = true;
            this.lbl_MRP.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MRP.Location = new System.Drawing.Point(893, 148);
            this.lbl_MRP.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_MRP.Name = "lbl_MRP";
            this.lbl_MRP.Size = new System.Drawing.Size(111, 29);
            this.lbl_MRP.TabIndex = 38;
            this.lbl_MRP.Text = "M. R. P :";
            // 
            // tb_MRP
            // 
            this.tb_MRP.BackColor = System.Drawing.SystemColors.Info;
            this.tb_MRP.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_MRP.Location = new System.Drawing.Point(1021, 145);
            this.tb_MRP.Margin = new System.Windows.Forms.Padding(4);
            this.tb_MRP.MaxLength = 10;
            this.tb_MRP.Name = "tb_MRP";
            this.tb_MRP.Size = new System.Drawing.Size(224, 36);
            this.tb_MRP.TabIndex = 39;
            this.tb_MRP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_MRP_KeyPress);
            // 
            // lbl_Barcode
            // 
            this.lbl_Barcode.AutoSize = true;
            this.lbl_Barcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Barcode.Location = new System.Drawing.Point(888, 85);
            this.lbl_Barcode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Barcode.Name = "lbl_Barcode";
            this.lbl_Barcode.Size = new System.Drawing.Size(121, 29);
            this.lbl_Barcode.TabIndex = 35;
            this.lbl_Barcode.Text = "Barcode :";
            // 
            // tb_Barcode
            // 
            this.tb_Barcode.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Barcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Barcode.Location = new System.Drawing.Point(1017, 81);
            this.tb_Barcode.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Barcode.MaxLength = 80;
            this.tb_Barcode.Name = "tb_Barcode";
            this.tb_Barcode.Size = new System.Drawing.Size(261, 36);
            this.tb_Barcode.TabIndex = 34;
            this.tb_Barcode.TextChanged += new System.EventHandler(this.tb_Barcode_TextChanged);
            this.tb_Barcode.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Barcode_KeyPress);
            // 
            // lbl_Opening_Stock
            // 
            this.lbl_Opening_Stock.AutoSize = true;
            this.lbl_Opening_Stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Opening_Stock.Location = new System.Drawing.Point(470, 146);
            this.lbl_Opening_Stock.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Opening_Stock.Name = "lbl_Opening_Stock";
            this.lbl_Opening_Stock.Size = new System.Drawing.Size(193, 29);
            this.lbl_Opening_Stock.TabIndex = 33;
            this.lbl_Opening_Stock.Text = "Opening Stock :";
            // 
            // tb_Opening_Stock
            // 
            this.tb_Opening_Stock.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Opening_Stock.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Opening_Stock.Location = new System.Drawing.Point(675, 144);
            this.tb_Opening_Stock.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Opening_Stock.MaxLength = 80;
            this.tb_Opening_Stock.Name = "tb_Opening_Stock";
            this.tb_Opening_Stock.Size = new System.Drawing.Size(174, 36);
            this.tb_Opening_Stock.TabIndex = 32;
            this.tb_Opening_Stock.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Sales_Prise_KeyPress);
            // 
            // cmb_Unit
            // 
            this.cmb_Unit.AutoCompleteCustomSource.AddRange(new string[] {
            "kg",
            "cm"});
            this.cmb_Unit.BackColor = System.Drawing.SystemColors.Info;
            this.cmb_Unit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Unit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Unit.FormattingEnabled = true;
            this.cmb_Unit.Items.AddRange(new object[] {
            "kg",
            "ml"});
            this.cmb_Unit.Location = new System.Drawing.Point(833, 23);
            this.cmb_Unit.Name = "cmb_Unit";
            this.cmb_Unit.Size = new System.Drawing.Size(126, 37);
            this.cmb_Unit.TabIndex = 20;
            // 
            // lbl_Unit
            // 
            this.lbl_Unit.AutoSize = true;
            this.lbl_Unit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Unit.Location = new System.Drawing.Point(749, 28);
            this.lbl_Unit.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Unit.Name = "lbl_Unit";
            this.lbl_Unit.Size = new System.Drawing.Size(72, 29);
            this.lbl_Unit.TabIndex = 19;
            this.lbl_Unit.Text = "Unit :";
            // 
            // lbl_Purchase_Price
            // 
            this.lbl_Purchase_Price.AutoSize = true;
            this.lbl_Purchase_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Purchase_Price.Location = new System.Drawing.Point(316, 28);
            this.lbl_Purchase_Price.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Purchase_Price.Name = "lbl_Purchase_Price";
            this.lbl_Purchase_Price.Size = new System.Drawing.Size(199, 29);
            this.lbl_Purchase_Price.TabIndex = 16;
            this.lbl_Purchase_Price.Text = "Purchase Price :";
            // 
            // lbl_Sales_Price
            // 
            this.lbl_Sales_Price.AutoSize = true;
            this.lbl_Sales_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Sales_Price.Location = new System.Drawing.Point(466, 85);
            this.lbl_Sales_Price.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Sales_Price.Name = "lbl_Sales_Price";
            this.lbl_Sales_Price.Size = new System.Drawing.Size(156, 29);
            this.lbl_Sales_Price.TabIndex = 17;
            this.lbl_Sales_Price.Text = "Sales Price :";
            // 
            // tb_Purchase_Price
            // 
            this.tb_Purchase_Price.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Purchase_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Purchase_Price.Location = new System.Drawing.Point(526, 29);
            this.tb_Purchase_Price.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Purchase_Price.MaxLength = 10;
            this.tb_Purchase_Price.Name = "tb_Purchase_Price";
            this.tb_Purchase_Price.Size = new System.Drawing.Size(168, 36);
            this.tb_Purchase_Price.TabIndex = 15;
            this.tb_Purchase_Price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Purchase_Price_KeyPress);
            // 
            // tb_Sales_Prise
            // 
            this.tb_Sales_Prise.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Sales_Prise.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Sales_Prise.Location = new System.Drawing.Point(630, 82);
            this.tb_Sales_Prise.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Sales_Prise.MaxLength = 10;
            this.tb_Sales_Prise.Name = "tb_Sales_Prise";
            this.tb_Sales_Prise.Size = new System.Drawing.Size(188, 36);
            this.tb_Sales_Prise.TabIndex = 18;
            this.tb_Sales_Prise.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Sales_Prise_KeyPress);
            // 
            // lbl_Product_Name
            // 
            this.lbl_Product_Name.AutoSize = true;
            this.lbl_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product_Name.Location = new System.Drawing.Point(16, 141);
            this.lbl_Product_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Product_Name.Name = "lbl_Product_Name";
            this.lbl_Product_Name.Size = new System.Drawing.Size(189, 29);
            this.lbl_Product_Name.TabIndex = 14;
            this.lbl_Product_Name.Text = "Product Name :";
            // 
            // tb_Product_Name
            // 
            this.tb_Product_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Product_Name.Location = new System.Drawing.Point(216, 141);
            this.tb_Product_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Product_Name.MaxLength = 80;
            this.tb_Product_Name.Name = "tb_Product_Name";
            this.tb_Product_Name.Size = new System.Drawing.Size(230, 36);
            this.tb_Product_Name.TabIndex = 13;
            this.tb_Product_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Product_Name_KeyPress);
            // 
            // cmb_Category
            // 
            this.cmb_Category.AutoCompleteCustomSource.AddRange(new string[] {
            "temp"});
            this.cmb_Category.BackColor = System.Drawing.SystemColors.Info;
            this.cmb_Category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Category.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Category.FormattingEnabled = true;
            this.cmb_Category.Location = new System.Drawing.Point(217, 82);
            this.cmb_Category.Name = "cmb_Category";
            this.cmb_Category.Size = new System.Drawing.Size(230, 37);
            this.cmb_Category.TabIndex = 8;
            // 
            // lbl_Product_ID
            // 
            this.lbl_Product_ID.AutoSize = true;
            this.lbl_Product_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product_ID.Location = new System.Drawing.Point(17, 32);
            this.lbl_Product_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Product_ID.Name = "lbl_Product_ID";
            this.lbl_Product_ID.Size = new System.Drawing.Size(145, 29);
            this.lbl_Product_ID.TabIndex = 10;
            this.lbl_Product_ID.Text = "Product ID :";
            // 
            // lbl_Category
            // 
            this.lbl_Category.AutoSize = true;
            this.lbl_Category.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Category.Location = new System.Drawing.Point(17, 85);
            this.lbl_Category.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Category.Name = "lbl_Category";
            this.lbl_Category.Size = new System.Drawing.Size(129, 29);
            this.lbl_Category.TabIndex = 12;
            this.lbl_Category.Text = "Category :";
            // 
            // tb_Product_ID
            // 
            this.tb_Product_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Product_ID.Enabled = false;
            this.tb_Product_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Product_ID.Location = new System.Drawing.Point(182, 28);
            this.tb_Product_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Product_ID.MaxLength = 5;
            this.tb_Product_ID.Name = "tb_Product_ID";
            this.tb_Product_ID.Size = new System.Drawing.Size(117, 36);
            this.tb_Product_ID.TabIndex = 7;
            // 
            // tb_Bink_Details
            // 
            this.tb_Bink_Details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.tb_Bink_Details.Controls.Add(this.lbl_Header);
            this.tb_Bink_Details.Controls.Add(this.dtp_Product_Date);
            this.tb_Bink_Details.Controls.Add(this.lbl_Date);
            this.tb_Bink_Details.Dock = System.Windows.Forms.DockStyle.Top;
            this.tb_Bink_Details.Location = new System.Drawing.Point(3, 3);
            this.tb_Bink_Details.Name = "tb_Bink_Details";
            this.tb_Bink_Details.Size = new System.Drawing.Size(1566, 63);
            this.tb_Bink_Details.TabIndex = 11;
            // 
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Header.Location = new System.Drawing.Point(97, 13);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(269, 39);
            this.lbl_Header.TabIndex = 0;
            this.lbl_Header.Text = "ADD PRODUCT";
            // 
            // dtp_Product_Date
            // 
            this.dtp_Product_Date.CalendarForeColor = System.Drawing.Color.Black;
            this.dtp_Product_Date.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.dtp_Product_Date.Dock = System.Windows.Forms.DockStyle.Right;
            this.dtp_Product_Date.Enabled = false;
            this.dtp_Product_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Product_Date.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtp_Product_Date.Location = new System.Drawing.Point(1376, 0);
            this.dtp_Product_Date.Name = "dtp_Product_Date";
            this.dtp_Product_Date.Size = new System.Drawing.Size(190, 26);
            this.dtp_Product_Date.TabIndex = 4;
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
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_Pag);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1580, 731);
            this.tabControl1.TabIndex = 2;
            // 
            // frm_Add_Product
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1580, 731);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_Product";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Product";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_Add_Product_Load);
            this.tab_Pag.ResumeLayout(false);
            this.gb_Add_Add_Marchant_Details.ResumeLayout(false);
            this.gb_Gread.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_add_product)).EndInit();
            this.gb_Add_Produt.ResumeLayout(false);
            this.gb_Add_Produt.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.tb_Bink_Details.ResumeLayout(false);
            this.tb_Bink_Details.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_Submit;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.TabPage tab_Pag;
        private System.Windows.Forms.GroupBox gb_Add_Add_Marchant_Details;
        private System.Windows.Forms.GroupBox gb_Add_Produt;
        private System.Windows.Forms.Panel tb_Bink_Details;
        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.DateTimePicker dtp_Product_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.ComboBox cmb_Category;
        private System.Windows.Forms.Label lbl_Product_ID;
        private System.Windows.Forms.Label lbl_Category;
        private System.Windows.Forms.TextBox tb_Product_ID;
        private System.Windows.Forms.Label lbl_Product_Name;
        private System.Windows.Forms.TextBox tb_Product_Name;
        private System.Windows.Forms.Label lbl_Purchase_Price;
        private System.Windows.Forms.Label lbl_Sales_Price;
        private System.Windows.Forms.TextBox tb_Purchase_Price;
        private System.Windows.Forms.TextBox tb_Sales_Prise;
        private System.Windows.Forms.Label lbl_Opening_Stock;
        private System.Windows.Forms.TextBox tb_Opening_Stock;
        private System.Windows.Forms.GroupBox gb_Gread;
        private System.Windows.Forms.DataGridView dgv_add_product;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Supplier_Name;
        private System.Windows.Forms.Label lbl_MRP;
        private System.Windows.Forms.TextBox tb_MRP;
        private System.Windows.Forms.Label lbl_Barcode;
        private System.Windows.Forms.TextBox tb_Barcode;
        private System.Windows.Forms.ComboBox cmb_Unit;
        private System.Windows.Forms.Label lbl_Unit;
        private System.Windows.Forms.ComboBox cmb_supplier_Name;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Button btn_Genrate_Barcode;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn product_name;
        private System.Windows.Forms.DataGridViewTextBoxColumn category;
        private System.Windows.Forms.DataGridViewTextBoxColumn purchase_price;
        private System.Windows.Forms.DataGridViewTextBoxColumn sale_price;
        private System.Windows.Forms.DataGridViewTextBoxColumn opening_stock;
        private System.Windows.Forms.DataGridViewTextBoxColumn unit;
        private System.Windows.Forms.DataGridViewTextBoxColumn mrp;
        private System.Windows.Forms.DataGridViewTextBoxColumn bercode;
    }
}