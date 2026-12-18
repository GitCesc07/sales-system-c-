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

namespace PresentationLayer.Forms.Categories
{
    public partial class FormNewCategory : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        public static ECategories DataCategory;
        public FormNewCategory(EPermissions Users, ECategories Category)
        {
            CurrentUser = Users;
            DataCategory = Category;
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
            if (DataCategory.Name == "")
            {
                Image image = Properties.Resources.save;

                this.Text = "Nueva categoría";
                labelHeader.Text = "Crea tus categorías";
                btnSave.Text = "Guardar";
                btnSave.Image = image;
            }
            else
            {
                Image image = Properties.Resources.edit;

                this.Text = "Modificación categoría";
                labelHeader.Text = "Modifica tus categorías";
                txtName.Text = DataCategory.Name;
                comboBoxState.SelectedIndex = DataCategory.State == true ? 0 : 1;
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
            if (DataCategory.Name == "")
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
                    CustomMessageBox.Show("Debes de seleccionar el estado de la categoría", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }

                if (CustomMessageBox.Show("¿Seguro desea guardar la categoría?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    ECategories category = new ECategories()
                    {
                        Name = txtName.Text,
                        State = comboBoxState.SelectedIndex == 0 ? true : false,
                        CreationAt = DateTime.Now,
                        oUsersCreator = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    int IdGenerateByDatabase = new BCategories().Create(category, out Message);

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

            if (DataCategory.Name != "")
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
                    CustomMessageBox.Show("Debes de seleccionar el estado de la categoría", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error, this);
                }

                if (CustomMessageBox.Show("¿Seguro desea modificar la marca?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    ECategories category = new ECategories()
                    {
                        Id = DataCategory.Id,
                        Name = txtName.Text,
                        State = comboBoxState.SelectedIndex == 0 ? true : false,
                        ModificationAt = DateTime.Now,
                        oUsersModification = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    bool Result = new BCategories().Edit(category, out Message);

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

        private void FormNewCategory_FormClosing(object sender, FormClosingEventArgs e)
        {
            FnCloseForm();
        }

        private void FormNewCategory_Load(object sender, EventArgs e)
        {
            FnValidateFormOpen();
        }
    }
}
