using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Controls.Class;
using PresentationLayer.Form;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class Login : System.Windows.Forms.Form
    {
        public Login()
        {
            InitializeComponent();

            Rounded.PropertiesButton(btnLogin, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnLogin, 10);
        }

        #region Functions
        private void FnPanelLoginVisible(Panel panelHidden, Panel panelVisisble)
        {
            panelHidden.Location = new Point(panelHidden.Location.X + 549);
            panelVisisble.Location = new Point(81, 75);
        }
        private void FnPanelLoginVisibleFirstUser(Panel panelHidden, Panel panelVisisble)
        {
            panelHidden.Location = new Point(panelHidden.Location.X + 565);
            panelVisisble.Location = new Point(65, 27);
        }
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
        private void FnClearDataFirstuser()
        {
            txtName.Text = "";
            txtNationalID.Text = "";
            txtEmailFirsUser.Text = "";
            txtPasswordFirstUser.Text = "";
            txtConfirmPasswordFirstUser.Text = "";
            txtTypeUser.Text = "";
        }
        #endregion

        #region Functions load data
        private void FnLoadUsers()
        {
            List<EPermissions> ListUsers = new BUsers().ListUsers();

            if (ListUsers.Count > 0)
            {
                linkFirstUser.Visible = false;
                txtEmail.Enabled = true;
                txtPassword.Enabled = true;
                checkBoxViewPasswordLogin.Enabled = true;
                linkResetPassword.Enabled = true;
                btnLogin.Enabled = true;
            }
            else
            {
                linkFirstUser.Visible = true;
                txtEmail.Enabled = false;
                txtPassword.Enabled = false;
                checkBoxViewPasswordLogin.Enabled = false;
                linkResetPassword.Enabled = false;
                btnLogin.Enabled = false;
            }
        }
        #endregion


        private void Login_Load(object sender, EventArgs e)
        {
            FnLoadUsers();
        }

        #region All information login
        private void linkResetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisible(panelFormLogin, panelGenerateCode);
        }
        private void linkFirstUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisibleFirstUser(panelLogin, panelFirstUser);
        }
        #endregion

        #region All information first user
        private void linkPreviousLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisibleFirstUser(panelFirstUser, panelLogin);
        }
        private void checkBoxViewPasswordFirstUser_CheckedChanged(object sender, EventArgs e)
        {
            ClassRepeat.ShowOrHidePassword(checkBoxViewPasswordFirstUser, txtPasswordFirstUser);
        }
        private void checkBoxViewConfirmPasswordFirstUser_CheckedChanged(object sender, EventArgs e)
        {
            ClassRepeat.ShowOrHidePassword(checkBoxViewConfirmPasswordFirstUser, txtConfirmPasswordFirstUser);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            bool ValidatePassword = ClassRepeat.FnComparatePassword(txtPasswordFirstUser.Text, txtConfirmPasswordFirstUser.Text);
            string Message = "";
            bool EmailValidate = ValidateEmail.IsValidateEmail(txtEmailFirsUser.Text);

            ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);
            ClassRepeat.AddOption(2, txtEmailFirsUser, "Correo", txtEmailFirsUser.Text);
            ClassRepeat.AddOption(3, txtPasswordFirstUser, "Contraseña", txtPasswordFirstUser.Text);
            ClassRepeat.AddOption(4, txtConfirmPasswordFirstUser, "Confirmar contraseña", txtConfirmPasswordFirstUser.Text);
            ClassRepeat.AddOption(5, txtTypeUser, "Tipo de usuario", txtTypeUser.Text);
            bool fieldsEmpty = FnValidateFields();

            if (fieldsEmpty == false)
            {
                return;
            }

            ClassRepeat.AddOptionMaskedtextBox(1, txtNationalID, "Cédula de identidad", txtNationalID.Text);
            bool fieldsMaskedTextBoxEmpty = FnValidateFieldsMaskedtextBox();

            if (fieldsMaskedTextBoxEmpty == false)
            {
                return;
            }

            if (txtNationalID.Text.Length < 16)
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
                    NationalID = txtNationalID.Text,
                    Email = txtEmailFirsUser.Text,
                    Password = BCrypt.Net.BCrypt.HashPassword(txtPasswordFirstUser.Text),
                    TypeUser = txtTypeUser.Text,
                    State = true,
                    CreationAt = DateTime.Now
                };

                int IdGenerateByDatabase = new BUsers().CreateFirstUser(user, out Message);

                if (IdGenerateByDatabase != 0)
                {
                    string MessagePermissions = "";
                    EPermissions permissions = new EPermissions()
                    {
                        CompanyView = true,
                        CompanyCreate = true,
                        CompanyUpdate = true,
                        UsersView = true,
                        UsersCreate = true,
                        UsersUpdate = true,
                        UsersDelete = true,
                        BrandsView = true,
                        BrandsCreate = true,
                        BrandsUpdate = true,
                        BrandsDelete = true,
                        CategoriesView = true,
                        CategoriesCreate = true,
                        CategoriesUpdate = true,
                        CategoriesDelete = true,
                        StoreView = true,
                        StoreCreate = true,
                        StoreUpdate = true,
                        StoreDelete = true,
                        UnitOfMeasurementView = true,
                        UnitOfMeasurementCreate = true,
                        UnitOfMeasurementUpdate = true,
                        UnitOfMeasurementDelete = true,
                        MethodPaymentView = true,
                        MethodPaymentCreate = true,
                        MethodPaymentUpdate = true,
                        MethodPaymentDelete = true,
                        DollarExchangeRateView = true,
                        DollarExchangeRateCreate = true,
                        DollarExchangeRateUpdate = true,
                        DollarExchangeRateDelete = true,
                        ProductsView = true,
                        ProductsCreate = true,
                        ProductsUpdate = true,
                        ProductsDelete = true,
                        SuppliersView = true,
                        SuppliersCreate = true,
                        SuppliersUpdate = true,
                        SuppliersDelete = true,
                        SuppliersReport = true,
                        CustomersView = true,
                        CustomersCreate = true,
                        CustomersUpdate = true,
                        CustomersDelete = true,
                        CustomersReport = true,
                        BuysView = true,
                        BuysCreate = true,
                        BuysUpdate = true,
                        BuysDelete = true,
                        BuysReport = true,
                        SalesView = true,
                        SalesCreate = true,
                        SalesUpdate = true,
                        SalesDelete = true,
                        SalesReport = true,
                        InventoryView = true,
                        InventoryCreate = true,
                        InventoryUpdate = true,
                        InventoryDelete = true,
                        InventoryReport = true,
                        KardexView = true,
                        KardexReport = true,
                        BalanceSuppliersView = true,
                        BalanceSuppliersCreate = true,
                        BalanceSuppliersUpdate = true,
                        BalanceSuppliersDelete = true,
                        BalanceSuppliersReport = true,
                        BalanceCustomersView = true,
                        BalanceCustomersCreate = true,
                        BalanceCustomersUpdate = true,
                        BalanceCustomersDelete = true,
                        BalanceCustomersReport = true,
                        CashRegisterOpen = true,
                        CashRegisterClose = true,
                        CreationAt = DateTime.Now,
                        oUser = new EUsers() { Id = IdGenerateByDatabase }
                    };
                    int IdGeneratePermissions = new BPermissions().CreateFirstPermission(permissions, out MessagePermissions);
                    if (IdGeneratePermissions != 0)
                    {
                        CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FnPanelLoginVisible(panelFirstUser, panelFormLogin);
                        FnClearDataFirstuser();
                        FnLoadUsers();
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
        #endregion

        private void linkLoginGenerateCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisible(panelGenerateCode, panelFormLogin);
        }

        private void btnGenerateCode_Click(object sender, EventArgs e)
        {
            FnPanelLoginVisible(panelGenerateCode, panelConfirmationCode);
        }

        private void linkLoginVerificationCode_Click(object sender, EventArgs e)
        {
            FnPanelLoginVisible(panelConfirmationCode, panelFormLogin);
        }

        private void linkPrevious_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisible(panelGenerateCode, panelFormLogin);
        }

        private void linkPreviousConfirmCode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisible(panelConfirmationCode, panelGenerateCode);
        }

        private void linkLoginResetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisible(panelResetPassword, panelFormLogin);
        }

        private void linkLabelPreviousResetPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FnPanelLoginVisible(panelResetPassword, panelConfirmationCode);
        }

        private void btnVerificationCode_Click(object sender, EventArgs e)
        {
            FnPanelLoginVisible(panelConfirmationCode, panelResetPassword);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            EPermissions oUsersLogin;

            ClassRepeat.AddOption(6, txtEmail, "Usuario", txtEmail.Text);
            ClassRepeat.AddOption(7, txtPassword, "Contraseña", txtPassword.Text);
            bool fieldsEmpty = FnValidateFields();

            if (fieldsEmpty == false)
            {
                return;
            }

            EPermissions OUsuario = new BUsers().ListUsers().Where(u => u.oUser.Email == txtEmail.Text && BCrypt.Net.BCrypt.Verify(txtPassword.Text, u.oUser.Password)).FirstOrDefault();            
            if (OUsuario != null)
            {
                if (OUsuario.oUser.State == true)
                {
                    CustomMessageBox.Show("Bienvenido: " + OUsuario.oUser.Name + " / " + OUsuario.oUser.TypeUser, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information, this);
                    FormMain formMain = new FormMain(OUsuario);
                    formMain.Show();
                    Hide();
                }
                else
                {
                    CustomMessageBox.Show("Su cuenta esta deshabilitada, solicita al administrador activarla", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }
            }
            else
            {
                CustomMessageBox.Show("El usuario no existe en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
            }            
        }

        private void Login_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CustomMessageBox.Show("¿Seguro deseas salir?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
            {
                e.Cancel = false;
                Application.ExitThread();
            }
            else
            {
                e.Cancel = true;
            }
        }

        private void txtEmail_Enter(object sender, EventArgs e)
        {
            if (sender is TextBoxBase tb && !string.IsNullOrEmpty(tb.Text))
            {
                tb.BeginInvoke(new Action(() => tb.SelectAll()));
            }
        }

        private void checkBoxViewPasswordLogin_CheckedChanged(object sender, EventArgs e)
        {
            ClassRepeat.ShowOrHidePassword(checkBoxViewPasswordLogin, txtPassword);
        }
    }
}
