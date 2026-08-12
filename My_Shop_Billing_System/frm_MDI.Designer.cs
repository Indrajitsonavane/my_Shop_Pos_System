
namespace My_Shop_Billing_System
{
    partial class frm_MDI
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
            this.mnu_User = new System.Windows.Forms.ToolStripMenuItem();
            this.addUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_Shop = new System.Windows.Forms.ToolStripMenuItem();
            this.addShopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewShopToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGOUTToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_Bottom_Manu = new System.Windows.Forms.ToolStrip();
            this.ts_User = new System.Windows.Forms.ToolStripLabel();
            this.ts_Devloped_By = new System.Windows.Forms.ToolStripLabel();
            this.viewSupplierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MDI_Manu_Strip = new System.Windows.Forms.MenuStrip();
            this.homeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_Sale = new System.Windows.Forms.ToolStripMenuItem();
            this.addCustomerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewCustomerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_Product = new System.Windows.Forms.ToolStripMenuItem();
            this.addProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewProductToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_Category = new System.Windows.Forms.ToolStripMenuItem();
            this.addCetegoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateCetegoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewCAtegoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_Stock = new System.Windows.Forms.ToolStripMenuItem();
            this.addStockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewStockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_Supplier = new System.Windows.Forms.ToolStripMenuItem();
            this.addSuppliertoolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateSupplierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnu_setting = new System.Windows.Forms.ToolStripMenuItem();
            this.lOGINToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ts_Bottom_Manu.SuspendLayout();
            this.MDI_Manu_Strip.SuspendLayout();
            this.SuspendLayout();
            // 
            // mnu_User
            // 
            this.mnu_User.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addUserToolStripMenuItem,
            this.viewUserToolStripMenuItem});
            this.mnu_User.ForeColor = System.Drawing.Color.Black;
            this.mnu_User.Name = "mnu_User";
            this.mnu_User.Size = new System.Drawing.Size(70, 32);
            this.mnu_User.Text = "User ";
            // 
            // addUserToolStripMenuItem
            // 
            this.addUserToolStripMenuItem.Name = "addUserToolStripMenuItem";
            this.addUserToolStripMenuItem.Size = new System.Drawing.Size(267, 32);
            this.addUserToolStripMenuItem.Text = "Add / Update User ";
            this.addUserToolStripMenuItem.Click += new System.EventHandler(this.addUserToolStripMenuItem_Click);
            // 
            // viewUserToolStripMenuItem
            // 
            this.viewUserToolStripMenuItem.Name = "viewUserToolStripMenuItem";
            this.viewUserToolStripMenuItem.Size = new System.Drawing.Size(267, 32);
            this.viewUserToolStripMenuItem.Text = "View User";
            this.viewUserToolStripMenuItem.Click += new System.EventHandler(this.viewUserToolStripMenuItem_Click);
            // 
            // mnu_Shop
            // 
            this.mnu_Shop.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addShopToolStripMenuItem,
            this.viewShopToolStripMenuItem});
            this.mnu_Shop.ForeColor = System.Drawing.Color.Black;
            this.mnu_Shop.Name = "mnu_Shop";
            this.mnu_Shop.Size = new System.Drawing.Size(72, 32);
            this.mnu_Shop.Text = "Shop";
            // 
            // addShopToolStripMenuItem
            // 
            this.addShopToolStripMenuItem.Name = "addShopToolStripMenuItem";
            this.addShopToolStripMenuItem.Size = new System.Drawing.Size(190, 32);
            this.addShopToolStripMenuItem.Text = "Add Shop";
            this.addShopToolStripMenuItem.Click += new System.EventHandler(this.addShopToolStripMenuItem_Click);
            // 
            // viewShopToolStripMenuItem
            // 
            this.viewShopToolStripMenuItem.Name = "viewShopToolStripMenuItem";
            this.viewShopToolStripMenuItem.Size = new System.Drawing.Size(190, 32);
            this.viewShopToolStripMenuItem.Text = "View Shop";
            this.viewShopToolStripMenuItem.Click += new System.EventHandler(this.viewShopToolStripMenuItem_Click);
            // 
            // lOGOUTToolStripMenuItem
            // 
            this.lOGOUTToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lOGOUTToolStripMenuItem.Name = "lOGOUTToolStripMenuItem";
            this.lOGOUTToolStripMenuItem.Size = new System.Drawing.Size(107, 32);
            this.lOGOUTToolStripMenuItem.Text = "LOG OUT";
            this.lOGOUTToolStripMenuItem.Click += new System.EventHandler(this.lOGOUTToolStripMenuItem_Click);
            // 
            // ts_Bottom_Manu
            // 
            this.ts_Bottom_Manu.BackColor = System.Drawing.SystemColors.Control;
            this.ts_Bottom_Manu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ts_Bottom_Manu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ts_Bottom_Manu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ts_User,
            this.ts_Devloped_By});
            this.ts_Bottom_Manu.Location = new System.Drawing.Point(0, 1024);
            this.ts_Bottom_Manu.Name = "ts_Bottom_Manu";
            this.ts_Bottom_Manu.Size = new System.Drawing.Size(1924, 31);
            this.ts_Bottom_Manu.TabIndex = 9;
            // 
            // ts_User
            // 
            this.ts_User.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ts_User.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ts_User.Name = "ts_User";
            this.ts_User.Size = new System.Drawing.Size(51, 28);
            this.ts_User.Text = "User";
            // 
            // ts_Devloped_By
            // 
            this.ts_Devloped_By.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.ts_Devloped_By.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.ts_Devloped_By.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ts_Devloped_By.Name = "ts_Devloped_By";
            this.ts_Devloped_By.Size = new System.Drawing.Size(163, 28);
            this.ts_Devloped_By.Text = "Devloped By = \"\"";
            this.ts_Devloped_By.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // viewSupplierToolStripMenuItem
            // 
            this.viewSupplierToolStripMenuItem.Name = "viewSupplierToolStripMenuItem";
            this.viewSupplierToolStripMenuItem.Size = new System.Drawing.Size(241, 32);
            this.viewSupplierToolStripMenuItem.Text = "View Supplier";
            this.viewSupplierToolStripMenuItem.Click += new System.EventHandler(this.viewSupplierToolStripMenuItem_Click);
            // 
            // MDI_Manu_Strip
            // 
            this.MDI_Manu_Strip.BackColor = System.Drawing.Color.Gold;
            this.MDI_Manu_Strip.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.MDI_Manu_Strip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.MDI_Manu_Strip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.homeToolStripMenuItem,
            this.mnu_Sale,
            this.mnu_Product,
            this.mnu_Category,
            this.mnu_Stock,
            this.mnu_Supplier,
            this.mnu_User,
            this.mnu_Shop,
            this.lOGOUTToolStripMenuItem,
            this.mnu_setting,
            this.lOGINToolStripMenuItem});
            this.MDI_Manu_Strip.Location = new System.Drawing.Point(0, 0);
            this.MDI_Manu_Strip.Name = "MDI_Manu_Strip";
            this.MDI_Manu_Strip.Size = new System.Drawing.Size(1924, 36);
            this.MDI_Manu_Strip.TabIndex = 7;
            this.MDI_Manu_Strip.Text = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            this.homeToolStripMenuItem.ForeColor = System.Drawing.Color.Black;
            this.homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            this.homeToolStripMenuItem.Size = new System.Drawing.Size(79, 32);
            this.homeToolStripMenuItem.Text = "Home";
            this.homeToolStripMenuItem.Click += new System.EventHandler(this.homeToolStripMenuItem_Click);
            // 
            // mnu_Sale
            // 
            this.mnu_Sale.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addCustomerToolStripMenuItem,
            this.viewCustomerToolStripMenuItem});
            this.mnu_Sale.ForeColor = System.Drawing.Color.Black;
            this.mnu_Sale.Name = "mnu_Sale";
            this.mnu_Sale.Size = new System.Drawing.Size(70, 32);
            this.mnu_Sale.Text = "Sales";
            // 
            // addCustomerToolStripMenuItem
            // 
            this.addCustomerToolStripMenuItem.Name = "addCustomerToolStripMenuItem";
            this.addCustomerToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.addCustomerToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.addCustomerToolStripMenuItem.Text = "Add Bill";
            this.addCustomerToolStripMenuItem.Click += new System.EventHandler(this.addCustomerToolStripMenuItem_Click);
            // 
            // viewCustomerToolStripMenuItem
            // 
            this.viewCustomerToolStripMenuItem.Name = "viewCustomerToolStripMenuItem";
            this.viewCustomerToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.viewCustomerToolStripMenuItem.Size = new System.Drawing.Size(234, 32);
            this.viewCustomerToolStripMenuItem.Text = "View Bill";
            this.viewCustomerToolStripMenuItem.Click += new System.EventHandler(this.viewCustomerToolStripMenuItem_Click);
            // 
            // mnu_Product
            // 
            this.mnu_Product.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addProductToolStripMenuItem,
            this.updateProductToolStripMenuItem,
            this.viewProductToolStripMenuItem});
            this.mnu_Product.ForeColor = System.Drawing.Color.Black;
            this.mnu_Product.Name = "mnu_Product";
            this.mnu_Product.Size = new System.Drawing.Size(95, 32);
            this.mnu_Product.Text = "Product";
            // 
            // addProductToolStripMenuItem
            // 
            this.addProductToolStripMenuItem.Name = "addProductToolStripMenuItem";
            this.addProductToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.addProductToolStripMenuItem.Size = new System.Drawing.Size(282, 32);
            this.addProductToolStripMenuItem.Text = "Add Product";
            this.addProductToolStripMenuItem.Click += new System.EventHandler(this.addProductToolStripMenuItem_Click);
            // 
            // updateProductToolStripMenuItem
            // 
            this.updateProductToolStripMenuItem.Name = "updateProductToolStripMenuItem";
            this.updateProductToolStripMenuItem.Size = new System.Drawing.Size(282, 32);
            this.updateProductToolStripMenuItem.Text = "Edit Product";
            this.updateProductToolStripMenuItem.Click += new System.EventHandler(this.updateProductToolStripMenuItem_Click);
            // 
            // viewProductToolStripMenuItem
            // 
            this.viewProductToolStripMenuItem.Name = "viewProductToolStripMenuItem";
            this.viewProductToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.viewProductToolStripMenuItem.Size = new System.Drawing.Size(282, 32);
            this.viewProductToolStripMenuItem.Text = "View Product";
            this.viewProductToolStripMenuItem.Click += new System.EventHandler(this.viewProductToolStripMenuItem_Click);
            // 
            // mnu_Category
            // 
            this.mnu_Category.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addCetegoryToolStripMenuItem,
            this.updateCetegoryToolStripMenuItem,
            this.viewCAtegoryToolStripMenuItem});
            this.mnu_Category.ForeColor = System.Drawing.Color.Black;
            this.mnu_Category.Name = "mnu_Category";
            this.mnu_Category.Size = new System.Drawing.Size(106, 32);
            this.mnu_Category.Text = "Category";
            // 
            // addCetegoryToolStripMenuItem
            // 
            this.addCetegoryToolStripMenuItem.Name = "addCetegoryToolStripMenuItem";
            this.addCetegoryToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.addCetegoryToolStripMenuItem.Text = "Add Cetegory";
            this.addCetegoryToolStripMenuItem.Click += new System.EventHandler(this.addCetegoryToolStripMenuItem_Click);
            // 
            // updateCetegoryToolStripMenuItem
            // 
            this.updateCetegoryToolStripMenuItem.Name = "updateCetegoryToolStripMenuItem";
            this.updateCetegoryToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.updateCetegoryToolStripMenuItem.Text = "Edit Cetegory";
            // 
            // viewCAtegoryToolStripMenuItem
            // 
            this.viewCAtegoryToolStripMenuItem.Name = "viewCAtegoryToolStripMenuItem";
            this.viewCAtegoryToolStripMenuItem.Size = new System.Drawing.Size(224, 32);
            this.viewCAtegoryToolStripMenuItem.Text = "View Category";
            this.viewCAtegoryToolStripMenuItem.Click += new System.EventHandler(this.viewCAtegoryToolStripMenuItem_Click);
            // 
            // mnu_Stock
            // 
            this.mnu_Stock.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addStockToolStripMenuItem,
            this.viewStockToolStripMenuItem});
            this.mnu_Stock.ForeColor = System.Drawing.Color.Black;
            this.mnu_Stock.Name = "mnu_Stock";
            this.mnu_Stock.Size = new System.Drawing.Size(74, 32);
            this.mnu_Stock.Text = "Stock";
            // 
            // addStockToolStripMenuItem
            // 
            this.addStockToolStripMenuItem.Name = "addStockToolStripMenuItem";
            this.addStockToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F10;
            this.addStockToolStripMenuItem.Size = new System.Drawing.Size(236, 32);
            this.addStockToolStripMenuItem.Text = "Add Stock";
            this.addStockToolStripMenuItem.Click += new System.EventHandler(this.addStockToolStripMenuItem_Click);
            // 
            // viewStockToolStripMenuItem
            // 
            this.viewStockToolStripMenuItem.Name = "viewStockToolStripMenuItem";
            this.viewStockToolStripMenuItem.ShortcutKeys = System.Windows.Forms.Keys.F11;
            this.viewStockToolStripMenuItem.Size = new System.Drawing.Size(236, 32);
            this.viewStockToolStripMenuItem.Text = "View Stock";
            this.viewStockToolStripMenuItem.Click += new System.EventHandler(this.viewStockToolStripMenuItem_Click);
            // 
            // mnu_Supplier
            // 
            this.mnu_Supplier.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.addSuppliertoolStripMenuItem,
            this.updateSupplierToolStripMenuItem,
            this.viewSupplierToolStripMenuItem});
            this.mnu_Supplier.ForeColor = System.Drawing.Color.Black;
            this.mnu_Supplier.Name = "mnu_Supplier";
            this.mnu_Supplier.Size = new System.Drawing.Size(99, 32);
            this.mnu_Supplier.Text = "Supplier";
            // 
            // addSuppliertoolStripMenuItem
            // 
            this.addSuppliertoolStripMenuItem.Name = "addSuppliertoolStripMenuItem";
            this.addSuppliertoolStripMenuItem.Size = new System.Drawing.Size(241, 32);
            this.addSuppliertoolStripMenuItem.Text = "Add Supplier";
            this.addSuppliertoolStripMenuItem.Click += new System.EventHandler(this.addSuppliertoolStripMenuItem_Click);
            // 
            // updateSupplierToolStripMenuItem
            // 
            this.updateSupplierToolStripMenuItem.Name = "updateSupplierToolStripMenuItem";
            this.updateSupplierToolStripMenuItem.Size = new System.Drawing.Size(241, 32);
            this.updateSupplierToolStripMenuItem.Text = "Update Supplier";
            this.updateSupplierToolStripMenuItem.Click += new System.EventHandler(this.updateSupplierToolStripMenuItem_Click);
            // 
            // mnu_setting
            // 
            this.mnu_setting.Name = "mnu_setting";
            this.mnu_setting.Size = new System.Drawing.Size(89, 32);
            this.mnu_setting.Text = "Setting";
            // 
            // lOGINToolStripMenuItem
            // 
            this.lOGINToolStripMenuItem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.lOGINToolStripMenuItem.Name = "lOGINToolStripMenuItem";
            this.lOGINToolStripMenuItem.Size = new System.Drawing.Size(83, 32);
            this.lOGINToolStripMenuItem.Text = "LOGIN";
            this.lOGINToolStripMenuItem.Click += new System.EventHandler(this.lOGINToolStripMenuItem_Click);
            // 
            // frm_MDI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(1924, 1055);
            this.Controls.Add(this.ts_Bottom_Manu);
            this.Controls.Add(this.MDI_Manu_Strip);
            this.IsMdiContainer = true;
            this.Name = "frm_MDI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frm_MDI";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frm_MDI_Load);
            this.ts_Bottom_Manu.ResumeLayout(false);
            this.ts_Bottom_Manu.PerformLayout();
            this.MDI_Manu_Strip.ResumeLayout(false);
            this.MDI_Manu_Strip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolStripMenuItem mnu_User;
        private System.Windows.Forms.ToolStripMenuItem addUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_Shop;
        private System.Windows.Forms.ToolStripMenuItem addShopToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewShopToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lOGOUTToolStripMenuItem;
        private System.Windows.Forms.ToolStrip ts_Bottom_Manu;
        private System.Windows.Forms.ToolStripLabel ts_User;
        private System.Windows.Forms.ToolStripLabel ts_Devloped_By;
        private System.Windows.Forms.ToolStripMenuItem viewSupplierToolStripMenuItem;
        private System.Windows.Forms.MenuStrip MDI_Manu_Strip;
        private System.Windows.Forms.ToolStripMenuItem homeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_Sale;
        private System.Windows.Forms.ToolStripMenuItem addCustomerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewCustomerToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_Product;
        private System.Windows.Forms.ToolStripMenuItem addProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewProductToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_Category;
        private System.Windows.Forms.ToolStripMenuItem addCetegoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateCetegoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewCAtegoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_Stock;
        private System.Windows.Forms.ToolStripMenuItem addStockToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem viewStockToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_Supplier;
        private System.Windows.Forms.ToolStripMenuItem addSuppliertoolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateSupplierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mnu_setting;
        private System.Windows.Forms.ToolStripMenuItem lOGINToolStripMenuItem;
    }
}