using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Forms;
using PresentationLayer.Forms.Brands;
using PresentationLayer.Forms.Categories;
using PresentationLayer.Forms.Products;
using PresentationLayer.Forms.Store;
using PresentationLayer.Forms.UnitOfMeasurements;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Form
{
    public partial class FormMain : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        bool state = true;
        public FormMain(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
        }

        #region Functions       
        private void FnClickOpenClosemenu()
        {
            Image image = Properties.Resources.icon_x;

            if (state == true)
            {
                state = false;
                image = Properties.Resources.icon_menu;
                FnHiddenPanelSidebar(panelSideBar, state, image);
            }
            else
            {
                image = Properties.Resources.icon_x;
                state = true;
                FnHiddenPanelSidebar(panelSideBar, state, image);
            }
        }
        private void FnHiddenPanelSidebar(Panel panelHidden, Boolean state, Image image)
        {
            panelHidden.Visible = state;
            pictureBoxMenu.Image = image;
        }
        private void FnVisibleButon()
        {
            foreach (var item in EButtonMenu.ListButtons)
            {
                item.Visible = true;
            }
        }
        private void FnHiddenButon()
        {
            foreach (var item in EButtonMenu.ListButtons)
            {
                item.Visible = false;
            }
        }

        private void FnButonActive()
        {
            foreach (var item in EButtonMenu.ListButtonsActive)
            {
                item.ButtonActive.BackColor = Color.FromArgb(142, 202, 230);
            }
        }
        private void FnInactiveButon()
        {
            foreach (var item in EButtonMenu.ListButtonsActive)
            {
                item.ButtonActive.BackColor = BackColor = Color.White;
            }
        }


        private void FnEnableModulsConfiguration()
        {
            btnUsers.Enabled = CurrentUser.UsersView;
            btnCompany.Enabled = CurrentUser.CompanyView;
            btnDollarExchangeRate.Enabled = CurrentUser.DollarExchangeRateView;
            btnMethodPayments.Enabled = CurrentUser.MethodPaymentView;
        }
        private void FnEnableModulsInventory()
        {
            btnBrands.Enabled = CurrentUser.BrandsView;
            btnCategories.Enabled = CurrentUser.CategoriesView;
            btnUnitOfMeasurements.Enabled = CurrentUser.UnitOfMeasurementView;
            btnStore.Enabled = CurrentUser.StoreView;
            btnProducts.Enabled = CurrentUser.ProductsView;
            btnInventory.Enabled = CurrentUser.InventoryView;
            btnAjustmentInventory.Enabled = CurrentUser.InventoryView;
            btnKardex.Enabled = CurrentUser.KardexView;
        }
        private void FnValidatePermissions()
        {
            // Moduls configuration
            if(CurrentUser.CompanyView == true || CurrentUser.UsersView == true || 
                CurrentUser.DollarExchangeRateView == true || CurrentUser.MethodPaymentView == true)
            {
                btnConfigurationMenu.Enabled = true;
                FnEnableModulsConfiguration();
            }
            else
            {
                btnConfigurationMenu.Enabled = false;
                FnEnableModulsConfiguration();
            }

            // Moduls Inventory
            if(CurrentUser.BrandsView == true || CurrentUser.CategoriesView || CurrentUser.UnitOfMeasurementView == true ||
                CurrentUser.StoreView == true || CurrentUser.ProductsView == true || CurrentUser.InventoryView == true ||
                CurrentUser.KardexView == true)
            {
                btnInventoryMenu.Enabled = true;
                FnEnableModulsInventory();
            }
            else
            {
                btnInventoryMenu.Enabled = false;
                FnEnableModulsInventory();
            }

            // Moduls 
        }
       
        #endregion


        private void pictureBoxMenu_Click(object sender, EventArgs e)
        {
            FnClickOpenClosemenu();
        }

        private void timerDatetime_Tick(object sender, EventArgs e)
        {
            labelTime.Text = ClassRepeat.ConvertDatetime(DateTime.Now) + " | " + DateTime.Now.ToShortTimeString();
        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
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

        private void pictureBoxLogout_Click(object sender, EventArgs e)
        {
            if (CustomMessageBox.Show("¿Seguro deseas cerrar sesión?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
            {
                Login form = new Login();
                this.Hide();
                form.Show();
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            FnValidatePermissions();
            labelNameUser.Text = CurrentUser.oUser.Name;

            var MensajeAyuda = new ToolTip();
            MensajeAyuda.SetToolTip(btnUsers, "Información de usuarios");
            MensajeAyuda.SetToolTip(btnSuppliers, "Información de proveedores");
            MensajeAyuda.SetToolTip(pictureBoxMenu, "Abrir o cerar menú");
            MensajeAyuda.SetToolTip(pictureBoxLogout, "Cerrar sesión, ir a login");
            MensajeAyuda.SetToolTip(panelSidebarFooter, CurrentUser.oUser.TypeUser);
            MensajeAyuda.SetToolTip(labelNameUser, CurrentUser.oUser.TypeUser);
            MensajeAyuda.SetToolTip(pictureBoxUsers, CurrentUser.oUser.TypeUser);
        }

        private void btnConfigurationMenu_Click(object sender, EventArgs e)
        {
            if (EButtonMenu.ListButtons.Count > 0)
            {
                FnHiddenButon();
                EButtonMenu.ListButtons.Clear();
            }

            EButtonMenu.AddButtonOption(btnUsers);
            EButtonMenu.AddButtonOption(btnCompany);
            EButtonMenu.AddButtonOption(btnMethodPayments);
            EButtonMenu.AddButtonOption(btnDollarExchangeRate);
            FnVisibleButon();
        }

        private void btnInventoryMenu_Click(object sender, EventArgs e)
        {

            if (EButtonMenu.ListButtons.Count > 0)
            {
                FnHiddenButon();
                EButtonMenu.ListButtons.Clear();
            }

            EButtonMenu.AddButtonOption(btnBrands);
            EButtonMenu.AddButtonOption(btnCategories);
            EButtonMenu.AddButtonOption(btnUnitOfMeasurements);
            EButtonMenu.AddButtonOption(btnStore);
            EButtonMenu.AddButtonOption(btnProducts);
            EButtonMenu.AddButtonOption(btnInventory);
            EButtonMenu.AddButtonOption(btnAjustmentInventory);
            EButtonMenu.AddButtonOption(btnKardex);
            FnVisibleButon();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            FormUsers form = new FormUsers(CurrentUser);
            CustomeOpenFormChild.OpenForm(form, panelForms);
            FnClickOpenClosemenu();
            labelPath.Text = "Usuarios";

            if (EButtonMenu.ListButtonsActive.Count > 0)
            {
                FnInactiveButon();
                EButtonMenu.ListButtonsActive.Clear();
            }
            
            EButtonMenu.AddButtonActiveOption(btnUsers, labelPath.Text);
            FnButonActive();
        }

        private void btnBrands_Click(object sender, EventArgs e)
        {
            FormBrands form = new FormBrands(CurrentUser);
            CustomeOpenFormChild.OpenForm(form, panelForms);
            FnClickOpenClosemenu();
            labelPath.Text = "Marcas";

            if (EButtonMenu.ListButtonsActive.Count > 0)
            {
                FnInactiveButon();
                EButtonMenu.ListButtonsActive.Clear();
            }

            EButtonMenu.AddButtonActiveOption(btnBrands, labelPath.Text);
            FnButonActive();
        }

        private void btnBuysMenu_Click(object sender, EventArgs e)
        {
            if (EButtonMenu.ListButtons.Count > 0)
            {
                FnHiddenButon();
                EButtonMenu.ListButtons.Clear();
            }

            EButtonMenu.AddButtonOption(btnSuppliers);            
            FnVisibleButon();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            FormCategories form = new FormCategories(CurrentUser);
            CustomeOpenFormChild.OpenForm(form, panelForms);
            FnClickOpenClosemenu();
            labelPath.Text = "Categorías";

            if (EButtonMenu.ListButtonsActive.Count > 0)
            {
                FnInactiveButon();
                EButtonMenu.ListButtonsActive.Clear();
            }

            EButtonMenu.AddButtonActiveOption(btnCategories, labelPath.Text);
            FnButonActive();
        }

        private void btnUnitOfMeasurements_Click(object sender, EventArgs e)
        {
            FormUnitOfMeasurements form = new FormUnitOfMeasurements(CurrentUser);
            CustomeOpenFormChild.OpenForm(form, panelForms);
            FnClickOpenClosemenu();
            labelPath.Text = "Unidad de medida";

            if (EButtonMenu.ListButtonsActive.Count > 0)
            {
                FnInactiveButon();
                EButtonMenu.ListButtonsActive.Clear();
            }

            EButtonMenu.AddButtonActiveOption(btnUnitOfMeasurements, labelPath.Text);
            FnButonActive();
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            FormStore form = new FormStore(CurrentUser);
            CustomeOpenFormChild.OpenForm(form, panelForms);
            FnClickOpenClosemenu();
            labelPath.Text = "Bodega";

            if (EButtonMenu.ListButtonsActive.Count > 0)
            {
                FnInactiveButon();
                EButtonMenu.ListButtonsActive.Clear();
            }

            EButtonMenu.AddButtonActiveOption(btnStore, labelPath.Text);
            FnButonActive();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            FormProducts form = new FormProducts(CurrentUser);
            CustomeOpenFormChild.OpenForm(form, panelForms);
            FnClickOpenClosemenu();
            labelPath.Text = "Producto";

            if (EButtonMenu.ListButtonsActive.Count > 0)
            {
                FnInactiveButon();
                EButtonMenu.ListButtonsActive.Clear();
            }

            EButtonMenu.AddButtonActiveOption(btnProducts, labelPath.Text);
            FnButonActive();
        }
    }
}
