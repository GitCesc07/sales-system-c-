using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Controls.Class;
using PresentationLayer.Forms.Brands;
using PresentationLayer.Forms.Categories;
using PresentationLayer.Forms.Store;
using PresentationLayer.Forms.UnitOfMeasurements;
using PresentationLayer.Reports;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ZXing;
using ZXing.Common;

namespace PresentationLayer.Forms.Products
{
    public partial class FormNewProduct : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        public static EProducts DataProducts;
        EBrands brand = new EBrands()
        {
            Id = 0,
            Name = "",
            State = false
        };
        ECategories category = new ECategories()
        {
            Id = 0,
            Name = "",
            State = false
        };

        EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
        {
            Id = 0,
            Name = "",
            Abbreviation = ""
        };

        EStore store = new EStore()
        {
            Id = 0,
            Name = "",
            State = false
        };
        string code = "", imagePath = "", fileName = "";

        public FormNewProduct(EPermissions Users, EProducts Product)
        {
            CurrentUser = Users;
            DataProducts = Product;
            InitializeComponent();

            Rounded.PropertiesButton(btnSave, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnSave, 10);
            Rounded.PropertiesButton(buttonPrintBarCode, 0, false, 150, 197, 176, Color.Black);
            Rounded.SetRounded(buttonPrintBarCode, 10);
            Rounded.PropertiesButton(buttonGenerateBarCode, 0, false, 150, 197, 176, Color.Black);
            Rounded.SetRounded(buttonGenerateBarCode, 10);
        }

        #region Functions and validations
        private void FnExpiresproduct(bool v)
        {
            dateTimePickerDueDate.Enabled = v;
        }
        private void FnInventoryproduct(bool v)
        {
            txtStock.Enabled = v;
        }
        #region Validation input
        private bool FnValidateFields()
        {
            bool value = true;
            foreach (var item in ClassRepeat.ListInputs.AsEnumerable().Reverse())
            {
                if (item.Values == "" || item.Values.Length == 0)
                {
                    value = false;
                    CustomMessageBox.Show("El campo: " + item.Name + " es requerido", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                    item.Fields.Focus();

                }
            }

            return value;
        }
        #endregion
        #endregion
        #region LoadData
        private void FnLoadBrands()
        {
            List<EBrands> ListBrands = new BBrands().ListBrands();

            if (ListBrands.Count > 0)
            {
                cmbBrand.DataSource = ListBrands;
                cmbBrand.DisplayMember = "Name";
                cmbBrand.ValueMember = "Id";
            }

        }

        private void FnLoadCategories()
        {
            List<ECategories> ListCategories = new BCategories().ListCategories();

            if (ListCategories.Count > 0)
            {
                cmbCategory.DataSource = ListCategories;
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
            }

        }
        private void FnLoadStore()
        {
            List<EStore> ListStore = new BStore().ListStore();

            if (ListStore.Count > 0)
            {
                cmbStore.DataSource = ListStore;
                cmbStore.DisplayMember = "Name";
                cmbStore.ValueMember = "Id";
            }

        }
        private void FnLoadUnitOfMeasurements()
        {
            List<EUnitOfMeasurement> ListUnitOfMeasurements = new BUnitOfmeasurements().ListUnitOfMeasurements();

            if (ListUnitOfMeasurements.Count > 0)
            {
                cmbUniOfMeasurement.DataSource = ListUnitOfMeasurements;
                cmbUniOfMeasurement.DisplayMember = "Name";
                cmbUniOfMeasurement.ValueMember = "Id";
            }

        }
        #endregion

        private void buttonGenerateBarCode_Click(object sender, EventArgs e)
        {
            code = txtBarCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(code))
            {
                CustomMessageBox.Show("Ingrese el código de barra del producto", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var writer = new BarcodeWriter
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Width = 400,
                    Height = 150,
                    Margin = 10
                }
            };

            try
            {
                Bitmap barcode = writer.Write(code);
                pictureBoxBarCode.Image?.Dispose();
                pictureBoxBarCode.Image = barcode;
                pictureBoxBarCode.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception)
            {
                CustomMessageBox.Show("Error al crear el código de barra", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonPrintBarCode_Click(object sender, EventArgs e)
        {
            if (txtBarCode.Text == "")
            {
                CustomMessageBox.Show("EL valor del código de barra no debe de estar vacio.", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBarCode.Focus();
                return;
            }

            if (txtAmountPrint.Text == "" || Convert.ToInt32(txtAmountPrint.Text) <= 0)
            {
                CustomMessageBox.Show("La cantidad no debe de ser menor o igual a 0.", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmountPrint.Focus();
                return;
            }

            //string code = txtBarCode.Text.Trim().Substring(0, 12);
            string code = txtBarCode.Text.Trim();
            int quantity = Convert.ToInt32(txtAmountPrint.Text);

            using (var frm = new FormPreviewReports(code, quantity))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {

                }
            }
        }

        private void FormNewProduct_Load(object sender, EventArgs e)
        {
            // Number
            ValidationsTextBox.OnlyNumbers(txtAmountPrint);
            ValidationsTextBox.OnlyNumbers(txtMinimumQuantity);
            ValidationsTextBox.OnlyNumbers(txtMaximumQuantity);
            ValidationsTextBox.OnlyNumbers(txtStock);

            // Decimals
            ValidationsTextBox.OnlyDecimal(txtPurcharsePrice);
            ValidationsTextBox.OnlyDecimal(txtUtility1);
            ValidationsTextBox.OnlyDecimal(txtPrice1);
            ValidationsTextBox.OnlyDecimal(txtUtility2);
            ValidationsTextBox.OnlyDecimal(txtPrice2);
            ValidationsTextBox.OnlyDecimal(txtUtility3);
            ValidationsTextBox.OnlyDecimal(txtPrice3);
            ValidationsTextBox.OnlyDecimal(txtUtility4);
            ValidationsTextBox.OnlyDecimal(txtPrice4);


            // Utility
            ClassProducts.FnConfigCalculate(txtUtility1, txtPrice1, txtPurcharsePrice);
            ClassProducts.FnConfigCalculate(txtUtility2, txtPrice2, txtPurcharsePrice);
            ClassProducts.FnConfigCalculate(txtUtility3, txtPrice3, txtPurcharsePrice);
            ClassProducts.FnConfigCalculate(txtUtility4, txtPrice4, txtPurcharsePrice);

            dateTimePickerDueDate.MinDate = DateTime.Today;
            dateTimePickerDueDate.Value = DateTime.Today;


            FnExpiresproduct(false);
            FnInventoryproduct(false);

            pictureBoxProduct.AllowDrop = true;

            FnLoadBrands();
            FnLoadCategories();
            FnLoadStore();
            FnLoadUnitOfMeasurements();


            cmbBrand.AddNewRequested += CmbBrand_AddNewRequested;
            cmbCategory.AddNewRequested += CmbCategory_AddNewRequested;
            cmbUniOfMeasurement.AddNewRequested += CmbUniOfMeasurement_AddNewRequested;
            cmbStore.AddNewRequested += CmbStore_AddNewRequested;
        }

        private void CmbStore_AddNewRequested(object sender, EventArgs e)
        {
            using (var frm = new FormNewStore(CurrentUser, store))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadStore();
                }
            }
        }

        private void CmbUniOfMeasurement_AddNewRequested(object sender, EventArgs e)
        {
            using (var frm = new FormNewUnitOfMeasurements(CurrentUser, unitOfMeasurement))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadUnitOfMeasurements();
                }
            }
        }

