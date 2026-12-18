using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Controls.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Forms.Users
{
    public partial class FormNewUser : System.Windows.Forms.Form
    {
        List<EPermissions> ListPermissions;
        public static EPermissions CurrentUser;
        public static EUsers DataUser;
        int IdPermissions = 0;
        public FormNewUser(EPermissions Users, EUsers User)
        {
            CurrentUser = Users;
            DataUser = User;
            InitializeComponent();

            Rounded.PropertiesButton(btnSave, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnSave, 10);
        }

        #region Load Data database
        private void FnLoadPermissions(int Id)
        {
            ListPermissions = new BPermissions().ListPermissions(Id);

            foreach (var item in ListPermissions)
            {
                checkBoxCompany.Checked = item.CompanyView;
                checkBoxCreateCompany.Checked = item.CompanyCreate;
                checkBoxEditCompany.Checked = item.CompanyUpdate;
                checkBoxUsers.Checked = item.UsersView;
                checkBoxCreateUser.Checked = item.UsersCreate;
                checkBoxEditUser.Checked = item.UsersUpdate;
                checkBoxDeleteUser.Checked = item.UsersDelete;
                checkBoxBrands.Checked = item.BrandsView;
                checkBoxCreateBrand.Checked = item.BrandsCreate;
                checkBoxEditBrand.Checked = item.BrandsUpdate;
                checkBoxDeleteBrand.Checked = item.BrandsDelete;
                checkBoxCategories.Checked = item.CategoriesView;
                checkBoxCreateCategory.Checked = item.CategoriesCreate;
                checkBoxEditCategory.Checked = item.CategoriesUpdate;
                checkBoxDeleteCategory.Checked = item.CategoriesDelete;
                checkBoxStore.Checked = item.StoreView;
                checkBoxCreateStore.Checked = item.StoreCreate;
                checkBoxEditStore.Checked = item.StoreUpdate;
                checkBoxDeleteStore.Checked = item.StoreDelete;
                checkBoxUnitOfMeasurements.Checked = item.UnitOfMeasurementView;
                checkBoxCreateUnitOfMeasurement.Checked = item.UnitOfMeasurementCreate;
                checkBoxEditUnitOfMeasurement.Checked = item.UnitOfMeasurementUpdate;
                checkBoxDeleteUnitOfMeasurement.Checked = item.UnitOfMeasurementDelete;
                checkBoxMethodPayments.Checked = item.MethodPaymentView;
                checkBoxCreateMethodPayment.Checked = item.MethodPaymentCreate;
                checkBoxEditMethodPayment.Checked = item.MethodPaymentUpdate;
                checkBoxDeleteMethodPayment.Checked = item.MethodPaymentDelete;
                checkBoxDollarExchangeRate.Checked = item.DollarExchangeRateView;
                checkBoxCreateDollarExchangeRate.Checked = item.DollarExchangeRateCreate;
                checkBoxEditDollarExchangeRate.Checked = item.DollarExchangeRateUpdate;
                checkBoxDeleteDollarExchangeRate.Checked = item.DollarExchangeRateDelete;
                checkBoxProducts.Checked = item.ProductsView;
                checkBoxCreateProducts.Checked = item.ProductsCreate;
                checkBoxEditProducts.Checked = item.ProductsUpdate;
                checkBoxDeleteProducts.Checked = item.ProductsDelete;
                checkBoxSuppliers.Checked = item.SuppliersView;
                checkBoxCreateSupplier.Checked = item.SuppliersCreate;
                checkBoxEditSupplier.Checked = item.SuppliersUpdate;
                checkBoxDeleteSupplier.Checked = item.SuppliersDelete;
                checkBoxReportSupplier.Checked = item.SuppliersReport;
                checkBoxCustomers.Checked = item.CustomersView;
                checkBoxCreateCustomer.Checked = item.CustomersCreate;
                checkBoxEditCustomer.Checked = item.CustomersUpdate;
                checkBoxDeleteCustomer.Checked = item.CustomersDelete;
                checkBoxReportCustomer.Checked = item.CustomersReport;
                checkBoxBuys.Checked = item.BuysView;
                checkBoxCreateBuy.Checked = item.BuysCreate;
                checkBoxEditBuy.Checked = item.BuysUpdate;
                checkBoxDeleteBuy.Checked = item.BuysDelete;
                checkBoxReportBuy.Checked = item.BuysReport;
                checkBoxSales.Checked = item.SalesView;
                checkBoxCreateSale.Checked = item.SalesCreate;
                checkBoxEditSale.Checked = item.SalesUpdate;
                checkBoxDeleteSale.Checked = item.SalesDelete;
                checkBoxReportSale.Checked = item.SalesReport;
                checkBoxInventories.Checked = item.InventoryView;
                checkBoxCreateInventory.Checked = item.InventoryCreate;
                checkBoxEditInventory.Checked = item.InventoryUpdate;
                checkBoxDeleteInventory.Checked = item.InventoryDelete;
                checkBoxReportInventory.Checked = item.InventoryReport;
                checkBoxKardex.Checked = item.KardexView;
                checkBoxReportKardex.Checked = item.KardexReport;
                checkBoxSuppliersBalance.Checked = item.BalanceSuppliersView;
                checkBoxCreateSuppliersBalance.Checked = item.BalanceSuppliersCreate;
                checkBoxEditSuppliersBalance.Checked = item.BalanceSuppliersUpdate;
                checkBoxDeleteSuppliersBalance.Checked = item.BalanceSuppliersDelete;
                checkBoxReportSuppliersBalance.Checked = item.BalanceSuppliersReport;
                checkBoxCustomersBalance.Checked = item.BalanceCustomersView;
                checkBoxCreateCustomersBalance.Checked = item.BalanceCustomersCreate;
                checkBoxEditCustomersBalance.Checked = item.BalanceCustomersUpdate;
                checkBoxDeleteCustomersBalance.Checked = item.BalanceCustomersDelete;
                checkBoxReportCustomersBalance.Checked = item.BalanceCustomersReport;
                checkBoxCashRegister.Checked = item.CashRegisterOpen;
                checkBoxOpenCashRegister.Checked = item.CashRegisterOpen;
                checkBoxCloseCashRegister.Checked = item.CashRegisterClose;                
                IdPermissions = item.Id;
            }
        }
        #endregion

        #region Values checkbox
        private void FnCheckedUsers(bool v)
        {
            checkBoxCreateUser.Checked = v;
            checkBoxEditUser.Checked = v;
            checkBoxDeleteUser.Checked = v;
        }
        private void FnCheckedBrands(bool v)
        {
            checkBoxCreateBrand.Checked = v;
            checkBoxEditBrand.Checked = v;
            checkBoxDeleteBrand.Checked = v;
        }
        private void FnCheckedCategories(bool v)
        {
            checkBoxCreateCategory.Checked = v;
            checkBoxEditCategory.Checked = v;
            checkBoxDeleteCategory.Checked = v;
        }
        private void FnCheckedStore(bool v)
        {
            checkBoxCreateStore.Checked = v;
            checkBoxEditStore.Checked = v;
            checkBoxDeleteStore.Checked = v;
        }
        private void FnCheckedUnitOfMeasurements(bool v)
        {
            checkBoxCreateUnitOfMeasurement.Checked = v;
            checkBoxEditUnitOfMeasurement.Checked = v;
            checkBoxDeleteUnitOfMeasurement.Checked = v;
        }
        private void FnCheckedMethodPayments(bool v)
        {
            checkBoxCreateMethodPayment.Checked = v;
            checkBoxEditMethodPayment.Checked = v;
            checkBoxDeleteMethodPayment.Checked = v;
        }
        private void FnCheckedDollarExchangeRate(bool v)
        {
            checkBoxCreateDollarExchangeRate.Checked = v;
            checkBoxEditDollarExchangeRate.Checked = v;
            checkBoxDeleteDollarExchangeRate.Checked = v;
        }
        private void FnCheckedProducts(bool v)
        {
            checkBoxCreateProducts.Checked = v;
            checkBoxEditProducts.Checked = v;
            checkBoxDeleteProducts.Checked = v;
        }
        private void FnCheckedSuppliers(bool v)
        {
            checkBoxCreateSupplier.Checked = v;
            checkBoxEditSupplier.Checked = v;
            checkBoxDeleteSupplier.Checked = v;
            checkBoxReportSupplier.Checked = v;
        }
        private void FnCheckedCustomers(bool v)
        {
            checkBoxCreateCustomer.Checked = v;
            checkBoxEditCustomer.Checked = v;
            checkBoxDeleteCustomer.Checked = v;
            checkBoxReportCustomer.Checked = v;
        }
        private void FnCheckedBuys(bool v)
        {
            checkBoxCreateBuy.Checked = v;
            checkBoxEditBuy.Checked = v;
            checkBoxDeleteBuy.Checked = v;
            checkBoxReportBuy.Checked = v;
        }
        private void FnCheckedSales(bool v)
        {
            checkBoxCreateSale.Checked = v;
            checkBoxEditSale.Checked = v;
            checkBoxDeleteSale.Checked = v;
            checkBoxReportSale.Checked = v;
        }
        private void FnCheckedInventories(bool v)
        {
            checkBoxCreateInventory.Checked = v;
            checkBoxEditInventory.Checked = v;
            checkBoxDeleteInventory.Checked = v;
            checkBoxReportInventory.Checked = v;
        }
        private void FnCheckedKardex(bool v)
        {
            checkBoxReportKardex.Checked = v;
        }
        private void FnCheckedSuppliersBalance(bool v)
        {
            checkBoxCreateSuppliersBalance.Checked = v;
            checkBoxEditSuppliersBalance.Checked = v;
            checkBoxDeleteSuppliersBalance.Checked = v;
            checkBoxReportSuppliersBalance.Checked = v;
        }
        private void FnCheckedCustomersBalance(bool v)
        {
            checkBoxCreateCustomersBalance.Checked = v;
            checkBoxEditCustomersBalance.Checked = v;
            checkBoxDeleteCustomersBalance.Checked = v;
            checkBoxReportCustomersBalance.Checked = v;
        }
        private void FnCheckedCashRegister(bool v)
        {
            checkBoxOpenCashRegister.Checked = v;
            checkBoxCloseCashRegister.Checked = v;
        }
        private void FnCheckedCompany(bool v)
        {
            checkBoxCreateCompany.Checked = v;
            checkBoxEditCompany.Checked = v;
        }
        #endregion
        #region Validations input save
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
        private bool FnValidateFieldsMaskedtextBox()
        {
            bool value = true;
            foreach (var item in ClassRepeat.ListInputsMaskTextBox)
            {
                if (item.Values == "   -      -")
                {
                    value = false;
                    CustomMessageBox.Show("El campo: " + item.Name + " es requerido", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                    item.FieldsMasktextBox.Focus();
                }
            }

            return value;
        }
        private bool FnReturnCheckboxState()
        {
            bool value = true;
            foreach (var item in ClassRepeat.ListCheckBox)
            {
                if (item.FieldsCheckbox.Checked != true)
                {
                    value = false;
                }
            }

            return value;
        }
        #endregion
        #region Functions
        private void FuntionsVsiblePanelCheckbox(CheckBox checkBoxView, FlowLayoutPanel flowLayoutPanelChild)
        {
            if (checkBoxView.Checked == true)
            {
                flowLayoutPanelChild.Visible = true;
            }
            else
            {
                flowLayoutPanelChild.Visible = false;
            }
        }

        private void FnCloseForm()
        {
            this.DialogResult = DialogResult.OK;
        }

        private void FnClearData()
        {
            txtName.Text = "";
            maskedTextBoxNationalID.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtTypeUser.Text = "";
            comboBoxState.SelectedIndex = -1;
            checkBoxCompany.Checked = false;
            checkBoxCreateCompany.Checked = false;
            checkBoxEditCompany.Checked = false;
            checkBoxUsers.Checked = false;
            checkBoxCreateUser.Checked = false;
            checkBoxEditUser.Checked = false;
            checkBoxDeleteUser.Checked = false;
            checkBoxBrands.Checked = false;
            checkBoxCreateBrand.Checked = false;
            checkBoxEditBrand.Checked = false;
            checkBoxDeleteBrand.Checked = false;
            checkBoxCategories.Checked = false;
            checkBoxCreateCategory.Checked = false;
            checkBoxEditCategory.Checked = false;
            checkBoxDeleteCategory.Checked = false;
            checkBoxStore.Checked = false;
            checkBoxCreateStore.Checked = false;
            checkBoxEditStore.Checked = false;
            checkBoxDeleteStore.Checked = false;
            checkBoxUnitOfMeasurements.Checked = false;
            checkBoxCreateUnitOfMeasurement.Checked = false;
            checkBoxEditUnitOfMeasurement.Checked = false;
            checkBoxDeleteUnitOfMeasurement.Checked = false;
            checkBoxMethodPayments.Checked = false;
            checkBoxCreateMethodPayment.Checked = false;
            checkBoxEditMethodPayment.Checked = false;
            checkBoxDeleteMethodPayment.Checked = false;
            checkBoxDollarExchangeRate.Checked = false;
            checkBoxCreateDollarExchangeRate.Checked = false;
            checkBoxEditDollarExchangeRate.Checked = false;
            checkBoxDeleteDollarExchangeRate.Checked = false;
            checkBoxProducts.Checked = false;
            checkBoxCreateProducts.Checked = false;
            checkBoxEditProducts.Checked = false;
            checkBoxDeleteProducts.Checked = false;
            checkBoxSuppliers.Checked = false;
            checkBoxCreateSupplier.Checked = false;
            checkBoxEditSupplier.Checked = false;
            checkBoxDeleteSupplier.Checked = false;
            checkBoxReportSupplier.Checked = false;
            checkBoxCustomers.Checked = false;
            checkBoxCreateCustomer.Checked = false;
            checkBoxEditCustomer.Checked = false;
            checkBoxDeleteCustomer.Checked = false;
            checkBoxReportCustomer.Checked = false;
            checkBoxBuys.Checked = false;
            checkBoxCreateBuy.Checked = false;
            checkBoxEditBuy.Checked = false;
            checkBoxDeleteBuy.Checked = false;
            checkBoxReportBuy.Checked = false;
            checkBoxSales.Checked = false;
            checkBoxCreateSale.Checked = false;
            checkBoxEditSale.Checked = false;
            checkBoxDeleteSale.Checked = false;
            checkBoxReportSale.Checked = false;
            checkBoxInventories.Checked = false;
            checkBoxCreateInventory.Checked = false;
            checkBoxEditInventory.Checked = false;
            checkBoxDeleteInventory.Checked = false;
            checkBoxReportInventory.Checked = false;
            checkBoxKardex.Checked = false;
            checkBoxReportKardex.Checked = false;
            checkBoxSuppliersBalance.Checked = false;
            checkBoxCreateSuppliersBalance.Checked = false;
            checkBoxEditSuppliersBalance.Checked = false;
            checkBoxDeleteSuppliersBalance.Checked = false;
            checkBoxReportSuppliersBalance.Checked = false;
            checkBoxCustomersBalance.Checked = false;
            checkBoxCreateCustomersBalance.Checked = false;
            checkBoxEditCustomersBalance.Checked = false;
            checkBoxDeleteCustomersBalance.Checked = false;
            checkBoxReportCustomersBalance.Checked = false;
            checkBoxOpenCashRegister.Checked = false;
            checkBoxCloseCashRegister.Checked = false;
        }

        private void FnValidateFormOpen()
        {
            if (DataUser.Name == "")
            {
                Image image = Properties.Resources.save;

                this.Text = "Nuevo usuario";
                labelHeader.Text = "Crea tus usuario";
                btnSave.Text = "Guardar";
                btnSave.Image = image;
            }
            else
            {
                Image image = Properties.Resources.edit;

                this.Text = "Modificación usuario";
                labelHeader.Text = "Modifica tus usuario";
                int IdUser = DataUser.Id;
                txtName.Text = DataUser.Name;
                maskedTextBoxNationalID.Text = DataUser.NationalID;
                txtEmail.Text = DataUser.Email;
                txtTypeUser.Text = DataUser.TypeUser;
                comboBoxState.SelectedIndex = DataUser.State == true ? 0 : 1;
                btnSave.Text = "Modificar";
                btnSave.Image = image;

                FnLoadPermissions(IdUser);
            }
        }
        #endregion

        private void checkBoxUsers_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxUsers, flowLayoutPanelUsers);
            ClassRepeat.AddCheckBox(1, checkBoxUsers, "Usuario");

            if (checkBoxUsers.Checked == false)
            {
                FnCheckedUsers(false);
            }
        }

        private void checkBoxBrands_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxBrands, flowLayoutPanelBrands);
            ClassRepeat.AddCheckBox(2, checkBoxBrands, "Marcas");

            if (checkBoxBrands.Checked == false)
            {
                FnCheckedBrands(false);
            }
        }

        private void checkBoxCategories_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxCategories, flowLayoutPanelCategories);
            ClassRepeat.AddCheckBox(3, checkBoxCategories, "Categorias");

            if (checkBoxCategories.Checked == false)
            {
                FnCheckedCategories(false);
            }
        }

        private void checkBoxStore_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxStore, flowLayoutPanelStore);
            ClassRepeat.AddCheckBox(4, checkBoxStore, "Bodega");

            if (checkBoxStore.Checked == false)
            {
                FnCheckedStore(false);
            }
        }

        private void checkBoxUnitOfMeasurements_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxUnitOfMeasurements, flowLayoutPanelUnitOfMeasurements);
            ClassRepeat.AddCheckBox(5, checkBoxUnitOfMeasurements, "Unidad de medida");

            if (checkBoxUnitOfMeasurements.Checked == false)
            {
                FnCheckedUnitOfMeasurements(false);
            }
        }

        private void checkBoxMethodPayments_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxMethodPayments, flowLayoutPanelMethodPayments);
            ClassRepeat.AddCheckBox(6, checkBoxMethodPayments, "Metodo de pago");

            if (checkBoxMethodPayments.Checked == false)
            {
                FnCheckedMethodPayments(false);
            }
        }

        private void checkBoxDollarExchangeRate_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxDollarExchangeRate, flowLayoutPanelDollarExchangeRate);
            ClassRepeat.AddCheckBox(7, checkBoxDollarExchangeRate, "Cambio de dolar");

            if (checkBoxDollarExchangeRate.Checked == false)
            {
                FnCheckedDollarExchangeRate(false);
            }
        }

        private void checkBoxProducts_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxProducts, flowLayoutPanelProducts);
            ClassRepeat.AddCheckBox(8, checkBoxProducts, "Productos");

            if (checkBoxProducts.Checked == false)
            {
                FnCheckedProducts(false);
            }
        }

        private void checkBoxSuppliers_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxSuppliers, flowLayoutPanelSuppliers);
            ClassRepeat.AddCheckBox(9, checkBoxSuppliers, "Proveedores");

            if (checkBoxSuppliers.Checked == false)
            {
                FnCheckedSuppliers(false);
            }
        }

        private void checkBoxCustomers_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxCustomers, flowLayoutPanelCustomers);
            ClassRepeat.AddCheckBox(10, checkBoxCustomers, "Clientes");

            if (checkBoxCustomers.Checked == false)
            {
                FnCheckedCustomers(false);
            }
        }

        private void checkBoxBuys_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxBuys, flowLayoutPanelBuys);
            ClassRepeat.AddCheckBox(11, checkBoxBuys, "Compras");

            if (checkBoxBuys.Checked == false)
            {
                FnCheckedBuys(false);
            }
        }

        private void checkBoxSales_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxSales, flowLayoutPanelSales);
            ClassRepeat.AddCheckBox(12, checkBoxSales, "Ventas");

            if (checkBoxSales.Checked == false)
            {
                FnCheckedSales(false);
            }
        }

        private void checkBoxInventories_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxInventories, flowLayoutPanelInventories);
            ClassRepeat.AddCheckBox(13, checkBoxInventories, "Inventario");

            if (checkBoxInventories.Checked == false)
            {
                FnCheckedInventories(false);
            }
        }

        private void checkBoxKardex_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxKardex, flowLayoutPanelKardex);
            ClassRepeat.AddCheckBox(14, checkBoxKardex, "Kardex");

            if (checkBoxKardex.Checked == false)
            {
                FnCheckedKardex(false);
            }
        }

        private void checkBoxSuppliersBalance_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxSuppliersBalance, flowLayoutPanelSuppliersBalance);
            ClassRepeat.AddCheckBox(15, checkBoxSuppliersBalance, "Balance proveedor");

            if (checkBoxSuppliersBalance.Checked == false)
            {
                FnCheckedSuppliersBalance(false);
            }
        }

        private void checkBoxCustomersBalance_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxCustomersBalance, flowLayoutPanelCustomersBalance);
            ClassRepeat.AddCheckBox(16, checkBoxCustomersBalance, "Balance Cliente");

            if (checkBoxCustomersBalance.Checked == false)
            {
                FnCheckedCustomersBalance(false);
            }
        }

        private void checkBoxCashRegister_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxCashRegister, flowLayoutPanelCashRegister);
            ClassRepeat.AddCheckBox(17, checkBoxCashRegister, "Caja");

            if (checkBoxCashRegister.Checked == false)
            {
                FnCheckedCashRegister(false);
            }
        }
        private void checkBoxCompany_CheckedChanged(object sender, EventArgs e)
        {
            FuntionsVsiblePanelCheckbox(checkBoxCompany, flowLayoutPanelCompany);
            ClassRepeat.AddCheckBox(18, checkBoxCompany, "Empresa");

            if (checkBoxCompany.Checked == false)
            {
                FnCheckedCompany(false);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if(DataUser.Name == "")
            {
                string Message = "";
                bool ValidatePassword = ClassRepeat.FnComparatePassword(txtPassword.Text, txtConfirmPassword.Text);
                bool EmailValidate = ValidateEmail.IsValidateEmail(txtEmail.Text);
                bool CheckBoxIsTrue = FnReturnCheckboxState();

                ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);
                ClassRepeat.AddOption(2, txtEmail, "Correo", txtEmail.Text);
                ClassRepeat.AddOption(3, txtPassword, "Contraseña", txtPassword.Text);
                ClassRepeat.AddOption(4, txtConfirmPassword, "Confirmar contraseña", txtConfirmPassword.Text);
                ClassRepeat.AddOption(5, txtTypeUser, "Tipo de usuario", txtTypeUser.Text);
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }

                ClassRepeat.AddOptionMaskedtextBox(1, maskedTextBoxNationalID, "Cédula de identidad", maskedTextBoxNationalID.Text);
                bool fieldsEmptyMaskedTextBox = FnValidateFieldsMaskedtextBox();

                if (fieldsEmptyMaskedTextBox == false)
                {
                    return;
                }

                if (comboBoxState.SelectedIndex == -1)
                {
                    CustomMessageBox.Show("Debes de seleccionar el estado del usuario", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }

                if (maskedTextBoxNationalID.Text.Length < 16)
                {
                    CustomMessageBox.Show("El campo de la cédula debe de tener 16 caracteres", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                    return;
                }
                if (ValidatePassword == false)
                {
                    CustomMessageBox.Show("Las contraseñas no coinciden", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Warning, this);
                    return;
                }
                if (EmailValidate == false)
                {
                    CustomMessageBox.Show("El correo no es valido", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Warning, this);
                    return;
                }

                if (CustomMessageBox.Show("¿Seguro desea guardar el usuario?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    EUsers user = new EUsers()
                    {
                        Name = txtName.Text,
                        NationalID = maskedTextBoxNationalID.Text,
                        Email = txtEmail.Text,
                        Password = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text),
                        TypeUser = txtTypeUser.Text,
                        State = comboBoxState.SelectedIndex == 0 ? true : false,
                        CreationAt = DateTime.Now,
                        oUsersCreator = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    int IdGenerateByDatabase = new BUsers().Create(user, out Message);

                    if (IdGenerateByDatabase != 0)
                    {
                        string MessagePermissions = "";
                        EPermissions permissions = new EPermissions()
                        {
                            CompanyView = checkBoxCompany.Checked,
                            CompanyCreate = checkBoxCreateCompany.Checked,
                            CompanyUpdate = checkBoxEditCompany.Checked,
                            UsersView = checkBoxUsers.Checked,
                            UsersCreate = checkBoxCreateUser.Checked,
                            UsersUpdate = checkBoxEditUser.Checked,
                            UsersDelete = checkBoxDeleteUser.Checked,
                            BrandsView = checkBoxBrands.Checked,
                            BrandsCreate = checkBoxCreateBrand.Checked,
                            BrandsUpdate = checkBoxEditBrand.Checked,
                            BrandsDelete = checkBoxDeleteBrand.Checked,
                            CategoriesView = checkBoxCategories.Checked,
                            CategoriesCreate = checkBoxCreateCategory.Checked,
                            CategoriesUpdate = checkBoxEditCategory.Checked,
                            CategoriesDelete = checkBoxDeleteCategory.Checked,
                            StoreView = checkBoxStore.Checked,
                            StoreCreate = checkBoxCreateStore.Checked,
                            StoreUpdate = checkBoxEditStore.Checked,
                            StoreDelete = checkBoxDeleteStore.Checked,
                            UnitOfMeasurementView = checkBoxUnitOfMeasurements.Checked,
                            UnitOfMeasurementCreate = checkBoxCreateUnitOfMeasurement.Checked,
                            UnitOfMeasurementUpdate = checkBoxEditUnitOfMeasurement.Checked,
                            UnitOfMeasurementDelete = checkBoxDeleteUnitOfMeasurement.Checked,
                            MethodPaymentView = checkBoxMethodPayments.Checked,
                            MethodPaymentCreate = checkBoxCreateMethodPayment.Checked,
                            MethodPaymentUpdate = checkBoxEditMethodPayment.Checked,
                            MethodPaymentDelete = checkBoxDeleteMethodPayment.Checked,
                            DollarExchangeRateView = checkBoxDollarExchangeRate.Checked,
                            DollarExchangeRateCreate = checkBoxCreateDollarExchangeRate.Checked,
                            DollarExchangeRateUpdate = checkBoxEditDollarExchangeRate.Checked,
                            DollarExchangeRateDelete = checkBoxDeleteDollarExchangeRate.Checked,
                            ProductsView = checkBoxProducts.Checked,
                            ProductsCreate = checkBoxCreateProducts.Checked,
                            ProductsUpdate = checkBoxEditProducts.Checked,
                            ProductsDelete = checkBoxDeleteProducts.Checked,
                            SuppliersView = checkBoxSuppliers.Checked,
                            SuppliersCreate = checkBoxCreateSupplier.Checked,
                            SuppliersUpdate = checkBoxEditSupplier.Checked,
                            SuppliersDelete = checkBoxDeleteSupplier.Checked,
                            SuppliersReport = checkBoxReportSupplier.Checked,
                            CustomersView = checkBoxCustomers.Checked,
                            CustomersCreate = checkBoxCreateCustomer.Checked,
                            CustomersUpdate = checkBoxEditCustomer.Checked,
                            CustomersDelete = checkBoxDeleteCustomer.Checked,
                            CustomersReport = checkBoxReportCustomer.Checked,
                            BuysView = checkBoxBuys.Checked,
                            BuysCreate = checkBoxCreateBuy.Checked,
                            BuysUpdate = checkBoxEditBuy.Checked,
                            BuysDelete = checkBoxDeleteBuy.Checked,
                            BuysReport = checkBoxReportBuy.Checked,
                            SalesView = checkBoxSales.Checked,
                            SalesCreate = checkBoxCreateSale.Checked,
                            SalesUpdate = checkBoxEditSale.Checked,
                            SalesDelete = checkBoxDeleteSale.Checked,
                            SalesReport = checkBoxReportSale.Checked,
                            InventoryView = checkBoxInventories.Checked,
                            InventoryCreate = checkBoxCreateInventory.Checked,
                            InventoryUpdate = checkBoxEditInventory.Checked,
                            InventoryDelete = checkBoxDeleteInventory.Checked,
                            InventoryReport = checkBoxReportInventory.Checked,
                            KardexView = checkBoxKardex.Checked,
                            KardexReport = checkBoxReportKardex.Checked,
                            BalanceSuppliersView = checkBoxSuppliersBalance.Checked,
                            BalanceSuppliersCreate = checkBoxCreateSuppliersBalance.Checked,
                            BalanceSuppliersUpdate = checkBoxEditSuppliersBalance.Checked,
                            BalanceSuppliersDelete = checkBoxDeleteSuppliersBalance.Checked,
                            BalanceSuppliersReport = checkBoxReportSuppliersBalance.Checked,
                            BalanceCustomersView = checkBoxCustomersBalance.Checked,
                            BalanceCustomersCreate = checkBoxCreateCustomersBalance.Checked,
                            BalanceCustomersUpdate = checkBoxEditCustomersBalance.Checked,
                            BalanceCustomersDelete = checkBoxDeleteCustomersBalance.Checked,
                            BalanceCustomersReport = checkBoxReportCustomersBalance.Checked,
                            CashRegisterOpen = checkBoxOpenCashRegister.Checked,
                            CashRegisterClose = checkBoxCloseCashRegister.Checked,
                            CreationAt = DateTime.Now,
                            oUser = new EUsers() { Id = IdGenerateByDatabase },
                            oUserCreator = new EUsers() { Id = CurrentUser.Id }
                        };
                        int IdGeneratePermissions = new BPermissions().CreateFirstPermission(permissions, out MessagePermissions);
                        if (IdGeneratePermissions != 0)
                        {
                            CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            FnCloseForm();
                            FnClearData();
                        }
                        else
                        {
                            CustomMessageBox.Show(MessagePermissions, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }                
            }

            if(DataUser.Name != "")
            {
                string Message = "";                
                bool EmailValidate = ValidateEmail.IsValidateEmail(txtEmail.Text);
                bool CheckBoxIsTrue = FnReturnCheckboxState();

                ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);
                ClassRepeat.AddOption(2, txtEmail, "Correo", txtEmail.Text);                
                ClassRepeat.AddOption(3, txtTypeUser, "Tipo de usuario", txtTypeUser.Text);
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }

                ClassRepeat.AddOptionMaskedtextBox(1, maskedTextBoxNationalID, "Cédula de identidad", maskedTextBoxNationalID.Text);
                bool fieldsEmptyMaskedTextBox = FnValidateFieldsMaskedtextBox();

                if (fieldsEmptyMaskedTextBox == false)
                {
                    return;
                }

                if (comboBoxState.SelectedIndex == -1)
                {
                    CustomMessageBox.Show("Debes de seleccionar el estado del usuario", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }

                if (maskedTextBoxNationalID.Text.Length < 16)
                {
                    CustomMessageBox.Show("El campo de la cédula debe de tener 16 caracteres", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                    return;
                }                
                if (EmailValidate == false)
                {
                    CustomMessageBox.Show("El correo no es valido", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Warning, this);
                    return;
                }

                if (CustomMessageBox.Show("¿Seguro desea modificar el usuario?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    EUsers user = new EUsers()
                    {
                        Id = DataUser.Id,
                        Name = txtName.Text,
                        NationalID = maskedTextBoxNationalID.Text,
                        Email = txtEmail.Text,
                        TypeUser = txtTypeUser.Text,
                        State = comboBoxState.SelectedIndex == 0 ? true : false,
                        ModificationAt = DateTime.Now,
                        oUsersModification = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    bool Result = new BUsers().Edit(user, out Message);

                    if (Result)
                    {
                        string MessagePermissions = "";
                        EPermissions permissions = new EPermissions()
                        {
                            Id = IdPermissions,
                            CompanyView = checkBoxCompany.Checked,
                            CompanyCreate = checkBoxCreateCompany.Checked,
                            CompanyUpdate = checkBoxEditCompany.Checked,
                            UsersView = checkBoxUsers.Checked,
                            UsersCreate = checkBoxCreateUser.Checked,
                            UsersUpdate = checkBoxEditUser.Checked,
                            UsersDelete = checkBoxDeleteUser.Checked,
                            BrandsView = checkBoxBrands.Checked,
                            BrandsCreate = checkBoxCreateBrand.Checked,
                            BrandsUpdate = checkBoxEditBrand.Checked,
                            BrandsDelete = checkBoxDeleteBrand.Checked,
                            CategoriesView = checkBoxCategories.Checked,
                            CategoriesCreate = checkBoxCreateCategory.Checked,
                            CategoriesUpdate = checkBoxEditCategory.Checked,
                            CategoriesDelete = checkBoxDeleteCategory.Checked,
                            StoreView = checkBoxStore.Checked,
                            StoreCreate = checkBoxCreateStore.Checked,
                            StoreUpdate = checkBoxEditStore.Checked,
                            StoreDelete = checkBoxDeleteStore.Checked,
                            UnitOfMeasurementView = checkBoxUnitOfMeasurements.Checked,
                            UnitOfMeasurementCreate = checkBoxCreateUnitOfMeasurement.Checked,
                            UnitOfMeasurementUpdate = checkBoxEditUnitOfMeasurement.Checked,
                            UnitOfMeasurementDelete = checkBoxDeleteUnitOfMeasurement.Checked,
                            MethodPaymentView = checkBoxMethodPayments.Checked,
                            MethodPaymentCreate = checkBoxCreateMethodPayment.Checked,
                            MethodPaymentUpdate = checkBoxEditMethodPayment.Checked,
                            MethodPaymentDelete = checkBoxDeleteMethodPayment.Checked,
                            DollarExchangeRateView = checkBoxDollarExchangeRate.Checked,
                            DollarExchangeRateCreate = checkBoxCreateDollarExchangeRate.Checked,
                            DollarExchangeRateUpdate = checkBoxEditDollarExchangeRate.Checked,
                            DollarExchangeRateDelete = checkBoxDeleteDollarExchangeRate.Checked,
                            ProductsView = checkBoxProducts.Checked,
                            ProductsCreate = checkBoxCreateProducts.Checked,
                            ProductsUpdate = checkBoxEditProducts.Checked,
                            ProductsDelete = checkBoxDeleteProducts.Checked,
                            SuppliersView = checkBoxSuppliers.Checked,
                            SuppliersCreate = checkBoxCreateSupplier.Checked,
                            SuppliersUpdate = checkBoxEditSupplier.Checked,
                            SuppliersDelete = checkBoxDeleteSupplier.Checked,
                            SuppliersReport = checkBoxReportSupplier.Checked,
                            CustomersView = checkBoxCustomers.Checked,
                            CustomersCreate = checkBoxCreateCustomer.Checked,
                            CustomersUpdate = checkBoxEditCustomer.Checked,
                            CustomersDelete = checkBoxDeleteCustomer.Checked,
                            CustomersReport = checkBoxReportCustomer.Checked,
                            BuysView = checkBoxBuys.Checked,
                            BuysCreate = checkBoxCreateBuy.Checked,
                            BuysUpdate = checkBoxEditBuy.Checked,
                            BuysDelete = checkBoxDeleteBuy.Checked,
                            BuysReport = checkBoxReportBuy.Checked,
                            SalesView = checkBoxSales.Checked,
                            SalesCreate = checkBoxCreateSale.Checked,
                            SalesUpdate = checkBoxEditSale.Checked,
                            SalesDelete = checkBoxDeleteSale.Checked,
                            SalesReport = checkBoxReportSale.Checked,
                            InventoryView = checkBoxInventories.Checked,
                            InventoryCreate = checkBoxCreateInventory.Checked,
                            InventoryUpdate = checkBoxEditInventory.Checked,
                            InventoryDelete = checkBoxDeleteInventory.Checked,
                            InventoryReport = checkBoxReportInventory.Checked,
                            KardexView = checkBoxKardex.Checked,
                            KardexReport = checkBoxReportKardex.Checked,
                            BalanceSuppliersView = checkBoxSuppliersBalance.Checked,
                            BalanceSuppliersCreate = checkBoxCreateSuppliersBalance.Checked,
                            BalanceSuppliersUpdate = checkBoxEditSuppliersBalance.Checked,
                            BalanceSuppliersDelete = checkBoxDeleteSuppliersBalance.Checked,
                            BalanceSuppliersReport = checkBoxReportSuppliersBalance.Checked,
                            BalanceCustomersView = checkBoxCustomersBalance.Checked,
                            BalanceCustomersCreate = checkBoxCreateCustomersBalance.Checked,
                            BalanceCustomersUpdate = checkBoxEditCustomersBalance.Checked,
                            BalanceCustomersDelete = checkBoxDeleteCustomersBalance.Checked,
                            BalanceCustomersReport = checkBoxReportCustomersBalance.Checked,
                            CashRegisterOpen = checkBoxOpenCashRegister.Checked,
                            CashRegisterClose = checkBoxCloseCashRegister.Checked,
                            ModificationAt = DateTime.Now,
                            oUser = new EUsers() { Id = DataUser.Id },
                            oUserModification = new EUsers() { Id = CurrentUser.oUser.Id }
                        };
                        bool ResultPermissions = new BPermissions().Edit(permissions, out MessagePermissions);
                        if (ResultPermissions != false)
                        {
                            CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                            FnCloseForm();
                            FnClearData();
                        }
                        else
                        {
                            CustomMessageBox.Show(MessagePermissions, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void txtName_Enter(object sender, EventArgs e)
        {
            if (sender is TextBoxBase tb && !string.IsNullOrEmpty(tb.Text))
            {
                tb.BeginInvoke(new Action(() => tb.SelectAll()));
            }
        }

        private void checkBoxViewPassword_CheckedChanged(object sender, EventArgs e)
        {
            ClassRepeat.ShowOrHidePassword(checkBoxViewPassword, txtPassword);
        }

        private void checkBoxViewConfirmPassword_CheckedChanged(object sender, EventArgs e)
        {
            ClassRepeat.ShowOrHidePassword(checkBoxViewConfirmPassword, txtConfirmPassword);
        }

        private void FormNewUser_FormClosing(object sender, FormClosingEventArgs e)
        {
            FnCloseForm();
        }

        private void FormNewUser_Load(object sender, EventArgs e)
        {
            FnValidateFormOpen();
        }
    }
}
