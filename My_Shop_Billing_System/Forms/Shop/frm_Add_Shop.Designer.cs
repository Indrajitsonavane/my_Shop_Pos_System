
namespace My_Shop_Billing_System.Forms.Shop
{
    partial class frm_Add_Shop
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
            this.lbl_Date = new System.Windows.Forms.Label();
            this.tb_Bink_Details = new System.Windows.Forms.Panel();
            this.dtp_Merchant_Date = new System.Windows.Forms.DateTimePicker();
            this.gb_Export = new System.Windows.Forms.GroupBox();
            this.btn_brows = new System.Windows.Forms.Button();
            this.Pb_Shop_Logo = new System.Windows.Forms.PictureBox();
            this.gb_Add_Add_Marchant_Details = new System.Windows.Forms.GroupBox();
            this.cb_Copy_as_No = new System.Windows.Forms.CheckBox();
            this.tb_city = new System.Windows.Forms.TextBox();
            this.lblb_FSSAI_No = new System.Windows.Forms.Label();
            this.tb_fssai_no = new System.Windows.Forms.TextBox();
            this.lbl_GSTIN = new System.Windows.Forms.Label();
            this.tb_GSTIN = new System.Windows.Forms.TextBox();
            this.lbl_Shop_ID = new System.Windows.Forms.Label();
            this.lbl_City = new System.Windows.Forms.Label();
            this.tb_Shop_ID = new System.Windows.Forms.TextBox();
            this.lbl_Shop_Name = new System.Windows.Forms.Label();
            this.lbl_Owner_Mob_No = new System.Windows.Forms.Label();
            this.lbl_Shop_Phone_No = new System.Windows.Forms.Label();
            this.lbl_Owner_Name = new System.Windows.Forms.Label();
            this.tb_Shop_Name = new System.Windows.Forms.TextBox();
            this.tb_Owner_Mobile_No = new System.Windows.Forms.TextBox();
            this.tb_Shop_Phone_No = new System.Windows.Forms.TextBox();
            this.tb_Owner_Name = new System.Windows.Forms.TextBox();
            this.gb_Account_Details = new System.Windows.Forms.GroupBox();
            this.lbl_IFSC_Code = new System.Windows.Forms.Label();
            this.tb_IFSC_Code = new System.Windows.Forms.TextBox();
            this.lbl_Branch = new System.Windows.Forms.Label();
            this.tb_Branch = new System.Windows.Forms.TextBox();
            this.cmb_Bink_Name = new System.Windows.Forms.ComboBox();
            this.lbl_Bink_Name = new System.Windows.Forms.Label();
            this.lbl_Account_No = new System.Windows.Forms.Label();
            this.tb_Account_No = new System.Windows.Forms.TextBox();
            this.lbl_Account_Name = new System.Windows.Forms.Label();
            this.tb_Account_Name = new System.Windows.Forms.TextBox();
            this.btn_Submit = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tab_Pag = new System.Windows.Forms.TabPage();
            this.tb_Bink_Details.SuspendLayout();
            this.gb_Export.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Shop_Logo)).BeginInit();
            this.gb_Add_Add_Marchant_Details.SuspendLayout();
            this.gb_Account_Details.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tab_Pag.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Header
            // 
            this.lbl_Header.AutoSize = true;
            this.lbl_Header.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Header.ForeColor = System.Drawing.Color.White;
            this.lbl_Header.Location = new System.Drawing.Point(97, 13);
            this.lbl_Header.Name = "lbl_Header";
            this.lbl_Header.Size = new System.Drawing.Size(196, 39);
            this.lbl_Header.TabIndex = 0;
            this.lbl_Header.Text = "ADD SHOP";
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
            this.tb_Bink_Details.Controls.Add(this.dtp_Merchant_Date);
            this.tb_Bink_Details.Controls.Add(this.lbl_Date);
            this.tb_Bink_Details.Dock = System.Windows.Forms.DockStyle.Top;
            this.tb_Bink_Details.Location = new System.Drawing.Point(3, 3);
            this.tb_Bink_Details.Name = "tb_Bink_Details";
            this.tb_Bink_Details.Size = new System.Drawing.Size(1566, 63);
            this.tb_Bink_Details.TabIndex = 11;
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
            // gb_Export
            // 
            this.gb_Export.Controls.Add(this.btn_brows);
            this.gb_Export.Controls.Add(this.Pb_Shop_Logo);
            this.gb_Export.Dock = System.Windows.Forms.DockStyle.Right;
            this.gb_Export.Location = new System.Drawing.Point(1217, 21);
            this.gb_Export.Name = "gb_Export";
            this.gb_Export.Size = new System.Drawing.Size(345, 608);
            this.gb_Export.TabIndex = 23;
            this.gb_Export.TabStop = false;
            // 
            // btn_brows
            // 
            this.btn_brows.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btn_brows.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_brows.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_brows.ForeColor = System.Drawing.Color.White;
            this.btn_brows.Location = new System.Drawing.Point(65, 311);
            this.btn_brows.Name = "btn_brows";
            this.btn_brows.Size = new System.Drawing.Size(242, 46);
            this.btn_brows.TabIndex = 20;
            this.btn_brows.Text = "Brows";
            this.btn_brows.UseVisualStyleBackColor = false;
            this.btn_brows.Click += new System.EventHandler(this.btn_brows_Click);
            // 
            // Pb_Shop_Logo
            // 
            this.Pb_Shop_Logo.BackColor = System.Drawing.SystemColors.Control;
            this.Pb_Shop_Logo.Location = new System.Drawing.Point(65, 28);
            this.Pb_Shop_Logo.Name = "Pb_Shop_Logo";
            this.Pb_Shop_Logo.Size = new System.Drawing.Size(242, 262);
            this.Pb_Shop_Logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.Pb_Shop_Logo.TabIndex = 19;
            this.Pb_Shop_Logo.TabStop = false;
            this.Pb_Shop_Logo.Tag = "Image";
            // 
            // gb_Add_Add_Marchant_Details
            // 
            this.gb_Add_Add_Marchant_Details.BackColor = System.Drawing.Color.White;
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.cb_Copy_as_No);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_city);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lblb_FSSAI_No);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_fssai_no);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_GSTIN);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_GSTIN);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_Shop_ID);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_City);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_Shop_ID);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_Shop_Name);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_Owner_Mob_No);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_Shop_Phone_No);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.lbl_Owner_Name);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_Shop_Name);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_Owner_Mobile_No);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_Shop_Phone_No);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.tb_Owner_Name);
            this.gb_Add_Add_Marchant_Details.Controls.Add(this.gb_Account_Details);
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
            // cb_Copy_as_No
            // 
            this.cb_Copy_as_No.AutoSize = true;
            this.cb_Copy_as_No.Location = new System.Drawing.Point(1145, 53);
            this.cb_Copy_as_No.Name = "cb_Copy_as_No";
            this.cb_Copy_as_No.Size = new System.Drawing.Size(180, 22);
            this.cb_Copy_as_No.TabIndex = 58;
            this.cb_Copy_as_No.Text = "Copy as Whatsapp No";
            this.cb_Copy_as_No.UseVisualStyleBackColor = true;
            this.cb_Copy_as_No.CheckedChanged += new System.EventHandler(this.cb_Copy_as_No_CheckedChanged);
            // 
            // tb_city
            // 
            this.tb_city.BackColor = System.Drawing.SystemColors.Info;
            this.tb_city.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_city.Location = new System.Drawing.Point(261, 225);
            this.tb_city.Margin = new System.Windows.Forms.Padding(4);
            this.tb_city.MaxLength = 120;
            this.tb_city.Name = "tb_city";
            this.tb_city.Size = new System.Drawing.Size(297, 36);
            this.tb_city.TabIndex = 4;
            // 
            // lblb_FSSAI_No
            // 
            this.lblb_FSSAI_No.AutoSize = true;
            this.lblb_FSSAI_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblb_FSSAI_No.Location = new System.Drawing.Point(596, 221);
            this.lblb_FSSAI_No.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblb_FSSAI_No.Name = "lblb_FSSAI_No";
            this.lblb_FSSAI_No.Size = new System.Drawing.Size(131, 29);
            this.lblb_FSSAI_No.TabIndex = 55;
            this.lblb_FSSAI_No.Text = "FSSAI No:";
            // 
            // tb_fssai_no
            // 
            this.tb_fssai_no.BackColor = System.Drawing.SystemColors.Info;
            this.tb_fssai_no.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_fssai_no.Location = new System.Drawing.Point(841, 220);
            this.tb_fssai_no.Margin = new System.Windows.Forms.Padding(4);
            this.tb_fssai_no.MaxLength = 15;
            this.tb_fssai_no.Name = "tb_fssai_no";
            this.tb_fssai_no.Size = new System.Drawing.Size(297, 34);
            this.tb_fssai_no.TabIndex = 8;
            // 
            // lbl_GSTIN
            // 
            this.lbl_GSTIN.AutoSize = true;
            this.lbl_GSTIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_GSTIN.Location = new System.Drawing.Point(596, 163);
            this.lbl_GSTIN.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_GSTIN.Name = "lbl_GSTIN";
            this.lbl_GSTIN.Size = new System.Drawing.Size(102, 29);
            this.lbl_GSTIN.TabIndex = 48;
            this.lbl_GSTIN.Text = "GSTIN :";
            // 
            // tb_GSTIN
            // 
            this.tb_GSTIN.BackColor = System.Drawing.SystemColors.Info;
            this.tb_GSTIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_GSTIN.Location = new System.Drawing.Point(841, 162);
            this.tb_GSTIN.Margin = new System.Windows.Forms.Padding(4);
            this.tb_GSTIN.MaxLength = 15;
            this.tb_GSTIN.Name = "tb_GSTIN";
            this.tb_GSTIN.Size = new System.Drawing.Size(297, 34);
            this.tb_GSTIN.TabIndex = 7;
            // 
            // lbl_Shop_ID
            // 
            this.lbl_Shop_ID.AutoSize = true;
            this.lbl_Shop_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Shop_ID.Location = new System.Drawing.Point(21, 49);
            this.lbl_Shop_ID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Shop_ID.Name = "lbl_Shop_ID";
            this.lbl_Shop_ID.Size = new System.Drawing.Size(117, 29);
            this.lbl_Shop_ID.TabIndex = 54;
            this.lbl_Shop_ID.Text = "Shop ID :";
            // 
            // lbl_City
            // 
            this.lbl_City.AutoSize = true;
            this.lbl_City.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_City.Location = new System.Drawing.Point(21, 225);
            this.lbl_City.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_City.Name = "lbl_City";
            this.lbl_City.Size = new System.Drawing.Size(71, 29);
            this.lbl_City.TabIndex = 45;
            this.lbl_City.Text = "City :";
            // 
            // tb_Shop_ID
            // 
            this.tb_Shop_ID.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Shop_ID.Enabled = false;
            this.tb_Shop_ID.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Shop_ID.Location = new System.Drawing.Point(261, 49);
            this.tb_Shop_ID.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Shop_ID.MaxLength = 5;
            this.tb_Shop_ID.Name = "tb_Shop_ID";
            this.tb_Shop_ID.Size = new System.Drawing.Size(297, 36);
            this.tb_Shop_ID.TabIndex = 1;
            // 
            // lbl_Shop_Name
            // 
            this.lbl_Shop_Name.AutoSize = true;
            this.lbl_Shop_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Shop_Name.Location = new System.Drawing.Point(21, 114);
            this.lbl_Shop_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Shop_Name.Name = "lbl_Shop_Name";
            this.lbl_Shop_Name.Size = new System.Drawing.Size(161, 29);
            this.lbl_Shop_Name.TabIndex = 43;
            this.lbl_Shop_Name.Text = "Shop Name :";
            // 
            // lbl_Owner_Mob_No
            // 
            this.lbl_Owner_Mob_No.AutoSize = true;
            this.lbl_Owner_Mob_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Owner_Mob_No.Location = new System.Drawing.Point(600, 106);
            this.lbl_Owner_Mob_No.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Owner_Mob_No.Name = "lbl_Owner_Mob_No";
            this.lbl_Owner_Mob_No.Size = new System.Drawing.Size(221, 29);
            this.lbl_Owner_Mob_No.TabIndex = 44;
            this.lbl_Owner_Mob_No.Text = "Owner Mobile No :";
            // 
            // lbl_Shop_Phone_No
            // 
            this.lbl_Shop_Phone_No.AutoSize = true;
            this.lbl_Shop_Phone_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Shop_Phone_No.Location = new System.Drawing.Point(601, 53);
            this.lbl_Shop_Phone_No.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Shop_Phone_No.Name = "lbl_Shop_Phone_No";
            this.lbl_Shop_Phone_No.Size = new System.Drawing.Size(205, 29);
            this.lbl_Shop_Phone_No.TabIndex = 46;
            this.lbl_Shop_Phone_No.Text = "Shop Phone No :";
            // 
            // lbl_Owner_Name
            // 
            this.lbl_Owner_Name.AutoSize = true;
            this.lbl_Owner_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Owner_Name.Location = new System.Drawing.Point(21, 167);
            this.lbl_Owner_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Owner_Name.Name = "lbl_Owner_Name";
            this.lbl_Owner_Name.Size = new System.Drawing.Size(175, 29);
            this.lbl_Owner_Name.TabIndex = 47;
            this.lbl_Owner_Name.Text = "Owner Name :";
            // 
            // tb_Shop_Name
            // 
            this.tb_Shop_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Shop_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Shop_Name.Location = new System.Drawing.Point(261, 108);
            this.tb_Shop_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Shop_Name.MaxLength = 120;
            this.tb_Shop_Name.Name = "tb_Shop_Name";
            this.tb_Shop_Name.Size = new System.Drawing.Size(297, 36);
            this.tb_Shop_Name.TabIndex = 2;
            // 
            // tb_Owner_Mobile_No
            // 
            this.tb_Owner_Mobile_No.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Owner_Mobile_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Owner_Mobile_No.Location = new System.Drawing.Point(841, 103);
            this.tb_Owner_Mobile_No.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Owner_Mobile_No.MaxLength = 10;
            this.tb_Owner_Mobile_No.Name = "tb_Owner_Mobile_No";
            this.tb_Owner_Mobile_No.Size = new System.Drawing.Size(297, 36);
            this.tb_Owner_Mobile_No.TabIndex = 6;
            // 
            // tb_Shop_Phone_No
            // 
            this.tb_Shop_Phone_No.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Shop_Phone_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Shop_Phone_No.Location = new System.Drawing.Point(841, 50);
            this.tb_Shop_Phone_No.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Shop_Phone_No.MaxLength = 10;
            this.tb_Shop_Phone_No.Name = "tb_Shop_Phone_No";
            this.tb_Shop_Phone_No.Size = new System.Drawing.Size(297, 36);
            this.tb_Shop_Phone_No.TabIndex = 5;
            // 
            // tb_Owner_Name
            // 
            this.tb_Owner_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Owner_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Owner_Name.Location = new System.Drawing.Point(261, 162);
            this.tb_Owner_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Owner_Name.MaxLength = 120;
            this.tb_Owner_Name.Name = "tb_Owner_Name";
            this.tb_Owner_Name.Size = new System.Drawing.Size(297, 36);
            this.tb_Owner_Name.TabIndex = 3;
            // 
            // gb_Account_Details
            // 
            this.gb_Account_Details.Controls.Add(this.lbl_IFSC_Code);
            this.gb_Account_Details.Controls.Add(this.tb_IFSC_Code);
            this.gb_Account_Details.Controls.Add(this.lbl_Branch);
            this.gb_Account_Details.Controls.Add(this.tb_Branch);
            this.gb_Account_Details.Controls.Add(this.cmb_Bink_Name);
            this.gb_Account_Details.Controls.Add(this.lbl_Bink_Name);
            this.gb_Account_Details.Controls.Add(this.lbl_Account_No);
            this.gb_Account_Details.Controls.Add(this.tb_Account_No);
            this.gb_Account_Details.Controls.Add(this.lbl_Account_Name);
            this.gb_Account_Details.Controls.Add(this.tb_Account_Name);
            this.gb_Account_Details.Location = new System.Drawing.Point(17, 288);
            this.gb_Account_Details.Name = "gb_Account_Details";
            this.gb_Account_Details.Size = new System.Drawing.Size(1160, 245);
            this.gb_Account_Details.TabIndex = 38;
            this.gb_Account_Details.TabStop = false;
            this.gb_Account_Details.Text = "Account Details";
            // 
            // lbl_IFSC_Code
            // 
            this.lbl_IFSC_Code.AutoSize = true;
            this.lbl_IFSC_Code.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_IFSC_Code.Location = new System.Drawing.Point(473, 89);
            this.lbl_IFSC_Code.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_IFSC_Code.Name = "lbl_IFSC_Code";
            this.lbl_IFSC_Code.Size = new System.Drawing.Size(122, 25);
            this.lbl_IFSC_Code.TabIndex = 27;
            this.lbl_IFSC_Code.Text = "IFSC Code :";
            // 
            // tb_IFSC_Code
            // 
            this.tb_IFSC_Code.BackColor = System.Drawing.SystemColors.Info;
            this.tb_IFSC_Code.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_IFSC_Code.Location = new System.Drawing.Point(633, 89);
            this.tb_IFSC_Code.Margin = new System.Windows.Forms.Padding(4);
            this.tb_IFSC_Code.MaxLength = 50;
            this.tb_IFSC_Code.Name = "tb_IFSC_Code";
            this.tb_IFSC_Code.Size = new System.Drawing.Size(261, 30);
            this.tb_IFSC_Code.TabIndex = 13;
            // 
            // lbl_Branch
            // 
            this.lbl_Branch.AutoSize = true;
            this.lbl_Branch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Branch.Location = new System.Drawing.Point(473, 34);
            this.lbl_Branch.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Branch.Name = "lbl_Branch";
            this.lbl_Branch.Size = new System.Drawing.Size(85, 25);
            this.lbl_Branch.TabIndex = 25;
            this.lbl_Branch.Text = "Branch :";
            // 
            // tb_Branch
            // 
            this.tb_Branch.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Branch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Branch.Location = new System.Drawing.Point(633, 34);
            this.tb_Branch.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Branch.MaxLength = 50;
            this.tb_Branch.Name = "tb_Branch";
            this.tb_Branch.Size = new System.Drawing.Size(261, 30);
            this.tb_Branch.TabIndex = 12;
            this.tb_Branch.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Shop_Name_KeyPress);
            // 
            // cmb_Bink_Name
            // 
            this.cmb_Bink_Name.BackColor = System.Drawing.SystemColors.Info;
            this.cmb_Bink_Name.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Bink_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmb_Bink_Name.FormattingEnabled = true;
            this.cmb_Bink_Name.Location = new System.Drawing.Point(199, 160);
            this.cmb_Bink_Name.Name = "cmb_Bink_Name";
            this.cmb_Bink_Name.Size = new System.Drawing.Size(261, 33);
            this.cmb_Bink_Name.TabIndex = 11;
            // 
            // lbl_Bink_Name
            // 
            this.lbl_Bink_Name.AutoSize = true;
            this.lbl_Bink_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Bink_Name.Location = new System.Drawing.Point(31, 160);
            this.lbl_Bink_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Bink_Name.Name = "lbl_Bink_Name";
            this.lbl_Bink_Name.Size = new System.Drawing.Size(118, 25);
            this.lbl_Bink_Name.TabIndex = 8;
            this.lbl_Bink_Name.Text = "Bink Name :";
            // 
            // lbl_Account_No
            // 
            this.lbl_Account_No.AutoSize = true;
            this.lbl_Account_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Account_No.Location = new System.Drawing.Point(31, 92);
            this.lbl_Account_No.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Account_No.Name = "lbl_Account_No";
            this.lbl_Account_No.Size = new System.Drawing.Size(125, 25);
            this.lbl_Account_No.TabIndex = 6;
            this.lbl_Account_No.Text = "Account No :";
            // 
            // tb_Account_No
            // 
            this.tb_Account_No.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Account_No.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Account_No.Location = new System.Drawing.Point(199, 92);
            this.tb_Account_No.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Account_No.MaxLength = 12;
            this.tb_Account_No.Name = "tb_Account_No";
            this.tb_Account_No.Size = new System.Drawing.Size(261, 30);
            this.tb_Account_No.TabIndex = 10;
            this.tb_Account_No.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.frm_Add_Shop_KeyPress);
            // 
            // lbl_Account_Name
            // 
            this.lbl_Account_Name.AutoSize = true;
            this.lbl_Account_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Account_Name.Location = new System.Drawing.Point(31, 33);
            this.lbl_Account_Name.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Account_Name.Name = "lbl_Account_Name";
            this.lbl_Account_Name.Size = new System.Drawing.Size(152, 25);
            this.lbl_Account_Name.TabIndex = 4;
            this.lbl_Account_Name.Text = "Account Name :";
            // 
            // tb_Account_Name
            // 
            this.tb_Account_Name.BackColor = System.Drawing.SystemColors.Info;
            this.tb_Account_Name.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tb_Account_Name.Location = new System.Drawing.Point(199, 33);
            this.tb_Account_Name.Margin = new System.Windows.Forms.Padding(4);
            this.tb_Account_Name.MaxLength = 50;
            this.tb_Account_Name.Name = "tb_Account_Name";
            this.tb_Account_Name.Size = new System.Drawing.Size(261, 30);
            this.tb_Account_Name.TabIndex = 9;
            this.tb_Account_Name.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.tb_Shop_Name_KeyPress);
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
            this.btn_Refresh.Click += new System.EventHandler(this.btn_Refresh_Click);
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
            this.tab_Pag.Text = "Add Shop";
            this.tab_Pag.UseVisualStyleBackColor = true;
            // 
            // frm_Add_Shop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1580, 731);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frm_Add_Shop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Shop";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_Add_Shop_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.frm_Add_Shop_KeyPress);
            this.tb_Bink_Details.ResumeLayout(false);
            this.tb_Bink_Details.PerformLayout();
            this.gb_Export.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Pb_Shop_Logo)).EndInit();
            this.gb_Add_Add_Marchant_Details.ResumeLayout(false);
            this.gb_Add_Add_Marchant_Details.PerformLayout();
            this.gb_Account_Details.ResumeLayout(false);
            this.gb_Account_Details.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tab_Pag.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Header;
        private System.Windows.Forms.Label lbl_Date;
        private System.Windows.Forms.Panel tb_Bink_Details;
        private System.Windows.Forms.DateTimePicker dtp_Merchant_Date;
        private System.Windows.Forms.GroupBox gb_Export;
        private System.Windows.Forms.GroupBox gb_Add_Add_Marchant_Details;
        private System.Windows.Forms.Button btn_Submit;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tab_Pag;
        private System.Windows.Forms.GroupBox gb_Account_Details;
        private System.Windows.Forms.Label lbl_IFSC_Code;
        private System.Windows.Forms.TextBox tb_IFSC_Code;
        private System.Windows.Forms.Label lbl_Branch;
        private System.Windows.Forms.TextBox tb_Branch;
        private System.Windows.Forms.ComboBox cmb_Bink_Name;
        private System.Windows.Forms.Label lbl_Bink_Name;
        private System.Windows.Forms.Label lbl_Account_No;
        private System.Windows.Forms.TextBox tb_Account_No;
        private System.Windows.Forms.Label lbl_Account_Name;
        private System.Windows.Forms.TextBox tb_Account_Name;
        private System.Windows.Forms.PictureBox Pb_Shop_Logo;
        private System.Windows.Forms.Button btn_brows;
        private System.Windows.Forms.TextBox tb_city;
        private System.Windows.Forms.Label lblb_FSSAI_No;
        private System.Windows.Forms.TextBox tb_fssai_no;
        private System.Windows.Forms.Label lbl_GSTIN;
        private System.Windows.Forms.TextBox tb_GSTIN;
        private System.Windows.Forms.Label lbl_Shop_ID;
        private System.Windows.Forms.Label lbl_City;
        private System.Windows.Forms.TextBox tb_Shop_ID;
        private System.Windows.Forms.Label lbl_Shop_Name;
        private System.Windows.Forms.Label lbl_Owner_Mob_No;
        private System.Windows.Forms.Label lbl_Shop_Phone_No;
        private System.Windows.Forms.Label lbl_Owner_Name;
        private System.Windows.Forms.TextBox tb_Shop_Name;
        private System.Windows.Forms.TextBox tb_Owner_Mobile_No;
        private System.Windows.Forms.TextBox tb_Shop_Phone_No;
        private System.Windows.Forms.TextBox tb_Owner_Name;
        private System.Windows.Forms.CheckBox cb_Copy_as_No;
    }
}