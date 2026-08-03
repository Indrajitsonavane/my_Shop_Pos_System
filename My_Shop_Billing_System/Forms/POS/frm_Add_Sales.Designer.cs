
namespace My_Shop_Billing_System.Forms.POS
{
    partial class frm_Add_Sales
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_Pag = new System.Windows.Forms.TabPage();
            this.gb_Add_Add_Marchant_Details = new System.Windows.Forms.GroupBox();
            this.gb_Total_Bill = new System.Windows.Forms.GroupBox();
            this.lbl_Tot_items = new System.Windows.Forms.Label();
            this.tb_Tot_items = new System.Windows.Forms.TextBox();
            this.tb_Final_Bill = new System.Windows.Forms.TextBox();
            this.tb_Discount = new System.Windows.Forms.TextBox();
            this.tb_Total_Bill = new System.Windows.Forms.TextBox();
            this.lbl_Tot_Bill = new System.Windows.Forms.Label();
            this.lbl_Percentage = new System.Windows.Forms.Label();
            this.lbl_Discount = new System.Windows.Forms.Label();
            this.lbl_Bill = new System.Windows.Forms.Label();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.gb_gread = new System.Windows.Forms.GroupBox();
            this.dgv_bill = new System.Windows.Forms.DataGridView();
            this.gb_Add_Customer = new System.Windows.Forms.GroupBox();
            this.lbl_resent_Bill = new System.Windows.Forms.Label();
            this.tb_Recent_Bill = new System.Windows.Forms.TextBox();
            this.lbl_Tot_Bills_Today = new System.Windows.Forms.Label();
            this.tb_Tot_Bills_Today = new System.Windows.Forms.TextBox();
            this.lbl_MRP = new System.Windows.Forms.Label();
            this.tb_MRP = new System.Windows.Forms.TextBox();
            this.lbl_Product_Total = new System.Windows.Forms.Label();
            this.tb_Product_Total = new System.Windows.Forms.TextBox();
            this.lbl_Quantity = new System.Windows.Forms.Label();
            this.tb_Quantity = new System.Windows.Forms.TextBox();
            this.lbl_Customer_ID = new System.Windows.Forms.Label();
            this.lbl_Barcode = new System.Windows.Forms.Label();
            this.lbl_Customer_Name = new System.Windows.Forms.Label();
            this.tb_Coustomer_ID = new System.Windows.Forms.TextBox();
            this.tb_Barcode = new System.Windows.Forms.TextBox();
            this.tb_Costomer_Name = new System.Windows.Forms.TextBox();
            this.gb_Manu = new System.Windows.Forms.GroupBox();
            this.lbl_Preview = new System.Windows.Forms.Label();
            this.cmb_Preview = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_Print = new System.Windows.Forms.ComboBox();
            this.lbl_Recent_Bill = new System.Windows.Forms.Panel();
            this.lbl_Header = new System.Windows.Forms.Label();
            this.dtp_Merchant_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tab_Pag.SuspendLayout();
            this.gb_Add_Add_Marchant_Details.SuspendLayout();
            this.gb_Total_Bill.SuspendLayout();
            this.gb_gread.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bill)).BeginInit();
            this.gb_Add_Customer.SuspendLayout();
            this.gb_Manu.SuspendLayout();
            this.lbl_Recent_Bill.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_Pag);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1756, 765);
            this.tabControl1.TabIndex = 3;
            // 
            // tab_Pag
            // 
            this.tab_Pag.Controls.Add(this.gb_Add_Add_Marchant_Details);
            this.tab_Pag.Controls.Add(this.lbl_Recent_Bill);
            this.tab_Pag.Location = new System.Drawing.Point(4, 25);
            this.tab_Pag.Name = "tab_Pag";
            this.tab_Pag.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Pag.Size = new System.Drawing.Size(1748, 736);
            this.tab_Pag.TabIndex = 0;
            this.tab_Pag.Text = "Add Bills";
            this.tab_Pag.UseVisualStyleBackColor = true;
            // 
            // gb_Add_Add_Marchant_Details
            // 
            this.gb_Add_Add_Marchant_Details.BackColor = System.Drawing.Color.White;
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Total_Bill);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_gread);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Add_Customer);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Manu);
            this.gb_Add_Add_Marchant_Details.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_Add_Add_Marchant_Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gb_Add_Add_Marchant_Details.Location = new System.Drawing.Point(3, 66);
            this.gb_Add_Add_Marchant_Details.Margin = new System.Windows.Forms.Padding(4);
            this.gb_Add_Add_Marchant_Details.Name = "gb_Add_Add_Marchant_Details";
            this.gb_Add_Add_Marchant_Details.Padding = new System.Windows.Forms.Padding(4);
            this.gb_Add_Add_Marchant_Details.Size = new System.Drawing.Size(1742, 667);
            this.gb_Add_Add_Marchant_Details.TabIndex = 12;
            this.gb_Add_Add_Marchant_Details.TabStop = false;
            // 
            // gb_Total_Bill
            // 
            this.gb_Total_Bill.Controls.Add(this.lbl_Tot_items);
            this.gb_Total_Bill.Controls.Add(this.tb_Tot_items);
            this.gb_Total_Bill.Controls.Add(this.tb_Final_Bill);
            this.gb_Total_Bill.Controls.Add(this.tb_Discount);
            this.gb_Total_Bill.Controls.Add(this.tb_Total_Bill);
            this.gb_Total_Bill.Controls.Add(this.lbl_Tot_Bill);
            this.gb_Total_Bill.Controls.Add(this.lbl_Percentage);
            this.gb_Total_Bill.Controls.Add(this.lbl_Discount);
            this.gb_Total_Bill.Controls.Add(this.lbl_Bill);
            this.gb_Total_Bill.Controls.Add(this.btn_Submit);
            this.gb_Total_Bill.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gb_Total_Bill.Location = new System.Drawing.Point(4, 510);
            this.gb_Total_Bill.Name = "gb_Total_Bill";
            this.gb_Total_Bill.Size = new System.Drawing.Size(1580, 153);
            this.gb_Total_Bill.TabIndex = 29;
            this.gb_Total_Bill.TabStop = false;
            // 
            // lbl_Tot_items
            // 
            this.lbl_Tot_items.AutoSize = true;
            this.lbl_Tot_items.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Tot_items.Location = new System.Drawing.Point(36, 42);
            this.lbl_Tot_items.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Tot_items.Name = "lbl_Tot_items";
            this.lbl_Tot_items.Size = new System.Drawing.Size(131, 26);
            this.lbl_Tot_items.TabIndex = 46;
            this.lbl_Tot_items.Text = "Total Items :";
            // 
            // tb_Tot_items
            // 
            this.tb_Tot_items.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Tot_items.Enabled = false;
            this.tb_Tot_items.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Tot_items.Location = new System.Drawing.Point(186, 39);
            this.tb_Tot_items.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Tot_items.MaxLength = 100;
            this.tb_Tot_items.Name = "tb_Tot_items";
            this.tb_Tot_items.Size = new System.Drawing.Size(82, 32);
            this.tb_Tot_items.TabIndex = 45;
            // 
            // tb_Final_Bill
            // 
            this.tb_Final_Bill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tb_Final_Bill.Enabled = false;
            this.tb_Final_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 35F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Final_Bill.Location = new System.Drawing.Point(1314, 45);
            this.tb_Final_Bill.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Final_Bill.MaxLength = 10;
            this.tb_Final_Bill.Name = "tb_Final_Bill";
            this.tb_Final_Bill.Size = new System.Drawing.Size(227, 74);
            this.tb_Final_Bill.TabIndex = 27;
            // 
            // tb_Discount
            // 
            this.tb_Discount.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Discount.Font = new System.Drawing.Font("Microsoft Sans Serif", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Discount.Location = new System.Drawing.Point(983, 58);
            this.tb_Discount.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Discount.MaxLength = 10;
            this.tb_Discount.Name = "tb_Discount";
            this.tb_Discount.Size = new System.Drawing.Size(140, 43);
            this.tb_Discount.TabIndex = 22;
            // 
            // tb_Total_Bill
            // 
            this.tb_Total_Bill.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Total_Bill.Enabled = false;
            this.tb_Total_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Total_Bill.Location = new System.Drawing.Point(671, 59);
            this.tb_Total_Bill.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Total_Bill.MaxLength = 10;
            this.tb_Total_Bill.Name = "tb_Total_Bill";
            this.tb_Total_Bill.Size = new System.Drawing.Size(179, 43);
            this.tb_Total_Bill.TabIndex = 28;
            // 
            // lbl_Tot_Bill
            // 
            this.lbl_Tot_Bill.AutoSize = true;
            this.lbl_Tot_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Tot_Bill.Location = new System.Drawing.Point(556, 65);
            this.lbl_Tot_Bill.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Tot_Bill.Name = "lbl_Tot_Bill";
            this.lbl_Tot_Bill.Size = new System.Drawing.Size(107, 26);
            this.lbl_Tot_Bill.TabIndex = 26;
            this.lbl_Tot_Bill.Text = "Total Bill :";
            // 
            // lbl_Percentage
            // 
            this.lbl_Percentage.AutoSize = true;
            this.lbl_Percentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Percentage.Location = new System.Drawing.Point(1131, 65);
            this.lbl_Percentage.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Percentage.Name = "lbl_Percentage";
            this.lbl_Percentage.Size = new System.Drawing.Size(35, 29);
            this.lbl_Percentage.TabIndex = 24;
            this.lbl_Percentage.Text = "%";
            // 
            // lbl_Discount
            // 
            this.lbl_Discount.AutoSize = true;
            this.lbl_Discount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Discount.Location = new System.Drawing.Point(875, 67);
            this.lbl_Discount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Discount.Name = "lbl_Discount";
            this.lbl_Discount.Size = new System.Drawing.Size(109, 26);
            this.lbl_Discount.TabIndex = 25;
            this.lbl_Discount.Text = "Discount :";
            // 
            // lbl_Bill
            // 
            this.lbl_Bill.AutoSize = true;
            this.lbl_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bill.Location = new System.Drawing.Point(1174, 66);
            this.lbl_Bill.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Bill.Name = "lbl_Bill";
            this.lbl_Bill.Size = new System.Drawing.Size(131, 29);
            this.lbl_Bill.TabIndex = 23;
            this.lbl_Bill.Text = "Final Bill : ";
            // 
            // btn_Submit
            // 
            this.btn_Submit.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Submit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_Submit.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Submit.ForeColor = System.Drawing.Color.White;
            this.btn_Submit.Location = new System.Drawing.Point(25, 93);
            this.btn_Submit.Name = "btn_Submit";
            this.btn_Submit.Size = new System.Drawing.Size(143, 54);
            this.btn_Submit.TabIndex = 9;
            this.btn_Submit.Text = "Submit";
            this.btn_Submit.UseVisualStyleBackColor = false;
            this.btn_Submit.Click += new System.EventHandler(this.btn_Submit_Click);
            // 
            // gb_gread
            // 
            this.gb_gread.Controls.Add(this.dgv_bill);
            this.gb_gread.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gb_gread.Location = new System.Drawing.Point(4, 144);
            this.gb_gread.Name = "gb_gread";
            this.gb_gread.Size = new System.Drawing.Size(1580, 519);
            this.gb_gread.TabIndex = 28;
            this.gb_gread.TabStop = false;
            // 
            // dgv_bill
            // 
            this.dgv_bill.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_bill.BackgroundColor = System.Drawing.Color.White;
            this.dgv_bill.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_bill.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_bill.Location = new System.Drawing.Point(3, 20);
            this.dgv_bill.Name = "dgv_bill";
            this.dgv_bill.RowHeadersWidth = 51;
            this.dgv_bill.RowTemplate.Height = 24;
            this.dgv_bill.Size = new System.Drawing.Size(1574, 496);
            this.dgv_bill.TabIndex = 0;
            this.dgv_bill.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // gb_Add_Customer
            // 
            this.gb_Add_Customer.Controls.Add(this.lbl_resent_Bill);
            this.gb_Add_Customer.Controls.Add(this.tb_Recent_Bill);
            this.gb_Add_Customer.Controls.Add(this.lbl_Tot_Bills_Today);
            this.gb_Add_Customer.Controls.Add(this.tb_Tot_Bills_Today);
            this.gb_Add_Customer.Controls.Add(this.lbl_MRP);
            this.gb_Add_Customer.Controls.Add(this.tb_MRP);
            this.gb_Add_Customer.Controls.Add(this.lbl_Product_Total);
            this.gb_Add_Customer.Controls.Add(this.tb_Product_Total);
            this.gb_Add_Customer.Controls.Add(this.lbl_Quantity);
            this.gb_Add_Customer.Controls.Add(this.tb_Quantity);
            this.gb_Add_Customer.Controls.Add(this.lbl_Customer_ID);
            this.gb_Add_Customer.Controls.Add(this.lbl_Barcode);
            this.gb_Add_Customer.Controls.Add(this.lbl_Customer_Name);
            this.gb_Add_Customer.Controls.Add(this.tb_Coustomer_ID);
            this.gb_Add_Customer.Controls.Add(this.tb_Barcode);
            this.gb_Add_Customer.Controls.Add(this.tb_Costomer_Name);
            this.gb_Add_Customer.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Add_Customer.Location = new System.Drawing.Point(4, 21);
            this.gb_Add_Customer.Name = "gb_Add_Customer";
            this.gb_Add_Customer.Size = new System.Drawing.Size(1580, 123);
            this.gb_Add_Customer.TabIndex = 27;
            this.gb_Add_Customer.TabStop = false;
            this.gb_Add_Customer.Text = "Add Customer";
            // 
            // lbl_resent_Bill
            // 
            this.lbl_resent_Bill.AutoSize = true;
            this.lbl_resent_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_resent_Bill.Location = new System.Drawing.Point(1220, 71);
            this.lbl_resent_Bill.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_resent_Bill.Name = "lbl_resent_Bill";
            this.lbl_resent_Bill.Size = new System.Drawing.Size(117, 26);
            this.lbl_resent_Bill.TabIndex = 41;
            this.lbl_resent_Bill.Text = "Recent Bill";
            // 
            // tb_Recent_Bill
            // 
            this.tb_Recent_Bill.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Recent_Bill.Enabled = false;
            this.tb_Recent_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Recent_Bill.Location = new System.Drawing.Point(1376, 70);
            this.tb_Recent_Bill.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Recent_Bill.MaxLength = 100;
            this.tb_Recent_Bill.Name = "tb_Recent_Bill";
            this.tb_Recent_Bill.Size = new System.Drawing.Size(140, 32);
            this.tb_Recent_Bill.TabIndex = 40;
            // 
            // lbl_Tot_Bills_Today
            // 
            this.lbl_Tot_Bills_Today.AutoSize = true;
            this.lbl_Tot_Bills_Today.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Tot_Bills_Today.Location = new System.Drawing.Point(1275, 23);
            this.lbl_Tot_Bills_Today.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Tot_Bills_Today.Name = "lbl_Tot_Bills_Today";
            this.lbl_Tot_Bills_Today.Size = new System.Drawing.Size(129, 26);
            this.lbl_Tot_Bills_Today.TabIndex = 39;
            this.lbl_Tot_Bills_Today.Text = "Bills Count :";
            // 
            // tb_Tot_Bills_Today
            // 
            this.tb_Tot_Bills_Today.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Tot_Bills_Today.Enabled = false;
            this.tb_Tot_Bills_Today.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Tot_Bills_Today.Location = new System.Drawing.Point(1422, 22);
            this.tb_Tot_Bills_Today.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Tot_Bills_Today.MaxLength = 100;
            this.tb_Tot_Bills_Today.Name = "tb_Tot_Bills_Today";
            this.tb_Tot_Bills_Today.Size = new System.Drawing.Size(140, 32);
            this.tb_Tot_Bills_Today.TabIndex = 38;
            // 
            // lbl_MRP
            // 
            this.lbl_MRP.AutoSize = true;
            this.lbl_MRP.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MRP.Location = new System.Drawing.Point(987, 26);
            this.lbl_MRP.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_MRP.Name = "lbl_MRP";
            this.lbl_MRP.Size = new System.Drawing.Size(97, 26);
            this.lbl_MRP.TabIndex = 37;
            this.lbl_MRP.Text = "M. R. P :";
            // 
            // tb_MRP
            // 
            this.tb_MRP.BackColor = System.Drawing.SystemColors.Info;
            this.tb_MRP.Enabled = false;
            this.tb_MRP.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_MRP.Location = new System.Drawing.Point(1093, 23);
            this.tb_MRP.Margin = new System.Windows.Forms.Padding(4);
            this.tb_MRP.MaxLength = 100;
            this.tb_MRP.Name = "tb_MRP";
            this.tb_MRP.Size = new System.Drawing.Size(140, 32);
            this.tb_MRP.TabIndex = 36;
            // 
            // lbl_Product_Total
            // 
            this.lbl_Product_Total.AutoSize = true;
            this.lbl_Product_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product_Total.Location = new System.Drawing.Point(740, 69);
            this.lbl_Product_Total.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Product_Total.Name = "lbl_Product_Total";
            this.lbl_Product_Total.Size = new System.Drawing.Size(152, 26);
            this.lbl_Product_Total.TabIndex = 35;
            this.lbl_Product_Total.Text = "Product Total :";
            // 
            // tb_Product_Total
            // 
            this.tb_Product_Total.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Product_Total.Enabled = false;
            this.tb_Product_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Product_Total.Location = new System.Drawing.Point(912, 65);
            this.tb_Product_Total.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Product_Total.MaxLength = 100;
            this.tb_Product_Total.Name = "tb_Product_Total";
            this.tb_Product_Total.Size = new System.Drawing.Size(255, 32);
            this.tb_Product_Total.TabIndex = 34;
            // 
            // lbl_Quantity
            // 
            this.lbl_Quantity.AutoSize = true;
            this.lbl_Quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Quantity.Location = new System.Drawing.Point(442, 66);
            this.lbl_Quantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Quantity.Name = "lbl_Quantity";
            this.lbl_Quantity.Size = new System.Drawing.Size(105, 26);
            this.lbl_Quantity.TabIndex = 33;
            this.lbl_Quantity.Text = "Quantity :";
            // 
            // tb_Quantity
            // 
            this.tb_Quantity.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Quantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Quantity.Location = new System.Drawing.Point(559, 66);
            this.tb_Quantity.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Quantity.MaxLength = 100;
            this.tb_Quantity.Name = "tb_Quantity";
            this.tb_Quantity.Size = new System.Drawing.Size(134, 32);
            this.tb_Quantity.TabIndex = 32;
            // 
            // lbl_Customer_ID
            // 
            this.lbl_Customer_ID.AutoSize = true;
            this.lbl_Customer_ID.BackColor = System.Drawing.Color.White;
            this.lbl_Customer_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Customer_ID.Location = new System.Drawing.Point(20, 27);
            this.lbl_Customer_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Customer_ID.Name = "lbl_Customer_ID";
            this.lbl_Customer_ID.Size = new System.Drawing.Size(147, 26);
            this.lbl_Customer_ID.TabIndex = 8;
            this.lbl_Customer_ID.Text = "Customer ID :";
            // 
            // lbl_Barcode
            // 
            this.lbl_Barcode.AutoSize = true;
            this.lbl_Barcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Barcode.Location = new System.Drawing.Point(20, 66);
            this.lbl_Barcode.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Barcode.Name = "lbl_Barcode";
            this.lbl_Barcode.Size = new System.Drawing.Size(105, 26);
            this.lbl_Barcode.TabIndex = 9;
            this.lbl_Barcode.Text = "Barcode :";
            // 
            // lbl_Customer_Name
            // 
            this.lbl_Customer_Name.AutoSize = true;
            this.lbl_Customer_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Customer_Name.Location = new System.Drawing.Point(306, 26);
            this.lbl_Customer_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Customer_Name.Name = "lbl_Customer_Name";
            this.lbl_Customer_Name.Size = new System.Drawing.Size(190, 26);
            this.lbl_Customer_Name.TabIndex = 9;
            this.lbl_Customer_Name.Text = "Customer Name : ";
            // 
            // tb_Coustomer_ID
            // 
            this.tb_Coustomer_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Coustomer_ID.Enabled = false;
            this.tb_Coustomer_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Coustomer_ID.Location = new System.Drawing.Point(186, 24);
            this.tb_Coustomer_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Coustomer_ID.MaxLength = 5;
            this.tb_Coustomer_ID.Name = "tb_Coustomer_ID";
            this.tb_Coustomer_ID.Size = new System.Drawing.Size(102, 32);
            this.tb_Coustomer_ID.TabIndex = 6;
            // 
            // tb_Barcode
            // 
            this.tb_Barcode.BackColor = System.Drawing.Color.Yellow;
            this.tb_Barcode.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Barcode.Location = new System.Drawing.Point(163, 66);
            this.tb_Barcode.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Barcode.MaxLength = 80;
            this.tb_Barcode.Name = "tb_Barcode";
            this.tb_Barcode.Size = new System.Drawing.Size(243, 32);
            this.tb_Barcode.TabIndex = 7;
            // 
            // tb_Costomer_Name
            // 
            this.tb_Costomer_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Costomer_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Costomer_Name.Location = new System.Drawing.Point(518, 21);
            this.tb_Costomer_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Costomer_Name.MaxLength = 80;
            this.tb_Costomer_Name.Name = "tb_Costomer_Name";
            this.tb_Costomer_Name.Size = new System.Drawing.Size(465, 32);
            this.tb_Costomer_Name.TabIndex = 7;
            // 
            // gb_Manu
            // 
            this.gb_Manu.Controls.Add(this.lbl_Preview);
            this.gb_Manu.Controls.Add(this.cmb_Preview);
            this.gb_Manu.Controls.Add(this.label2);
            this.gb_Manu.Controls.Add(this.cmb_Print);
            this.gb_Manu.Dock = System.Windows.Forms.DockStyle.Right;
            this.gb_Manu.Location = new System.Drawing.Point(1584, 21);
            this.gb_Manu.Name = "gb_Manu";
            this.gb_Manu.Size = new System.Drawing.Size(154, 642);
            this.gb_Manu.TabIndex = 0;
            this.gb_Manu.TabStop = false;
            this.gb_Manu.Text = "Manu";
            // 
            // lbl_Preview
            // 
            this.lbl_Preview.AutoSize = true;
            this.lbl_Preview.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Preview.Location = new System.Drawing.Point(28, 522);
            this.lbl_Preview.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Preview.Name = "lbl_Preview";
            this.lbl_Preview.Size = new System.Drawing.Size(78, 20);
            this.lbl_Preview.TabIndex = 44;
            this.lbl_Preview.Text = "Preview :";
            // 
            // cmb_Preview
            // 
            this.cmb_Preview.AutoCompleteCustomSource.AddRange(new string[] {
            "Yes",
            "No"});
            this.cmb_Preview.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.cmb_Preview.FormattingEnabled = true;
            this.cmb_Preview.Location = new System.Drawing.Point(32, 547);
            this.cmb_Preview.Name = "cmb_Preview";
            this.cmb_Preview.Size = new System.Drawing.Size(121, 26);
            this.cmb_Preview.TabIndex = 43;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(28, 450);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 20);
            this.label2.TabIndex = 40;
            this.label2.Text = "print :";
            // 
            // cmb_Print
            // 
            this.cmb_Print.AutoCompleteCustomSource.AddRange(new string[] {
            "Yes",
            "No"});
            this.cmb_Print.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.cmb_Print.FormattingEnabled = true;
            this.cmb_Print.Location = new System.Drawing.Point(32, 475);
            this.cmb_Print.Name = "cmb_Print";
            this.cmb_Print.Size = new System.Drawing.Size(121, 26);
            this.cmb_Print.TabIndex = 0;
            // 
            // lbl_Recent_Bill
            // 
            this.lbl_Recent_Bill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(158)))), ((int)(((byte)(255)))));
            this.lbl_Recent_Bill.Controls.Add(this.lbl_Header);
            this.lbl_Recent_Bill.Controls.Add(this.dtp_Merchant_Date);
            this.lbl_Recent_Bill.Controls.Add(this.lbl_Date);
            this.lbl_Recent_Bill.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Recent_Bill.Location = new System.Drawing.Point(3, 3);
            this.lbl_Recent_Bill.Name = "lbl_Recent_Bill";
            this.lbl_Recent_Bill.Size = new System.Drawing.Size(1742, 63);
            this.lbl_Recent_Bill.TabIndex = 11;
            // 
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Header.Location = new System.Drawing.Point(97, 13);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(193, 39);
            this.lbl_Header.TabIndex = 0;
            this.lbl_Header.Text = "ADD BILLS";
            // 
            // dtp_Merchant_Date
            // 
            this.dtp_Merchant_Date.CalendarForeColor = System.Drawing.Color.Black;
            this.dtp_Merchant_Date.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.dtp_Merchant_Date.Dock = System.Windows.Forms.DockStyle.Right;
            this.dtp_Merchant_Date.Enabled = false;
            this.dtp_Merchant_Date.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtp_Merchant_Date.Location = new System.Drawing.Point(1552, 0);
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
            this.lbl_Date.Location = new System.Drawing.Point(1495, 5);
            this.lbl_Date.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Date.Name = "lbl_Date";
            this.lbl_Date.Size = new System.Drawing.Size(50, 20);
            this.lbl_Date.TabIndex = 10;
            this.lbl_Date.Text = "Date ";
            // 
            // frm_Add_Sales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1756, 765);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_Sales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tabControl1.ResumeLayout(false);
            this.tab_Pag.ResumeLayout(false);
            this.gb_Add_Add_Marchant_Details.ResumeLayout(false);
            this.gb_Total_Bill.ResumeLayout(false);
            this.gb_Total_Bill.PerformLayout();
            this.gb_gread.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bill)).EndInit();
            this.gb_Add_Customer.ResumeLayout(false);
            this.gb_Add_Customer.PerformLayout();
            this.gb_Manu.ResumeLayout(false);
            this.gb_Manu.PerformLayout();
            this.lbl_Recent_Bill.ResumeLayout(false);
            this.lbl_Recent_Bill.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_Pag;
        private System.Windows.Forms.GroupBox gb_Add_Add_Marchant_Details;
        private System.Windows.Forms.Panel lbl_Recent_Bill;
        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.DateTimePicker dtp_Merchant_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.GroupBox gb_gread;
        private System.Windows.Forms.DataGridView dgv_bill;
        private System.Windows.Forms.GroupBox gb_Add_Customer;
        private System.Windows.Forms.Label lbl_Tot_Bills_Today;
        private System.Windows.Forms.TextBox tb_Tot_Bills_Today;
        private System.Windows.Forms.Label lbl_MRP;
        private System.Windows.Forms.TextBox tb_MRP;
        private System.Windows.Forms.Label lbl_Product_Total;
        private System.Windows.Forms.TextBox tb_Product_Total;
        private System.Windows.Forms.Label lbl_Quantity;
        private System.Windows.Forms.TextBox tb_Quantity;
        private System.Windows.Forms.Label lbl_Customer_ID;
        private System.Windows.Forms.Label lbl_Barcode;
        private System.Windows.Forms.Label lbl_Customer_Name;
        private System.Windows.Forms.TextBox tb_Coustomer_ID;
        private System.Windows.Forms.TextBox tb_Barcode;
        private System.Windows.Forms.TextBox tb_Costomer_Name;
        private System.Windows.Forms.GroupBox gb_Manu;
        private System.Windows.Forms.ComboBox cmb_Print;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_Preview;
        private System.Windows.Forms.ComboBox cmb_Preview;
        private System.Windows.Forms.Label lbl_resent_Bill;
        private System.Windows.Forms.TextBox tb_Recent_Bill;
        private System.Windows.Forms.GroupBox gb_Total_Bill;
        private System.Windows.Forms.Label lbl_Tot_items;
        private System.Windows.Forms.TextBox tb_Tot_items;
        private System.Windows.Forms.TextBox tb_Final_Bill;
        private System.Windows.Forms.TextBox tb_Discount;
        private System.Windows.Forms.TextBox tb_Total_Bill;
        private System.Windows.Forms.Label lbl_Tot_Bill;
        private System.Windows.Forms.Label lbl_Percentage;
        private System.Windows.Forms.Label lbl_Discount;
        private System.Windows.Forms.Label lbl_Bill;
        private System.Windows.Forms.Button btn_Submit;
    }
}