
namespace PresentationLayer.Forms.Products
{
    partial class FormNewProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNewProduct));
            this.dateTimePickerDueDate = new System.Windows.Forms.DateTimePicker();
            this.checkBoxExpire = new System.Windows.Forms.CheckBox();
            this.checkBoxInventory = new System.Windows.Forms.CheckBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbStore = new PresentationLayer.ControlsUsers.SearchableComboBox();
            this.cmbUniOfMeasurement = new PresentationLayer.ControlsUsers.SearchableComboBox();
            this.cmbCategory = new PresentationLayer.ControlsUsers.SearchableComboBox();
            this.cmbBrand = new PresentationLayer.ControlsUsers.SearchableComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.comboBoxState = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtPurcharsePrice = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtBarCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtMaximumQuantity = new System.Windows.Forms.TextBox();
            this.txtMinimumQuantity = new System.Windows.Forms.TextBox();
            this.txtAmountPrint = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panelBarCode = new System.Windows.Forms.Panel();
            this.buttonPrintBarCode = new System.Windows.Forms.Button();
            this.buttonGenerateBarCode = new System.Windows.Forms.Button();
            this.pictureBoxBarCode = new System.Windows.Forms.PictureBox();
            this.label23 = new System.Windows.Forms.Label();
            this.pictureBoxProduct = new System.Windows.Forms.PictureBox();
            this.buttonUploadImage = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtUtility1 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtPrice1 = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtUtility2 = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtPrice2 = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtUtility3 = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtPrice3 = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtUtility4 = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtPrice4 = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2.SuspendLayout();
            this.panelBarCode.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBarCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dateTimePickerDueDate
            // 
            this.dateTimePickerDueDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePickerDueDate.Location = new System.Drawing.Point(236, 372);
            this.dateTimePickerDueDate.Name = "dateTimePickerDueDate";
            this.dateTimePickerDueDate.Size = new System.Drawing.Size(162, 20);
            this.dateTimePickerDueDate.TabIndex = 33;
            this.dateTimePickerDueDate.Value = new System.DateTime(2026, 12, 23, 19, 57, 57, 0);
            // 
            // checkBoxExpire
            // 
            this.checkBoxExpire.AutoSize = true;
            this.checkBoxExpire.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxExpire.Location = new System.Drawing.Point(16, 370);
            this.checkBoxExpire.Name = "checkBoxExpire";
            this.checkBoxExpire.Size = new System.Drawing.Size(79, 22);
            this.checkBoxExpire.TabIndex = 32;
            this.checkBoxExpire.Text = "¿Vence?";
            this.checkBoxExpire.UseVisualStyleBackColor = true;
            this.checkBoxExpire.CheckedChanged += new System.EventHandler(this.checkBoxExpire_CheckedChanged);
            // 
            // checkBoxInventory
            // 
            this.checkBoxInventory.AutoSize = true;
            this.checkBoxInventory.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxInventory.Location = new System.Drawing.Point(16, 413);
            this.checkBoxInventory.Name = "checkBoxInventory";
            this.checkBoxInventory.Size = new System.Drawing.Size(186, 22);
            this.checkBoxInventory.TabIndex = 19;
            this.checkBoxInventory.Text = "¿Dispone de inventario?";
            this.checkBoxInventory.UseVisualStyleBackColor = true;
            this.checkBoxInventory.CheckedChanged += new System.EventHandler(this.checkBoxInvenyory_CheckedChanged);
            // 
            // txtStock
            // 
            this.txtStock.Location = new System.Drawing.Point(235, 418);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(167, 20);
            this.txtStock.TabIndex = 17;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(237, 397);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(123, 18);
            this.label24.TabIndex = 18;
            this.label24.Text = "Stock disponible:";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(169, 96);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(147, 18);
            this.label18.TabIndex = 4;
            this.label18.Text = "Cantidad a imprimir:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.cmbStore);
            this.panel2.Controls.Add(this.cmbUniOfMeasurement);
            this.panel2.Controls.Add(this.cmbCategory);
            this.panel2.Controls.Add(this.cmbBrand);
            this.panel2.Controls.Add(this.label21);
            this.panel2.Controls.Add(this.label22);
            this.panel2.Controls.Add(this.label20);
            this.panel2.Controls.Add(this.label19);
            this.panel2.Location = new System.Drawing.Point(413, 253);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(452, 185);
            this.panel2.TabIndex = 37;
            // 
            // cmbStore
            // 
            this.cmbStore.AddNewText = "+ Nueva marca";
            this.cmbStore.BackColor = System.Drawing.Color.White;
            this.cmbStore.DisplayMember = "";
            this.cmbStore.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbStore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.cmbStore.Location = new System.Drawing.Point(237, 129);
            this.cmbStore.MinimumSize = new System.Drawing.Size(150, 42);
            this.cmbStore.Name = "cmbStore";
            this.cmbStore.SearchText = "";
            this.cmbStore.Size = new System.Drawing.Size(208, 42);
            this.cmbStore.TabIndex = 43;
            this.cmbStore.ValueMember = "";
            // 
            // cmbUniOfMeasurement
            // 
            this.cmbUniOfMeasurement.AddNewText = "+ Nueva marca";
            this.cmbUniOfMeasurement.BackColor = System.Drawing.Color.White;
            this.cmbUniOfMeasurement.DisplayMember = "";
            this.cmbUniOfMeasurement.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbUniOfMeasurement.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.cmbUniOfMeasurement.Location = new System.Drawing.Point(11, 129);
            this.cmbUniOfMeasurement.MinimumSize = new System.Drawing.Size(150, 42);
            this.cmbUniOfMeasurement.Name = "cmbUniOfMeasurement";
            this.cmbUniOfMeasurement.SearchText = "";
            this.cmbUniOfMeasurement.Size = new System.Drawing.Size(208, 42);
            this.cmbUniOfMeasurement.TabIndex = 42;
            this.cmbUniOfMeasurement.ValueMember = "";
            // 
            // cmbCategory
            // 
            this.cmbCategory.AddNewText = "+ Nueva categoría";
            this.cmbCategory.BackColor = System.Drawing.Color.White;
            this.cmbCategory.DisplayMember = "";
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.cmbCategory.Location = new System.Drawing.Point(237, 32);
            this.cmbCategory.MinimumSize = new System.Drawing.Size(150, 42);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.SearchText = "";
            this.cmbCategory.Size = new System.Drawing.Size(208, 42);
            this.cmbCategory.TabIndex = 41;
            this.cmbCategory.ValueMember = "";
            // 
            // cmbBrand
            // 
            this.cmbBrand.AddNewText = "+ Nueva marca";
            this.cmbBrand.BackColor = System.Drawing.Color.White;
            this.cmbBrand.DisplayMember = "";
            this.cmbBrand.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(50)))), ((int)(((byte)(65)))));
            this.cmbBrand.Location = new System.Drawing.Point(11, 32);
            this.cmbBrand.MinimumSize = new System.Drawing.Size(150, 42);
            this.cmbBrand.Name = "cmbBrand";
            this.cmbBrand.SearchText = "";
            this.cmbBrand.Size = new System.Drawing.Size(208, 42);
            this.cmbBrand.TabIndex = 40;
            this.cmbBrand.ValueMember = "";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(240, 108);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(64, 18);
            this.label21.TabIndex = 14;
            this.label21.Text = "Bodega:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(12, 108);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(136, 18);
            this.label22.TabIndex = 12;
            this.label22.Text = "Unidad de medida:";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(242, 11);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(78, 18);
            this.label20.TabIndex = 10;
            this.label20.Text = "Categoría:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(14, 11);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(54, 18);
            this.label19.TabIndex = 8;
            this.label19.Text = "Marca:";
            // 
            // comboBoxState
            // 
            this.comboBoxState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxState.FormattingEnabled = true;
            this.comboBoxState.Items.AddRange(new object[] {
            "Activo",
            "Inactivo"});
            this.comboBoxState.Location = new System.Drawing.Point(236, 290);
            this.comboBoxState.Name = "comboBoxState";
            this.comboBoxState.Size = new System.Drawing.Size(166, 21);
            this.comboBoxState.TabIndex = 30;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(239, 268);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 18);
            this.label7.TabIndex = 29;
            this.label7.Text = "Estado:";
            // 
            // txtPurcharsePrice
            // 
            this.txtPurcharsePrice.Location = new System.Drawing.Point(18, 291);
            this.txtPurcharsePrice.Name = "txtPurcharsePrice";
            this.txtPurcharsePrice.Size = new System.Drawing.Size(164, 20);
            this.txtPurcharsePrice.TabIndex = 23;
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(18, 242);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(384, 20);
            this.txtName.TabIndex = 21;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(237, 316);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(130, 18);
            this.label6.TabIndex = 28;
            this.label6.Text = "Cantidad maxima:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(17, 316);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 18);
            this.label5.TabIndex = 26;
            this.label5.Text = "Cantidad minima:";
            // 
            // txtBarCode
            // 
            this.txtBarCode.Location = new System.Drawing.Point(11, 45);
            this.txtBarCode.Name = "txtBarCode";
            this.txtBarCode.Size = new System.Drawing.Size(126, 20);
            this.txtBarCode.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Código de barra:";
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(388, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código de barra";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(124, 373);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(109, 18);
            this.label8.TabIndex = 31;
            this.label8.Text = "F. vencimiento:";
            // 
            // txtMaximumQuantity
            // 
            this.txtMaximumQuantity.Location = new System.Drawing.Point(236, 336);
            this.txtMaximumQuantity.Name = "txtMaximumQuantity";
            this.txtMaximumQuantity.Size = new System.Drawing.Size(166, 20);
            this.txtMaximumQuantity.TabIndex = 27;
            // 
            // txtMinimumQuantity
            // 
            this.txtMinimumQuantity.Location = new System.Drawing.Point(16, 336);
            this.txtMinimumQuantity.Name = "txtMinimumQuantity";
            this.txtMinimumQuantity.Size = new System.Drawing.Size(166, 20);
            this.txtMinimumQuantity.TabIndex = 25;
            // 
            // txtAmountPrint
            // 
            this.txtAmountPrint.Location = new System.Drawing.Point(166, 117);
            this.txtAmountPrint.Name = "txtAmountPrint";
            this.txtAmountPrint.Size = new System.Drawing.Size(220, 20);
            this.txtAmountPrint.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(19, 271);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(132, 18);
            this.label4.TabIndex = 24;
            this.label4.Text = "Precio de compra:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(19, 222);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 18);
            this.label3.TabIndex = 22;
            this.label3.Text = "Producto:";
            // 
            // panelBarCode
            // 
            this.panelBarCode.BackColor = System.Drawing.SystemColors.Control;
            this.panelBarCode.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panelBarCode.Controls.Add(this.txtAmountPrint);
            this.panelBarCode.Controls.Add(this.label18);
            this.panelBarCode.Controls.Add(this.buttonPrintBarCode);
            this.panelBarCode.Controls.Add(this.buttonGenerateBarCode);
            this.panelBarCode.Controls.Add(this.pictureBoxBarCode);
            this.panelBarCode.Controls.Add(this.txtBarCode);
            this.panelBarCode.Controls.Add(this.label2);
            this.panelBarCode.Controls.Add(this.label1);
            this.panelBarCode.Location = new System.Drawing.Point(10, 31);
            this.panelBarCode.Name = "panelBarCode";
            this.panelBarCode.Size = new System.Drawing.Size(392, 188);
            this.panelBarCode.TabIndex = 20;
            // 
            // buttonPrintBarCode
            // 
            this.buttonPrintBarCode.BackColor = System.Drawing.SystemColors.Control;
            this.buttonPrintBarCode.FlatAppearance.BorderColor = System.Drawing.SystemColors.ActiveCaption;
            this.buttonPrintBarCode.FlatAppearance.BorderSize = 0;
            this.buttonPrintBarCode.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonPrintBarCode.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonPrintBarCode.Image = global::PresentationLayer.Properties.Resources.icon_print;
            this.buttonPrintBarCode.Location = new System.Drawing.Point(166, 148);
            this.buttonPrintBarCode.Name = "buttonPrintBarCode";
            this.buttonPrintBarCode.Size = new System.Drawing.Size(220, 34);
            this.buttonPrintBarCode.TabIndex = 2;
            this.buttonPrintBarCode.Text = "Imprimir";
            this.buttonPrintBarCode.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.buttonPrintBarCode.UseVisualStyleBackColor = false;
            this.buttonPrintBarCode.Click += new System.EventHandler(this.buttonPrintBarCode_Click);
            // 
            // buttonGenerateBarCode
            // 
            this.buttonGenerateBarCode.BackColor = System.Drawing.SystemColors.Control;
            this.buttonGenerateBarCode.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.buttonGenerateBarCode.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGenerateBarCode.Image = global::PresentationLayer.Properties.Resources.icon_barcode;
            this.buttonGenerateBarCode.Location = new System.Drawing.Point(12, 74);
            this.buttonGenerateBarCode.Name = "buttonGenerateBarCode";
            this.buttonGenerateBarCode.Size = new System.Drawing.Size(127, 34);
            this.buttonGenerateBarCode.TabIndex = 1;
            this.buttonGenerateBarCode.Text = "Generar";
            this.buttonGenerateBarCode.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.buttonGenerateBarCode.UseVisualStyleBackColor = false;
            this.buttonGenerateBarCode.Click += new System.EventHandler(this.buttonGenerateBarCode_Click);
            // 
            // pictureBoxBarCode
            // 
            this.pictureBoxBarCode.Image = global::PresentationLayer.Properties.Resources.barcode_image;
            this.pictureBoxBarCode.Location = new System.Drawing.Point(183, 25);
            this.pictureBoxBarCode.Name = "pictureBoxBarCode";
            this.pictureBoxBarCode.Size = new System.Drawing.Size(189, 68);
            this.pictureBoxBarCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxBarCode.TabIndex = 2;
            this.pictureBoxBarCode.TabStop = false;
            // 
            // label23
            // 
            this.label23.Dock = System.Windows.Forms.DockStyle.Top;
            this.label23.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(0, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(872, 31);
            this.label23.TabIndex = 39;
            this.label23.Text = "Productos";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBoxProduct
            // 
            this.pictureBoxProduct.Image = global::PresentationLayer.Properties.Resources.image_empty;
            this.pictureBoxProduct.Location = new System.Drawing.Point(707, 31);
            this.pictureBoxProduct.Name = "pictureBoxProduct";
            this.pictureBoxProduct.Size = new System.Drawing.Size(156, 121);
            this.pictureBoxProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxProduct.TabIndex = 35;
            this.pictureBoxProduct.TabStop = false;
            this.pictureBoxProduct.Click += new System.EventHandler(this.pictureBoxProduct_Click);
            this.pictureBoxProduct.DragDrop += new System.Windows.Forms.DragEventHandler(this.pictureBoxProduct_DragDrop);
            this.pictureBoxProduct.DragEnter += new System.Windows.Forms.DragEventHandler(this.pictureBoxProduct_DragEnter);
            // 
            // buttonUploadImage
            // 
            this.buttonUploadImage.FlatAppearance.BorderSize = 0;
            this.buttonUploadImage.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonUploadImage.Image = global::PresentationLayer.Properties.Resources.upload_image;
            this.buttonUploadImage.Location = new System.Drawing.Point(707, 158);
            this.buttonUploadImage.Name = "buttonUploadImage";
            this.buttonUploadImage.Size = new System.Drawing.Size(156, 32);
            this.buttonUploadImage.TabIndex = 36;
            this.buttonUploadImage.Text = "Subir imagen";
            this.buttonUploadImage.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.buttonUploadImage.UseVisualStyleBackColor = true;
            this.buttonUploadImage.Click += new System.EventHandler(this.buttonUploadImage_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::PresentationLayer.Properties.Resources.save;
            this.btnSave.Location = new System.Drawing.Point(348, 462);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(194, 40);
            this.btnSave.TabIndex = 38;
            this.btnSave.Text = "Guardar";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Top;
            this.label9.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(0, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(279, 22);
            this.label9.TabIndex = 1;
            this.label9.Text = "Utilidad y precios";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(15, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 18);
            this.label10.TabIndex = 9;
            this.label10.Text = "Utilidad 1";
            // 
            // txtUtility1
            // 
            this.txtUtility1.Location = new System.Drawing.Point(14, 51);
            this.txtUtility1.Name = "txtUtility1";
            this.txtUtility1.Size = new System.Drawing.Size(112, 20);
            this.txtUtility1.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(159, 31);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(63, 18);
            this.label11.TabIndex = 11;
            this.label11.Text = "Precio 1";
            // 
            // txtPrice1
            // 
            this.txtPrice1.Location = new System.Drawing.Point(158, 51);
            this.txtPrice1.Name = "txtPrice1";
            this.txtPrice1.Size = new System.Drawing.Size(112, 20);
            this.txtPrice1.TabIndex = 10;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(15, 75);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(73, 18);
            this.label13.TabIndex = 13;
            this.label13.Text = "Utilidad 2";
            // 
            // txtUtility2
            // 
            this.txtUtility2.Location = new System.Drawing.Point(14, 95);
            this.txtUtility2.Name = "txtUtility2";
            this.txtUtility2.Size = new System.Drawing.Size(112, 20);
            this.txtUtility2.TabIndex = 12;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(159, 75);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(63, 18);
            this.label12.TabIndex = 15;
            this.label12.Text = "Precio 2";
            // 
            // txtPrice2
            // 
            this.txtPrice2.Location = new System.Drawing.Point(158, 95);
            this.txtPrice2.Name = "txtPrice2";
            this.txtPrice2.Size = new System.Drawing.Size(112, 20);
            this.txtPrice2.TabIndex = 14;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(15, 119);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(73, 18);
            this.label15.TabIndex = 17;
            this.label15.Text = "Utilidad 3";
            // 
            // txtUtility3
            // 
            this.txtUtility3.Location = new System.Drawing.Point(14, 139);
            this.txtUtility3.Name = "txtUtility3";
            this.txtUtility3.Size = new System.Drawing.Size(112, 20);
            this.txtUtility3.TabIndex = 16;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(159, 119);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(63, 18);
            this.label14.TabIndex = 19;
            this.label14.Text = "Precio 3";
            // 
            // txtPrice3
            // 
            this.txtPrice3.Location = new System.Drawing.Point(158, 139);
            this.txtPrice3.Name = "txtPrice3";
            this.txtPrice3.Size = new System.Drawing.Size(112, 20);
            this.txtPrice3.TabIndex = 18;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(15, 160);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(73, 18);
            this.label17.TabIndex = 21;
            this.label17.Text = "Utilidad 4";
            // 
            // txtUtility4
            // 
            this.txtUtility4.Location = new System.Drawing.Point(14, 180);
            this.txtUtility4.Name = "txtUtility4";
            this.txtUtility4.Size = new System.Drawing.Size(112, 20);
            this.txtUtility4.TabIndex = 20;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(159, 160);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(63, 18);
            this.label16.TabIndex = 23;
            this.label16.Text = "Precio 4";
            // 
            // txtPrice4
            // 
            this.txtPrice4.Location = new System.Drawing.Point(158, 180);
            this.txtPrice4.Name = "txtPrice4";
            this.txtPrice4.Size = new System.Drawing.Size(112, 20);
            this.txtPrice4.TabIndex = 22;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.txtPrice4);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.txtUtility4);
            this.panel1.Controls.Add(this.label17);
            this.panel1.Controls.Add(this.txtPrice3);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.txtUtility3);
            this.panel1.Controls.Add(this.label15);
            this.panel1.Controls.Add(this.txtPrice2);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.txtUtility2);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.txtPrice1);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.txtUtility1);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Location = new System.Drawing.Point(408, 31);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(283, 216);
            this.panel1.TabIndex = 34;
            // 
            // FormNewProduct
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(872, 524);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.dateTimePickerDueDate);
            this.Controls.Add(this.checkBoxExpire);
            this.Controls.Add(this.pictureBoxProduct);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.label24);
            this.Controls.Add(this.checkBoxInventory);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonUploadImage);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.comboBoxState);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtPurcharsePrice);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtMaximumQuantity);
            this.Controls.Add(this.txtMinimumQuantity);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panelBarCode);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormNewProduct";
            this.Text = "Products";
            this.Load += new System.EventHandler(this.FormNewProduct_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panelBarCode.ResumeLayout(false);
            this.panelBarCode.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBarCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProduct)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dateTimePickerDueDate;
        private System.Windows.Forms.Button buttonGenerateBarCode;
        private System.Windows.Forms.CheckBox checkBoxExpire;
        private System.Windows.Forms.CheckBox checkBoxInventory;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.PictureBox pictureBoxProduct;
        private System.Windows.Forms.Button buttonUploadImage;
        private System.Windows.Forms.Button buttonPrintBarCode;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox comboBoxState;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtPurcharsePrice;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtBarCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtMaximumQuantity;
        private System.Windows.Forms.TextBox txtMinimumQuantity;
        private System.Windows.Forms.TextBox txtAmountPrint;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.PictureBox pictureBoxBarCode;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panelBarCode;
        private System.Windows.Forms.Label label23;
        private ControlsUsers.SearchableComboBox cmbBrand;
        private ControlsUsers.SearchableComboBox cmbCategory;
        private ControlsUsers.SearchableComboBox cmbStore;
        private ControlsUsers.SearchableComboBox cmbUniOfMeasurement;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtUtility1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtPrice1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtUtility2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtPrice2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtUtility3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtPrice3;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtUtility4;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtPrice4;
        private System.Windows.Forms.Panel panel1;
    }
}