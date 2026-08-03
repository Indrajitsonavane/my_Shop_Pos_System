
namespace My_Shop_Billing_System.Forms.Stock
{
    partial class frm_Add_Stock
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_Item_Count = new System.Windows.Forms.Label();
            this.tb_Item_Count = new System.Windows.Forms.TextBox();
            this.lbl_Total_Bill = new System.Windows.Forms.Label();
            this.tb_Total = new System.Windows.Forms.TextBox();
            this.gb_Grad = new System.Windows.Forms.GroupBox();
            this.dgv_Add_stock = new System.Windows.Forms.DataGridView();
            this.gb_Stock_Info = new System.Windows.Forms.GroupBox();
            this.lbl_Bill_No = new System.Windows.Forms.Label();
            this.tb_bill_No = new System.Windows.Forms.TextBox();
            this.cmb_Transaction_Type = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_Add = new System.Windows.Forms.Button();
            this.btn_Search = new System.Windows.Forms.Button();
            this.lbl_MRP = new System.Windows.Forms.Label();
            this.tb_MRP = new System.Windows.Forms.TextBox();
            this.tb_Unit = new System.Windows.Forms.TextBox();
            this.lbl_QTY = new System.Windows.Forms.Label();
            this.tb_QTY = new System.Windows.Forms.TextBox();
            this.lbl_Unit = new System.Windows.Forms.Label();
            this.lbl_Purchase_Price = new System.Windows.Forms.Label();
            this.lbl_Transaction_Type = new System.Windows.Forms.Label();
            this.lbl_Sales_Price = new System.Windows.Forms.Label();
            this.tb_Purchase_Price = new System.Windows.Forms.TextBox();
            this.tb_Sales_Prise = new System.Windows.Forms.TextBox();
            this.lbl_Product_Name = new System.Windows.Forms.Label();
            this.tb_Product_Name = new System.Windows.Forms.TextBox();
            this.lbl_Stock_ID = new System.Windows.Forms.Label();
            this.tb_Stock_ID = new System.Windows.Forms.TextBox();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.tb_Bink_Details = new System.Windows.Forms.Panel();
            this.lbl_Header = new System.Windows.Forms.Label();
            this.dtp_Merchant_Date = new System.Windows.Forms.DateTimePicker();
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tab_Pag.SuspendLayout();
            this.gb_Add_Add_Marchant_Details.SuspendLayout();
            this.panel1.SuspendLayout();
            this.gb_Grad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Add_stock)).BeginInit();
            this.gb_Stock_Info.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tb_Bink_Details.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tab_Pag);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1580, 731);
            this.tabControl1.TabIndex = 3;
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
            this.tab_Pag.Text = "Add Stock";
            this.tab_Pag.UseVisualStyleBackColor = true;
            // 
            // gb_Add_Add_Marchant_Details
            // 
            this.gb_Add_Add_Marchant_Details.BackColor = System.Drawing.Color.White;
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.panel1);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Grad);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Stock_Info);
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
            // panel1
            // 
            this.panel1.Controls.Add(this.lbl_Item_Count);
            this.panel1.Controls.Add(this.tb_Item_Count);
            this.panel1.Controls.Add(this.lbl_Total_Bill);
            this.panel1.Controls.Add(this.tb_Total);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel1.Location = new System.Drawing.Point(830, 528);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(732, 101);
            this.panel1.TabIndex = 26;
            // 
            // lbl_Item_Count
            // 
            this.lbl_Item_Count.AutoSize = true;
            this.lbl_Item_Count.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Item_Count.Location = new System.Drawing.Point(64, 40);
            this.lbl_Item_Count.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Item_Count.Name = "lbl_Item_Count";
            this.lbl_Item_Count.Size = new System.Drawing.Size(77, 29);
            this.lbl_Item_Count.TabIndex = 39;
            this.lbl_Item_Count.Text = "QTY :";
            // 
            // tb_Item_Count
            // 
            this.tb_Item_Count.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Item_Count.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Item_Count.Location = new System.Drawing.Point(175, 39);
            this.tb_Item_Count.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Item_Count.MaxLength = 80;
            this.tb_Item_Count.Name = "tb_Item_Count";
            this.tb_Item_Count.Size = new System.Drawing.Size(90, 36);
            this.tb_Item_Count.TabIndex = 38;
            // 
            // lbl_Total_Bill
            // 
            this.lbl_Total_Bill.AutoSize = true;
            this.lbl_Total_Bill.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Total_Bill.Location = new System.Drawing.Point(315, 39);
            this.lbl_Total_Bill.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Total_Bill.Name = "lbl_Total_Bill";
            this.lbl_Total_Bill.Size = new System.Drawing.Size(132, 26);
            this.lbl_Total_Bill.TabIndex = 37;
            this.lbl_Total_Bill.Text = "Order Total :";
            // 
            // tb_Total
            // 
            this.tb_Total.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Total.Enabled = false;
            this.tb_Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Total.Location = new System.Drawing.Point(477, 26);
            this.tb_Total.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Total.MaxLength = 40;
            this.tb_Total.Name = "tb_Total";
            this.tb_Total.Size = new System.Drawing.Size(191, 45);
            this.tb_Total.TabIndex = 36;
            // 
            // gb_Grad
            // 
            this.gb_Grad.Controls.Add(this.dgv_Add_stock);
            this.gb_Grad.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Grad.Location = new System.Drawing.Point(4, 221);
            this.gb_Grad.Name = "gb_Grad";
            this.gb_Grad.Size = new System.Drawing.Size(1558, 307);
            this.gb_Grad.TabIndex = 25;
            this.gb_Grad.TabStop = false;
            // 
            // dgv_Add_stock
            // 
            this.dgv_Add_stock.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Add_stock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Add_stock.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Add_stock.Location = new System.Drawing.Point(3, 20);
            this.dgv_Add_stock.Name = "dgv_Add_stock";
            this.dgv_Add_stock.RowHeadersWidth = 51;
            this.dgv_Add_stock.RowTemplate.Height = 24;
            this.dgv_Add_stock.Size = new System.Drawing.Size(1552, 284);
            this.dgv_Add_stock.TabIndex = 0;
            // 
            // gb_Stock_Info
            // 
            this.gb_Stock_Info.Controls.Add(this.lbl_Bill_No);
            this.gb_Stock_Info.Controls.Add(this.tb_bill_No);
            this.gb_Stock_Info.Controls.Add(this.cmb_Transaction_Type);
            this.gb_Stock_Info.Controls.Add(this.label3);
            this.gb_Stock_Info.Controls.Add(this.label2);
            this.gb_Stock_Info.Controls.Add(this.label1);
            this.gb_Stock_Info.Controls.Add(this.groupBox3);
            this.gb_Stock_Info.Controls.Add(this.lbl_MRP);
            this.gb_Stock_Info.Controls.Add(this.tb_MRP);
            this.gb_Stock_Info.Controls.Add(this.tb_Unit);
            this.gb_Stock_Info.Controls.Add(this.lbl_QTY);
            this.gb_Stock_Info.Controls.Add(this.tb_QTY);
            this.gb_Stock_Info.Controls.Add(this.lbl_Unit);
            this.gb_Stock_Info.Controls.Add(this.lbl_Purchase_Price);
            this.gb_Stock_Info.Controls.Add(this.lbl_Transaction_Type);
            this.gb_Stock_Info.Controls.Add(this.lbl_Sales_Price);
            this.gb_Stock_Info.Controls.Add(this.tb_Purchase_Price);
            this.gb_Stock_Info.Controls.Add(this.tb_Sales_Prise);
            this.gb_Stock_Info.Controls.Add(this.lbl_Product_Name);
            this.gb_Stock_Info.Controls.Add(this.tb_Product_Name);
            this.gb_Stock_Info.Controls.Add(this.lbl_Stock_ID);
            this.gb_Stock_Info.Controls.Add(this.tb_Stock_ID);
            this.gb_Stock_Info.Dock = System.Windows.Forms.DockStyle.Top;
            this.gb_Stock_Info.Location = new System.Drawing.Point(4, 21);
            this.gb_Stock_Info.Name = "gb_Stock_Info";
            this.gb_Stock_Info.Size = new System.Drawing.Size(1558, 200);
            this.gb_Stock_Info.TabIndex = 24;
            this.gb_Stock_Info.TabStop = false;
            this.gb_Stock_Info.Text = "Stock  Information";
            // 
            // lbl_Bill_No
            // 
            this.lbl_Bill_No.AutoSize = true;
            this.lbl_Bill_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bill_No.Location = new System.Drawing.Point(1095, 146);
            this.lbl_Bill_No.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Bill_No.Name = "lbl_Bill_No";
            this.lbl_Bill_No.Size = new System.Drawing.Size(101, 29);
            this.lbl_Bill_No.TabIndex = 48;
            this.lbl_Bill_No.Text = "Bill No :";
            // 
            // tb_bill_No
            // 
            this.tb_bill_No.BackColor = System.Drawing.SystemColors.Info;
            this.tb_bill_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_bill_No.Location = new System.Drawing.Point(1214, 145);
            this.tb_bill_No.Margin = new System.Windows.Forms.Padding(4);
            this.tb_bill_No.MaxLength = 80;
            this.tb_bill_No.Name = "tb_bill_No";
            this.tb_bill_No.Size = new System.Drawing.Size(90, 36);
            this.tb_bill_No.TabIndex = 47;
            // 
            // cmb_Transaction_Type
            // 
            this.cmb_Transaction_Type.BackColor = System.Drawing.SystemColors.Info;
            this.cmb_Transaction_Type.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Transaction_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Transaction_Type.FormattingEnabled = true;
            this.cmb_Transaction_Type.Location = new System.Drawing.Point(753, 143);
            this.cmb_Transaction_Type.Name = "cmb_Transaction_Type";
            this.cmb_Transaction_Type.Size = new System.Drawing.Size(302, 37);
            this.cmb_Transaction_Type.TabIndex = 46;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(479, 79);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 39);
            this.label3.TabIndex = 45;
            this.label3.Text = "₹";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(1260, 73);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 39);
            this.label2.TabIndex = 44;
            this.label2.Text = "₹";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(885, 76);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 39);
            this.label1.TabIndex = 43;
            this.label1.Text = "₹";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_Add);
            this.groupBox3.Controls.Add(this.btn_Search);
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox3.Location = new System.Drawing.Point(1319, 20);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(236, 177);
            this.groupBox3.TabIndex = 38;
            this.groupBox3.TabStop = false;
            // 
            // btn_Add
            // 
            this.btn_Add.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Add.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Add.ForeColor = System.Drawing.Color.White;
            this.btn_Add.Location = new System.Drawing.Point(0, 106);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(177, 50);
            this.btn_Add.TabIndex = 38;
            this.btn_Add.Text = "ADD";
            this.btn_Add.UseVisualStyleBackColor = false;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Click);
            // 
            // btn_Search
            // 
            this.btn_Search.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_Search.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Search.ForeColor = System.Drawing.Color.White;
            this.btn_Search.Location = new System.Drawing.Point(6, 23);
            this.btn_Search.Name = "btn_Search";
            this.btn_Search.Size = new System.Drawing.Size(171, 50);
            this.btn_Search.TabIndex = 37;
            this.btn_Search.Text = "Search Product ";
            this.btn_Search.UseVisualStyleBackColor = false;
            this.btn_Search.Click += new System.EventHandler(this.btn_Search_Click);
            // 
            // lbl_MRP
            // 
            this.lbl_MRP.AutoSize = true;
            this.lbl_MRP.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_MRP.Location = new System.Drawing.Point(949, 80);
            this.lbl_MRP.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_MRP.Name = "lbl_MRP";
            this.lbl_MRP.Size = new System.Drawing.Size(111, 29);
            this.lbl_MRP.TabIndex = 36;
            this.lbl_MRP.Text = "M. R. P :";
            // 
            // tb_MRP
            // 
            this.tb_MRP.BackColor = System.Drawing.SystemColors.Info;
            this.tb_MRP.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_MRP.Location = new System.Drawing.Point(1079, 75);
            this.tb_MRP.Margin = new System.Windows.Forms.Padding(4);
            this.tb_MRP.MaxLength = 10;
            this.tb_MRP.Name = "tb_MRP";
            this.tb_MRP.Size = new System.Drawing.Size(173, 36);
            this.tb_MRP.TabIndex = 37;
            this.tb_MRP.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Stock_ID_KeyPress);
            // 
            // tb_Unit
            // 
            this.tb_Unit.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Unit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Unit.Location = new System.Drawing.Point(842, 26);
            this.tb_Unit.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Unit.MaxLength = 10;
            this.tb_Unit.Name = "tb_Unit";
            this.tb_Unit.Size = new System.Drawing.Size(109, 36);
            this.tb_Unit.TabIndex = 34;
            // 
            // lbl_QTY
            // 
            this.lbl_QTY.AutoSize = true;
            this.lbl_QTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_QTY.Location = new System.Drawing.Point(17, 143);
            this.lbl_QTY.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_QTY.Name = "lbl_QTY";
            this.lbl_QTY.Size = new System.Drawing.Size(77, 29);
            this.lbl_QTY.TabIndex = 33;
            this.lbl_QTY.Text = "QTY :";
            // 
            // tb_QTY
            // 
            this.tb_QTY.BackColor = System.Drawing.SystemColors.Info;
            this.tb_QTY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_QTY.Location = new System.Drawing.Point(217, 140);
            this.tb_QTY.Margin = new System.Windows.Forms.Padding(4);
            this.tb_QTY.MaxLength = 80;
            this.tb_QTY.Name = "tb_QTY";
            this.tb_QTY.Size = new System.Drawing.Size(273, 36);
            this.tb_QTY.TabIndex = 32;
            this.tb_QTY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Stock_ID_KeyPress);
            // 
            // lbl_Unit
            // 
            this.lbl_Unit.AutoSize = true;
            this.lbl_Unit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Unit.Location = new System.Drawing.Point(762, 28);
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
            this.lbl_Purchase_Price.Location = new System.Drawing.Point(7, 82);
            this.lbl_Purchase_Price.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Purchase_Price.Name = "lbl_Purchase_Price";
            this.lbl_Purchase_Price.Size = new System.Drawing.Size(199, 29);
            this.lbl_Purchase_Price.TabIndex = 16;
            this.lbl_Purchase_Price.Text = "Purchase Price :";
            // 
            // lbl_Transaction_Type
            // 
            this.lbl_Transaction_Type.AutoSize = true;
            this.lbl_Transaction_Type.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Transaction_Type.Location = new System.Drawing.Point(515, 147);
            this.lbl_Transaction_Type.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Transaction_Type.Name = "lbl_Transaction_Type";
            this.lbl_Transaction_Type.Size = new System.Drawing.Size(222, 29);
            this.lbl_Transaction_Type.TabIndex = 17;
            this.lbl_Transaction_Type.Text = "Transaction Type :";
            // 
            // lbl_Sales_Price
            // 
            this.lbl_Sales_Price.AutoSize = true;
            this.lbl_Sales_Price.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Sales_Price.Location = new System.Drawing.Point(515, 83);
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
            this.tb_Purchase_Price.Location = new System.Drawing.Point(217, 79);
            this.tb_Purchase_Price.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Purchase_Price.MaxLength = 10;
            this.tb_Purchase_Price.Name = "tb_Purchase_Price";
            this.tb_Purchase_Price.Size = new System.Drawing.Size(254, 36);
            this.tb_Purchase_Price.TabIndex = 15;
            this.tb_Purchase_Price.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Stock_ID_KeyPress);
            // 
            // tb_Sales_Prise
            // 
            this.tb_Sales_Prise.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Sales_Prise.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Sales_Prise.Location = new System.Drawing.Point(686, 80);
            this.tb_Sales_Prise.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Sales_Prise.MaxLength = 10;
            this.tb_Sales_Prise.Name = "tb_Sales_Prise";
            this.tb_Sales_Prise.Size = new System.Drawing.Size(191, 36);
            this.tb_Sales_Prise.TabIndex = 18;
            this.tb_Sales_Prise.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Stock_ID_KeyPress);
            // 
            // lbl_Product_Name
            // 
            this.lbl_Product_Name.AutoSize = true;
            this.lbl_Product_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Product_Name.Location = new System.Drawing.Point(7, 24);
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
            this.tb_Product_Name.Location = new System.Drawing.Point(217, 24);
            this.tb_Product_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Product_Name.MaxLength = 80;
            this.tb_Product_Name.Name = "tb_Product_Name";
            this.tb_Product_Name.Size = new System.Drawing.Size(521, 36);
            this.tb_Product_Name.TabIndex = 13;
            this.tb_Product_Name.MouseClick += new System.Windows.Forms.MouseEventHandler(this.tb_Product_Name_MouseClick);
            this.tb_Product_Name.TextChanged += new System.EventHandler(this.tb_Product_Name_TextChanged);
            this.tb_Product_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Product_Name_KeyPress);
            this.tb_Product_Name.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.tb_Product_Name_MouseDoubleClick);
            // 
            // lbl_Stock_ID
            // 
            this.lbl_Stock_ID.AutoSize = true;
            this.lbl_Stock_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Stock_ID.Location = new System.Drawing.Point(1002, 28);
            this.lbl_Stock_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Stock_ID.Name = "lbl_Stock_ID";
            this.lbl_Stock_ID.Size = new System.Drawing.Size(122, 29);
            this.lbl_Stock_ID.TabIndex = 10;
            this.lbl_Stock_ID.Text = "Stock ID :";
            // 
            // tb_Stock_ID
            // 
            this.tb_Stock_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Stock_ID.Enabled = false;
            this.tb_Stock_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Stock_ID.Location = new System.Drawing.Point(1138, 25);
            this.tb_Stock_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Stock_ID.MaxLength = 5;
            this.tb_Stock_ID.Name = "tb_Stock_ID";
            this.tb_Stock_ID.Size = new System.Drawing.Size(136, 36);
            this.tb_Stock_ID.TabIndex = 7;
            this.tb_Stock_ID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Stock_ID_KeyPress);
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
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Header.Location = new System.Drawing.Point(97, 13);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(217, 39);
            this.lbl_Header.TabIndex = 0;
            this.lbl_Header.Text = "ADD STOCK";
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
            // frm_Add_Stock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1580, 731);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_Stock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_Add_Stock";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_Add_Stock_Load);
            this.tabControl1.ResumeLayout(false);
            this.tab_Pag.ResumeLayout(false);
            this.gb_Add_Add_Marchant_Details.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.gb_Grad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Add_stock)).EndInit();
            this.gb_Stock_Info.ResumeLayout(false);
            this.gb_Stock_Info.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tb_Bink_Details.ResumeLayout(false);
            this.tb_Bink_Details.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_Pag;
        private System.Windows.Forms.GroupBox gb_Add_Add_Marchant_Details;
        private System.Windows.Forms.GroupBox gb_Grad;
        private System.Windows.Forms.DataGridView dgv_Add_stock;
        private System.Windows.Forms.GroupBox gb_Stock_Info;
        private System.Windows.Forms.Label lbl_QTY;
        private System.Windows.Forms.TextBox tb_QTY;
        private System.Windows.Forms.Label lbl_Unit;
        private System.Windows.Forms.Label lbl_Purchase_Price;
        private System.Windows.Forms.Label lbl_Sales_Price;
        private System.Windows.Forms.TextBox tb_Purchase_Price;
        private System.Windows.Forms.TextBox tb_Sales_Prise;
        private System.Windows.Forms.Label lbl_Product_Name;
        private System.Windows.Forms.TextBox tb_Product_Name;
        private System.Windows.Forms.Label lbl_Stock_ID;
        private System.Windows.Forms.TextBox tb_Stock_ID;
        private System.Windows.Forms.Button btn_Submit;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Panel tb_Bink_Details;
        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.DateTimePicker dtp_Merchant_Date;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.TextBox tb_Unit;
        private System.Windows.Forms.Label lbl_MRP;
        private System.Windows.Forms.TextBox tb_MRP;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_Search;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_Item_Count;
        private System.Windows.Forms.TextBox tb_Item_Count;
        private System.Windows.Forms.Label lbl_Total_Bill;
        private System.Windows.Forms.TextBox tb_Total;
        private System.Windows.Forms.Label lbl_Transaction_Type;
        private System.Windows.Forms.ComboBox cmb_Transaction_Type;
        private System.Windows.Forms.Label lbl_Bill_No;
        private System.Windows.Forms.TextBox tb_bill_No;
    }
}