        private void CmbCategory_AddNewRequested(object sender, EventArgs e)
        {
            using (var frm = new FormNewCategory(CurrentUser, category))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadCategories();
                }
            }
        }

        private void CmbBrand_AddNewRequested(object sender, EventArgs e)
        {
            using (var frm = new FormNewBrand(CurrentUser, brand))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadBrands();
                }
            }
        }

        private void checkBoxExpire_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxExpire.Checked == true)
            {
                FnExpiresproduct(true);
            }
            else
            {
                FnExpiresproduct(false);
            }
        }

        private void checkBoxInvenyory_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxInventory.Checked == true)
            {
                FnInventoryproduct(true);
            }
            else
            {
                FnInventoryproduct(false);
            }
        }

        private void pictureBoxProduct_Click(object sender, EventArgs e)
        {
            fileName = ImageManager.FnOpenImage(pictureBoxProduct);
        }

        private void pictureBoxProduct_DragDrop(object sender, DragEventArgs e)
        {
            fileName = ImageManager.FnDragDropPictureBox(sender, e, pictureBoxProduct);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(DataProducts.Name == "")
            {
                string Message = "";

                ClassRepeat.AddOption(1, txtBarCode, "Código de barra", txtBarCode.Text);
                ClassRepeat.AddOption(2, txtName, "Nombre", txtName.Text);
                ClassRepeat.AddOption(3, txtPurcharsePrice, "Precio de compra", txtPurcharsePrice.Text);
                ClassRepeat.AddOption(4, txtMinimumQuantity, "Cantidad minima", txtMinimumQuantity.Text);
                ClassRepeat.AddOption(5, txtMaximumQuantity, "Cantidad maxima", txtMaximumQuantity.Text);
                ClassRepeat.AddOption(6, txtUtility1, "Utilidad 1", txtUtility1.Text);
                ClassRepeat.AddOption(7, txtPrice1, "Precio 1", txtPrice1.Text);
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }
            }
        }

        private void pictureBoxProduct_DragEnter(object sender, DragEventArgs e)
        {
            ImageManager.FnCopyPictureBox(sender, e);
        }

        private void buttonUploadImage_Click(object sender, EventArgs e)
        {
            if (fileName != "")
            {
                imagePath = ImageManager.SaveImage(
                    fileName,
                    "Products"
                );

                pictureBoxProduct.Image = Image.FromFile(fileName);
            }
            else
            {
                CustomMessageBox.Show("Debes seleccionar una image", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
