
namespace PresentationLayer.Form
{
    partial class FormMain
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.panelHeader = new System.Windows.Forms.Panel();
            this.pictureBoxMenu = new System.Windows.Forms.PictureBox();
            this.pictureBoxLogout = new System.Windows.Forms.PictureBox();
            this.labelTime = new System.Windows.Forms.Label();
            this.labelPath = new System.Windows.Forms.Label();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.panelMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCashRegisterMenu = new System.Windows.Forms.Button();
            this.btnInventoryMenu = new System.Windows.Forms.Button();
            this.btnBuysMenu = new System.Windows.Forms.Button();
            this.btnSalesMenu = new System.Windows.Forms.Button();
            this.btnBalanceSuppliersMenu = new System.Windows.Forms.Button();
            this.btnBalanceCustomersMenu = new System.Windows.Forms.Button();
            this.btnConfigurationMenu = new System.Windows.Forms.Button();
            this.panelSidebarFooter = new System.Windows.Forms.Panel();
            this.pictureBoxUsers = new System.Windows.Forms.PictureBox();
            this.labelNameUser = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelForms = new System.Windows.Forms.Panel();
            this.timerDatetime = new System.Windows.Forms.Timer(this.components);
            this.flowLayoutPanelSubHeader = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnBrands = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnUnitOfMeasurements = new System.Windows.Forms.Button();
            this.btnStore = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnAjustmentInventory = new System.Windows.Forms.Button();
            this.btnKardex = new System.Windows.Forms.Button();
            this.btnSalesQuote = new System.Windows.Forms.Button();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnCompany = new System.Windows.Forms.Button();
            this.btnMethodPayments = new System.Windows.Forms.Button();
            this.btnDollarExchangeRate = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMenu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogout)).BeginInit();
            this.panelSideBar.SuspendLayout();
            this.panelMenu.SuspendLayout();
            this.panelSidebarFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxUsers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flowLayoutPanelSubHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(242)))), ((int)(((byte)(244)))));
            this.panelHeader.Controls.Add(this.pictureBoxMenu);
            this.panelHeader.Controls.Add(this.pictureBoxLogout);
            this.panelHeader.Controls.Add(this.labelTime);
            this.panelHeader.Controls.Add(this.labelPath);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(202, 0);
            this.panelHeader.Margin = new System.Windows.Forms.Padding(4);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1082, 33);
            this.panelHeader.TabIndex = 1;
            // 
            // pictureBoxMenu
            // 
            this.pictureBoxMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pictureBoxMenu.Image = global::PresentationLayer.Properties.Resources.icon_x;
            this.pictureBoxMenu.Location = new System.Drawing.Point(7, 4);
            this.pictureBoxMenu.Name = "pictureBoxMenu";
            this.pictureBoxMenu.Size = new System.Drawing.Size(24, 24);
            this.pictureBoxMenu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMenu.TabIndex = 0;
            this.pictureBoxMenu.TabStop = false;
            this.pictureBoxMenu.Click += new System.EventHandler(this.pictureBoxMenu_Click);
            // 
            // pictureBoxLogout
            // 
            this.pictureBoxLogout.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBoxLogout.Image = global::PresentationLayer.Properties.Resources.logout;
            this.pictureBoxLogout.Location = new System.Drawing.Point(1048, 5);
            this.pictureBoxLogout.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBoxLogout.Name = "pictureBoxLogout";
            this.pictureBoxLogout.Size = new System.Drawing.Size(24, 23);
            this.pictureBoxLogout.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogout.TabIndex = 4;
            this.pictureBoxLogout.TabStop = false;
            this.pictureBoxLogout.Click += new System.EventHandler(this.pictureBoxLogout_Click);
            // 
            // labelTime
            // 
            this.labelTime.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTime.AutoSize = true;
            this.labelTime.Font = new System.Drawing.Font("Microsoft PhagsPa", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTime.Location = new System.Drawing.Point(852, 9);
            this.labelTime.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTime.Name = "labelTime";
            this.labelTime.Size = new System.Drawing.Size(0, 16);
            this.labelTime.TabIndex = 1;
            this.labelTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelPath
            // 
            this.labelPath.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.labelPath.AutoSize = true;
            this.labelPath.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPath.Location = new System.Drawing.Point(41, 8);
            this.labelPath.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPath.Name = "labelPath";
            this.labelPath.Size = new System.Drawing.Size(0, 18);
            this.labelPath.TabIndex = 0;
            // 
            // panelSideBar
            // 
            this.panelSideBar.Controls.Add(this.panelMenu);
            this.panelSideBar.Controls.Add(this.panelSidebarFooter);
            this.panelSideBar.Controls.Add(this.pictureBox1);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 0);
            this.panelSideBar.Margin = new System.Windows.Forms.Padding(4);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(202, 749);
            this.panelSideBar.TabIndex = 2;
            // 
            // panelMenu
            // 
            this.panelMenu.AutoScroll = true;
            this.panelMenu.Controls.Add(this.btnCashRegisterMenu);
            this.panelMenu.Controls.Add(this.btnInventoryMenu);
            this.panelMenu.Controls.Add(this.btnBuysMenu);
            this.panelMenu.Controls.Add(this.btnSalesMenu);
            this.panelMenu.Controls.Add(this.btnBalanceSuppliersMenu);
            this.panelMenu.Controls.Add(this.btnBalanceCustomersMenu);
            this.panelMenu.Controls.Add(this.btnConfigurationMenu);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMenu.Location = new System.Drawing.Point(0, 76);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(202, 635);
            this.panelMenu.TabIndex = 3;
            // 
            // btnCashRegisterMenu
            // 
            this.btnCashRegisterMenu.BackColor = System.Drawing.Color.White;
            this.btnCashRegisterMenu.FlatAppearance.BorderSize = 0;
            this.btnCashRegisterMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCashRegisterMenu.Image = global::PresentationLayer.Properties.Resources.icon_caja;
            this.btnCashRegisterMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCashRegisterMenu.Location = new System.Drawing.Point(3, 3);
            this.btnCashRegisterMenu.Name = "btnCashRegisterMenu";
            this.btnCashRegisterMenu.Size = new System.Drawing.Size(180, 40);
            this.btnCashRegisterMenu.TabIndex = 20;
            this.btnCashRegisterMenu.Text = "Caja (POS)";
            this.btnCashRegisterMenu.UseVisualStyleBackColor = false;
            // 
            // btnInventoryMenu
            // 
            this.btnInventoryMenu.BackColor = System.Drawing.Color.White;
            this.btnInventoryMenu.FlatAppearance.BorderSize = 0;
            this.btnInventoryMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventoryMenu.Image = global::PresentationLayer.Properties.Resources.icon_inventory;
            this.btnInventoryMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventoryMenu.Location = new System.Drawing.Point(3, 49);
            this.btnInventoryMenu.Name = "btnInventoryMenu";
            this.btnInventoryMenu.Size = new System.Drawing.Size(180, 40);
            this.btnInventoryMenu.TabIndex = 12;
            this.btnInventoryMenu.Text = "Inventario";
            this.btnInventoryMenu.UseVisualStyleBackColor = false;
            this.btnInventoryMenu.Click += new System.EventHandler(this.btnInventoryMenu_Click);
            // 
            // btnBuysMenu
            // 
            this.btnBuysMenu.BackColor = System.Drawing.Color.White;
            this.btnBuysMenu.FlatAppearance.BorderSize = 0;
            this.btnBuysMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuysMenu.Image = global::PresentationLayer.Properties.Resources.icon_buys;
            this.btnBuysMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBuysMenu.Location = new System.Drawing.Point(3, 95);
            this.btnBuysMenu.Name = "btnBuysMenu";
            this.btnBuysMenu.Size = new System.Drawing.Size(180, 40);
            this.btnBuysMenu.TabIndex = 14;
            this.btnBuysMenu.Text = "Compras";
            this.btnBuysMenu.UseVisualStyleBackColor = false;
            this.btnBuysMenu.Click += new System.EventHandler(this.btnBuysMenu_Click);
            // 
            // btnSalesMenu
            // 
            this.btnSalesMenu.BackColor = System.Drawing.Color.White;
            this.btnSalesMenu.FlatAppearance.BorderSize = 0;
            this.btnSalesMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesMenu.Image = global::PresentationLayer.Properties.Resources.icon_sales;
            this.btnSalesMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesMenu.Location = new System.Drawing.Point(3, 141);
            this.btnSalesMenu.Name = "btnSalesMenu";
            this.btnSalesMenu.Size = new System.Drawing.Size(180, 40);
            this.btnSalesMenu.TabIndex = 16;
            this.btnSalesMenu.Text = "Ventas";
            this.btnSalesMenu.UseVisualStyleBackColor = false;
            // 
            // btnBalanceSuppliersMenu
            // 
            this.btnBalanceSuppliersMenu.BackColor = System.Drawing.Color.White;
            this.btnBalanceSuppliersMenu.FlatAppearance.BorderSize = 0;
            this.btnBalanceSuppliersMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBalanceSuppliersMenu.Image = global::PresentationLayer.Properties.Resources.cuentas_por_pagar;
            this.btnBalanceSuppliersMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBalanceSuppliersMenu.Location = new System.Drawing.Point(3, 187);
            this.btnBalanceSuppliersMenu.Name = "btnBalanceSuppliersMenu";
            this.btnBalanceSuppliersMenu.Size = new System.Drawing.Size(180, 40);
            this.btnBalanceSuppliersMenu.TabIndex = 18;
            this.btnBalanceSuppliersMenu.Text = "C. por pagar";
            this.btnBalanceSuppliersMenu.UseVisualStyleBackColor = false;
            // 
            // btnBalanceCustomersMenu
            // 
            this.btnBalanceCustomersMenu.BackColor = System.Drawing.Color.White;
            this.btnBalanceCustomersMenu.FlatAppearance.BorderSize = 0;
            this.btnBalanceCustomersMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBalanceCustomersMenu.Image = global::PresentationLayer.Properties.Resources.cuenta_por_cobrar;
            this.btnBalanceCustomersMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBalanceCustomersMenu.Location = new System.Drawing.Point(3, 233);
            this.btnBalanceCustomersMenu.Name = "btnBalanceCustomersMenu";
            this.btnBalanceCustomersMenu.Size = new System.Drawing.Size(180, 40);
            this.btnBalanceCustomersMenu.TabIndex = 19;
            this.btnBalanceCustomersMenu.Text = "C. por cobrar";
            this.btnBalanceCustomersMenu.UseVisualStyleBackColor = false;
            // 
            // btnConfigurationMenu
            // 
            this.btnConfigurationMenu.BackColor = System.Drawing.Color.White;
            this.btnConfigurationMenu.FlatAppearance.BorderSize = 0;
            this.btnConfigurationMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigurationMenu.Image = global::PresentationLayer.Properties.Resources.icon_configuracion;
            this.btnConfigurationMenu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConfigurationMenu.Location = new System.Drawing.Point(3, 279);
            this.btnConfigurationMenu.Name = "btnConfigurationMenu";
            this.btnConfigurationMenu.Size = new System.Drawing.Size(180, 40);
            this.btnConfigurationMenu.TabIndex = 21;
            this.btnConfigurationMenu.Text = "Configuración";
            this.btnConfigurationMenu.UseVisualStyleBackColor = false;
            this.btnConfigurationMenu.Click += new System.EventHandler(this.btnConfigurationMenu_Click);
            // 
            // panelSidebarFooter
            // 
            this.panelSidebarFooter.BackColor = System.Drawing.Color.SeaShell;
            this.panelSidebarFooter.Controls.Add(this.pictureBoxUsers);
            this.panelSidebarFooter.Controls.Add(this.labelNameUser);
            this.panelSidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelSidebarFooter.Location = new System.Drawing.Point(0, 711);
            this.panelSidebarFooter.Margin = new System.Windows.Forms.Padding(4);
            this.panelSidebarFooter.Name = "panelSidebarFooter";
            this.panelSidebarFooter.Size = new System.Drawing.Size(202, 38);
            this.panelSidebarFooter.TabIndex = 2;
            // 
            // pictureBoxUsers
            // 
            this.pictureBoxUsers.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxUsers.Image")));
            this.pictureBoxUsers.Location = new System.Drawing.Point(171, 4);
            this.pictureBoxUsers.Name = "pictureBoxUsers";
            this.pictureBoxUsers.Size = new System.Drawing.Size(30, 30);
            this.pictureBoxUsers.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxUsers.TabIndex = 4;
            this.pictureBoxUsers.TabStop = false;
            // 
            // labelNameUser
            // 
            this.labelNameUser.AutoEllipsis = true;
            this.labelNameUser.Font = new System.Drawing.Font("Microsoft New Tai Lue", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNameUser.Location = new System.Drawing.Point(4, 9);
            this.labelNameUser.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelNameUser.MaximumSize = new System.Drawing.Size(138, 21);
            this.labelNameUser.Name = "labelNameUser";
            this.labelNameUser.Size = new System.Drawing.Size(138, 21);
            this.labelNameUser.TabIndex = 21;
            this.labelNameUser.Text = "César Augusto Urroz Renteria";
            this.labelNameUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::PresentationLayer.Properties.Resources.logotipo;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(202, 76);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelForms
            // 
            this.panelForms.AutoSize = true;
            this.panelForms.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(236)))), ((int)(((byte)(239)))));
            this.panelForms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelForms.Location = new System.Drawing.Point(202, 95);
            this.panelForms.Name = "panelForms";
            this.panelForms.Size = new System.Drawing.Size(1082, 654);
            this.panelForms.TabIndex = 4;
            // 
            // timerDatetime
            // 
            this.timerDatetime.Enabled = true;
            this.timerDatetime.Interval = 1000;
            this.timerDatetime.Tick += new System.EventHandler(this.timerDatetime_Tick);
            // 
            // flowLayoutPanelSubHeader
            // 
            this.flowLayoutPanelSubHeader.AutoScroll = true;
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnUsers);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnBrands);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnCategories);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnUnitOfMeasurements);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnStore);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnProducts);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnInventory);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnAjustmentInventory);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnKardex);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnSalesQuote);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnSuppliers);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnCustomers);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnCompany);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnMethodPayments);
            this.flowLayoutPanelSubHeader.Controls.Add(this.btnDollarExchangeRate);
            this.flowLayoutPanelSubHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanelSubHeader.Location = new System.Drawing.Point(202, 33);
            this.flowLayoutPanelSubHeader.Name = "flowLayoutPanelSubHeader";
            this.flowLayoutPanelSubHeader.Size = new System.Drawing.Size(1082, 62);
            this.flowLayoutPanelSubHeader.TabIndex = 27;
            this.flowLayoutPanelSubHeader.WrapContents = false;
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.White;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Image = global::PresentationLayer.Properties.Resources.icon_user;
            this.btnUsers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.Location = new System.Drawing.Point(3, 3);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(114, 40);
            this.btnUsers.TabIndex = 15;
            this.btnUsers.Text = "Usuarios";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Visible = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnBrands
            // 
            this.btnBrands.BackColor = System.Drawing.Color.White;
            this.btnBrands.FlatAppearance.BorderSize = 0;
            this.btnBrands.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrands.Image = global::PresentationLayer.Properties.Resources.icon_brand;
            this.btnBrands.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBrands.Location = new System.Drawing.Point(123, 3);
            this.btnBrands.Name = "btnBrands";
            this.btnBrands.Size = new System.Drawing.Size(97, 40);
            this.btnBrands.TabIndex = 16;
            this.btnBrands.Text = "Marcas";
            this.btnBrands.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBrands.UseVisualStyleBackColor = false;
            this.btnBrands.Visible = false;
            this.btnBrands.Click += new System.EventHandler(this.btnBrands_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.BackColor = System.Drawing.Color.White;
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Image = global::PresentationLayer.Properties.Resources.icon_category;
            this.btnCategories.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCategories.Location = new System.Drawing.Point(226, 3);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(120, 40);
            this.btnCategories.TabIndex = 17;
            this.btnCategories.Text = "Categorias";
            this.btnCategories.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Visible = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnUnitOfMeasurements
            // 
            this.btnUnitOfMeasurements.BackColor = System.Drawing.Color.White;
            this.btnUnitOfMeasurements.FlatAppearance.BorderSize = 0;
            this.btnUnitOfMeasurements.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnitOfMeasurements.Image = global::PresentationLayer.Properties.Resources.icon_unitofmeasurement;
            this.btnUnitOfMeasurements.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUnitOfMeasurements.Location = new System.Drawing.Point(352, 3);
            this.btnUnitOfMeasurements.Name = "btnUnitOfMeasurements";
            this.btnUnitOfMeasurements.Size = new System.Drawing.Size(178, 40);
            this.btnUnitOfMeasurements.TabIndex = 18;
            this.btnUnitOfMeasurements.Text = "Unidad de medida";
            this.btnUnitOfMeasurements.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnUnitOfMeasurements.UseVisualStyleBackColor = false;
            this.btnUnitOfMeasurements.Visible = false;
            this.btnUnitOfMeasurements.Click += new System.EventHandler(this.btnUnitOfMeasurements_Click);
            // 
            // btnStore
            // 
            this.btnStore.BackColor = System.Drawing.Color.White;
            this.btnStore.FlatAppearance.BorderSize = 0;
            this.btnStore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStore.Image = global::PresentationLayer.Properties.Resources.icon_store;
            this.btnStore.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStore.Location = new System.Drawing.Point(536, 3);
            this.btnStore.Name = "btnStore";
            this.btnStore.Size = new System.Drawing.Size(112, 40);
            this.btnStore.TabIndex = 19;
            this.btnStore.Text = "Bodega";
            this.btnStore.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnStore.UseVisualStyleBackColor = false;
            this.btnStore.Visible = false;
            this.btnStore.Click += new System.EventHandler(this.btnStore_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.White;
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Image = global::PresentationLayer.Properties.Resources.icon_products;
            this.btnProducts.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.Location = new System.Drawing.Point(654, 3);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(123, 40);
            this.btnProducts.TabIndex = 20;
            this.btnProducts.Text = "Productos";
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Visible = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnInventory
            // 
            this.btnInventory.BackColor = System.Drawing.Color.White;
            this.btnInventory.FlatAppearance.BorderSize = 0;
            this.btnInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Image = global::PresentationLayer.Properties.Resources.icon_inventory;
            this.btnInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.Location = new System.Drawing.Point(783, 3);
            this.btnInventory.Name = "btnInventory";
            this.btnInventory.Size = new System.Drawing.Size(122, 40);
            this.btnInventory.TabIndex = 21;
            this.btnInventory.Text = "Inventario";
            this.btnInventory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Visible = false;
            // 
            // btnAjustmentInventory
            // 
            this.btnAjustmentInventory.BackColor = System.Drawing.Color.White;
            this.btnAjustmentInventory.FlatAppearance.BorderSize = 0;
            this.btnAjustmentInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjustmentInventory.Image = global::PresentationLayer.Properties.Resources.icon_ajustInventory;
            this.btnAjustmentInventory.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAjustmentInventory.Location = new System.Drawing.Point(911, 3);
            this.btnAjustmentInventory.Name = "btnAjustmentInventory";
            this.btnAjustmentInventory.Size = new System.Drawing.Size(185, 40);
            this.btnAjustmentInventory.TabIndex = 25;
            this.btnAjustmentInventory.Text = "Ajuste de inventario";
            this.btnAjustmentInventory.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAjustmentInventory.UseVisualStyleBackColor = false;
            this.btnAjustmentInventory.Visible = false;
            // 
            // btnKardex
            // 
            this.btnKardex.BackColor = System.Drawing.Color.White;
            this.btnKardex.FlatAppearance.BorderSize = 0;
            this.btnKardex.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKardex.Image = global::PresentationLayer.Properties.Resources.icon_kardex;
            this.btnKardex.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKardex.Location = new System.Drawing.Point(1102, 3);
            this.btnKardex.Name = "btnKardex";
            this.btnKardex.Size = new System.Drawing.Size(101, 40);
            this.btnKardex.TabIndex = 22;
            this.btnKardex.Text = "Kardex";
            this.btnKardex.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnKardex.UseVisualStyleBackColor = false;
            this.btnKardex.Visible = false;
            // 
            // btnSalesQuote
            // 
            this.btnSalesQuote.BackColor = System.Drawing.Color.White;
            this.btnSalesQuote.FlatAppearance.BorderSize = 0;
            this.btnSalesQuote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalesQuote.Image = global::PresentationLayer.Properties.Resources.icon_salesquote;
            this.btnSalesQuote.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalesQuote.Location = new System.Drawing.Point(1209, 3);
            this.btnSalesQuote.Name = "btnSalesQuote";
            this.btnSalesQuote.Size = new System.Drawing.Size(114, 40);
            this.btnSalesQuote.TabIndex = 15;
            this.btnSalesQuote.Text = "Proformas";
            this.btnSalesQuote.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSalesQuote.UseVisualStyleBackColor = false;
            this.btnSalesQuote.Visible = false;
            // 
            // btnSuppliers
            // 
            this.btnSuppliers.BackColor = System.Drawing.Color.White;
            this.btnSuppliers.FlatAppearance.BorderSize = 0;
            this.btnSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuppliers.Image = global::PresentationLayer.Properties.Resources.suppliers;
            this.btnSuppliers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuppliers.Location = new System.Drawing.Point(1329, 3);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new System.Drawing.Size(133, 40);
            this.btnSuppliers.TabIndex = 24;
            this.btnSuppliers.Text = "Proveedores";
            this.btnSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSuppliers.UseVisualStyleBackColor = false;
            this.btnSuppliers.Visible = false;
            // 
            // btnCustomers
            // 
            this.btnCustomers.BackColor = System.Drawing.Color.White;
            this.btnCustomers.FlatAppearance.BorderSize = 0;
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Image = global::PresentationLayer.Properties.Resources.customers;
            this.btnCustomers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.Location = new System.Drawing.Point(1468, 3);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Size = new System.Drawing.Size(101, 40);
            this.btnCustomers.TabIndex = 23;
            this.btnCustomers.Text = "Clientes";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCustomers.UseVisualStyleBackColor = false;
            this.btnCustomers.Visible = false;
            // 
            // btnCompany
            // 
            this.btnCompany.BackColor = System.Drawing.Color.White;
            this.btnCompany.FlatAppearance.BorderSize = 0;
            this.btnCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompany.Image = global::PresentationLayer.Properties.Resources.home;
            this.btnCompany.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCompany.Location = new System.Drawing.Point(1575, 3);
            this.btnCompany.Name = "btnCompany";
            this.btnCompany.Size = new System.Drawing.Size(112, 40);
            this.btnCompany.TabIndex = 26;
            this.btnCompany.Text = "Empresa";
            this.btnCompany.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCompany.UseVisualStyleBackColor = false;
            this.btnCompany.Visible = false;
            // 
            // btnMethodPayments
            // 
            this.btnMethodPayments.BackColor = System.Drawing.Color.White;
            this.btnMethodPayments.FlatAppearance.BorderSize = 0;
            this.btnMethodPayments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMethodPayments.Image = global::PresentationLayer.Properties.Resources.payment_method;
            this.btnMethodPayments.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMethodPayments.Location = new System.Drawing.Point(1693, 3);
            this.btnMethodPayments.Name = "btnMethodPayments";
            this.btnMethodPayments.Size = new System.Drawing.Size(165, 40);
            this.btnMethodPayments.TabIndex = 27;
            this.btnMethodPayments.Text = "Metodo de pago";
            this.btnMethodPayments.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnMethodPayments.UseVisualStyleBackColor = false;
            this.btnMethodPayments.Visible = false;
            // 
            // btnDollarExchangeRate
            // 
            this.btnDollarExchangeRate.BackColor = System.Drawing.Color.White;
            this.btnDollarExchangeRate.FlatAppearance.BorderSize = 0;
            this.btnDollarExchangeRate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDollarExchangeRate.Image = global::PresentationLayer.Properties.Resources.currency_change;
            this.btnDollarExchangeRate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDollarExchangeRate.Location = new System.Drawing.Point(1864, 3);
            this.btnDollarExchangeRate.Name = "btnDollarExchangeRate";
            this.btnDollarExchangeRate.Size = new System.Drawing.Size(165, 40);
            this.btnDollarExchangeRate.TabIndex = 28;
            this.btnDollarExchangeRate.Text = "Cambio de dolar";
            this.btnDollarExchangeRate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDollarExchangeRate.UseVisualStyleBackColor = false;
            this.btnDollarExchangeRate.Visible = false;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1284, 749);
            this.Controls.Add(this.panelForms);
            this.Controls.Add(this.flowLayoutPanelSubHeader);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSideBar);
            this.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMenu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLogout)).EndInit();
            this.panelSideBar.ResumeLayout(false);
            this.panelMenu.ResumeLayout(false);
            this.panelSidebarFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxUsers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flowLayoutPanelSubHeader.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label labelPath;
        private System.Windows.Forms.Label labelTime;
        private System.Windows.Forms.Panel panelSidebarFooter;
        private System.Windows.Forms.Label labelNameUser;
        private System.Windows.Forms.PictureBox pictureBoxLogout;
        private System.Windows.Forms.PictureBox pictureBoxUsers;
        private System.Windows.Forms.PictureBox pictureBoxMenu;
        private System.Windows.Forms.Timer timerDatetime;
        public System.Windows.Forms.Panel panelForms;
        private System.Windows.Forms.FlowLayoutPanel panelMenu;
        private System.Windows.Forms.Button btnBuysMenu;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnSalesMenu;
        private System.Windows.Forms.Button btnBalanceSuppliersMenu;
        private System.Windows.Forms.Button btnBalanceCustomersMenu;
        private System.Windows.Forms.Button btnCashRegisterMenu;
        private System.Windows.Forms.Button btnConfigurationMenu;
        private System.Windows.Forms.Button btnSalesQuote;
        private System.Windows.Forms.Button btnInventoryMenu;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnKardex;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnStore;
        private System.Windows.Forms.Button btnUnitOfMeasurements;
        private System.Windows.Forms.Button btnCategories;
        private System.Windows.Forms.Button btnBrands;
        private System.Windows.Forms.Button btnAjustmentInventory;
        private System.Windows.Forms.Button btnCompany;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelSubHeader;
        private System.Windows.Forms.Button btnMethodPayments;
        private System.Windows.Forms.Button btnDollarExchangeRate;
    }
}