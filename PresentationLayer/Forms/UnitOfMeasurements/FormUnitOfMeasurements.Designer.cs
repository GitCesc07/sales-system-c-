namespace PresentationLayer.Forms.UnitOfMeasurements
{
    partial class FormUnitOfMeasurements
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUnitOfMeasurements));
            this.dataGridViewUnitOfMeasurements = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NameUnitOfMeasurements = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Abbreviation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreationAt = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnNewUnitOfMeasurements = new System.Windows.Forms.Button();
            this.panelSubHeader = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panelContainer = new System.Windows.Forms.Panel();
            this.panelFooter = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUnitOfMeasurements)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelSubHeader.SuspendLayout();
            this.panelContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewUnitOfMeasurements
            // 
            this.dataGridViewUnitOfMeasurements.AllowUserToAddRows = false;
            this.dataGridViewUnitOfMeasurements.AllowUserToDeleteRows = false;
            this.dataGridViewUnitOfMeasurements.AllowUserToOrderColumns = true;
            this.dataGridViewUnitOfMeasurements.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUnitOfMeasurements.BackgroundColor = System.Drawing.Color.Azure;
            this.dataGridViewUnitOfMeasurements.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.dataGridViewUnitOfMeasurements.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(202)))), ((int)(((byte)(230)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft PhagsPa", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.Padding = new System.Windows.Forms.Padding(4);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewUnitOfMeasurements.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewUnitOfMeasurements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUnitOfMeasurements.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.NameUnitOfMeasurements,
            this.Abbreviation,
            this.CreationAt});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft PhagsPa", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewUnitOfMeasurements.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridViewUnitOfMeasurements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewUnitOfMeasurements.EnableHeadersVisualStyles = false;
            this.dataGridViewUnitOfMeasurements.GridColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridViewUnitOfMeasurements.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewUnitOfMeasurements.Name = "dataGridViewUnitOfMeasurements";
            this.dataGridViewUnitOfMeasurements.Size = new System.Drawing.Size(1264, 583);
            this.dataGridViewUnitOfMeasurements.TabIndex = 0;
            this.dataGridViewUnitOfMeasurements.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBrands_CellContentClick);
            this.dataGridViewUnitOfMeasurements.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewUnitOfMeasurements_CellDoubleClick);
            // 
            // Id
            // 
            this.Id.HeaderText = "Id";
            this.Id.Name = "Id";
            // 
            // NameUnitOfMeasurements
            // 
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft PhagsPa", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.NameUnitOfMeasurements.DefaultCellStyle = dataGridViewCellStyle2;
            this.NameUnitOfMeasurements.HeaderText = "Unidad de medida";
            this.NameUnitOfMeasurements.Name = "NameUnitOfMeasurements";
            // 
            // Abbreviation
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft PhagsPa", 9F);
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.Abbreviation.DefaultCellStyle = dataGridViewCellStyle3;
            this.Abbreviation.HeaderText = "Abreviatura";
            this.Abbreviation.Name = "Abbreviation";
            // 
            // CreationAt
            // 
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft PhagsPa", 9F);
            this.CreationAt.DefaultCellStyle = dataGridViewCellStyle4;
            this.CreationAt.HeaderText = "F. Creación";
            this.CreationAt.Name = "CreationAt";
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.btnNewUnitOfMeasurements);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1264, 36);
            this.panelHeader.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(373, 18);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gestiona las unidad de medidas";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnNewUnitOfMeasurements
            // 
            this.btnNewUnitOfMeasurements.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewUnitOfMeasurements.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(202)))), ((int)(((byte)(230)))));
            this.btnNewUnitOfMeasurements.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewUnitOfMeasurements.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(202)))), ((int)(((byte)(230)))));
            this.btnNewUnitOfMeasurements.FlatAppearance.BorderSize = 0;
            this.btnNewUnitOfMeasurements.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewUnitOfMeasurements.Font = new System.Drawing.Font("Microsoft PhagsPa", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewUnitOfMeasurements.ForeColor = System.Drawing.Color.Black;
            this.btnNewUnitOfMeasurements.Image = global::PresentationLayer.Properties.Resources.icon_plus;
            this.btnNewUnitOfMeasurements.Location = new System.Drawing.Point(1037, 1);
            this.btnNewUnitOfMeasurements.Name = "btnNewUnitOfMeasurements";
            this.btnNewUnitOfMeasurements.Size = new System.Drawing.Size(226, 33);
            this.btnNewUnitOfMeasurements.TabIndex = 1;
            this.btnNewUnitOfMeasurements.Text = "&Nueva unidad de medida";
            this.btnNewUnitOfMeasurements.TextImageRelation = System.Windows.Forms.TextImageRelation.TextBeforeImage;
            this.btnNewUnitOfMeasurements.UseVisualStyleBackColor = false;
            this.btnNewUnitOfMeasurements.Click += new System.EventHandler(this.btnNewBrand_Click);
            // 
            // panelSubHeader
            // 
            this.panelSubHeader.Controls.Add(this.label2);
            this.panelSubHeader.Controls.Add(this.textBox1);
            this.panelSubHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSubHeader.Location = new System.Drawing.Point(0, 36);
            this.panelSubHeader.Name = "panelSubHeader";
            this.panelSubHeader.Size = new System.Drawing.Size(1264, 30);
            this.panelSubHeader.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(9, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Buscar por:";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(107, 3);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(248, 23);
            this.textBox1.TabIndex = 1;
            // 
            // panelContainer
            // 
            this.panelContainer.Controls.Add(this.dataGridViewUnitOfMeasurements);
            this.panelContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContainer.Location = new System.Drawing.Point(0, 66);
            this.panelContainer.Name = "panelContainer";
            this.panelContainer.Size = new System.Drawing.Size(1264, 583);
            this.panelContainer.TabIndex = 11;
            // 
            // panelFooter
            // 
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 649);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1264, 32);
            this.panelFooter.TabIndex = 10;
            // 
            // FormUnitOfMeasurements
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panelContainer);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelSubHeader);
            this.Controls.Add(this.panelHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormUnitOfMeasurements";
            this.Load += new System.EventHandler(this.FormUnitOfMeasurements_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormUnitOfMeasurements_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUnitOfMeasurements)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelSubHeader.ResumeLayout(false);
            this.panelSubHeader.PerformLayout();
            this.panelContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewUnitOfMeasurements;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnNewUnitOfMeasurements;
        private System.Windows.Forms.Panel panelSubHeader;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panelContainer;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn NameUnitOfMeasurements;
        private System.Windows.Forms.DataGridViewTextBoxColumn Abbreviation;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreationAt;
    }
}