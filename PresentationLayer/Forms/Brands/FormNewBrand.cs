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
using System.Windows.Forms.VisualStyles;

namespace PresentationLayer.Forms.Brands
{
    public partial class FormNewBrand : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        public static EBrands DataBrand;
        public FormNewBrand(EPermissions Users, EBrands Brand)
        {
            CurrentUser = Users;
            DataBrand = Brand;
            InitializeComponent();
            Rounded.PropertiesButton(btnSave, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnSave, 10);
        }

        #region Functions
        private void FnCloseForm()
        {
            this.DialogResult = DialogResult.OK;
        }
        private void FnClearDataInput()
        {
            txtName.Clear();
            comboBoxState.SelectedIndex = -1;
        }
        private void FnValidateFormOpen()
        {
            if (DataBrand.Name == "")
            {
                Image image = Properties.Resources.save;

                this.Text = "Nueva marca";
                labelHeader.Text = "Crea tus marcas";
                btnSave.Text = "Guardar";
                btnSave.Image = image;
            }
            else
            {
                Image image = Properties.Resources.edit;

                this.Text = "Modificación marca";
                labelHeader.Text = "Modifica tus marcas";
                txtName.Text = DataBrand.Name;                
                comboBoxState.SelectedIndex = DataBrand.State == true ? 0 : 1;
                btnSave.Text = "Modificar";
                btnSave.Image = image;
            }
        }
        #endregion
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (DataBrand.Name == "")
            {
                string Message = "";                

                ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);                
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }

                if (comboBoxState.SelectedIndex == -1)
                {
                    CustomMessageBox.Show("Debes de seleccionar el estado de la marca", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }                

                if (CustomMessageBox.Show("¿Seguro desea guardar la marca?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    EBrands brand = new EBrands()
                    {
                        Name = txtName.Text,                        
                        State = comboBoxState.SelectedIndex == 0 ? true : false,
                        CreationAt = DateTime.Now,
                        oUsersCreator = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    int IdGenerateByDatabase = new BBrands().Create(brand, out Message);

                    if (IdGenerateByDatabase != 0)
                    {
                        CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FnCloseForm();
                    }
                    else
                    {
                        CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            if (DataBrand.Name != "")
            {
                string Message = "";                

                ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);                
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }               

                if (comboBoxState.SelectedIndex == -1)
                {
                    CustomMessageBox.Show("Debes de seleccionar el estado de la marca", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }

                if (CustomMessageBox.Show("¿Seguro desea modificar la marca?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    EBrands brand = new EBrands()
                    {
                        Id = DataBrand.Id,
                        Name = txtName.Text,                        
                        State = comboBoxState.SelectedIndex == 0 ? true : false,
                        ModificationAt = DateTime.Now,
                        oUsersModification = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    bool Result = new BBrands().Edit(brand, out Message);

                    if (Result)
                    {
                        CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        FnCloseForm();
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

        private void FormNewBrand_FormClosing(object sender, FormClosingEventArgs e)
        {
            FnCloseForm();
        }

        private void FormNewBrand_Load(object sender, EventArgs e)
        {
            FnValidateFormOpen();
        }
    }
}
