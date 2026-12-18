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

namespace PresentationLayer.Forms.UnitOfMeasurements
{
    public partial class FormNewUnitOfMeasurements : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        public static EUnitOfMeasurement DataUnitOfMeasurements;
        public FormNewUnitOfMeasurements(EPermissions Users, EUnitOfMeasurement UnitOfMeasurement)
        {
            CurrentUser = Users;
            DataUnitOfMeasurements = UnitOfMeasurement;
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
            txtAbbreviation.Clear();
        }
        private void FnValidateFormOpen()
        {
            if (DataUnitOfMeasurements.Name == "")
            {
                Image image = Properties.Resources.save;

                this.Text = "Nueva unidad de medida";
                labelHeader.Text = "Crea tus unidades de medidas";
                btnSave.Text = "Guardar";
                btnSave.Image = image;
            }
            else
            {
                Image image = Properties.Resources.edit;

                this.Text = "Modificación unidad de medida";
                labelHeader.Text = "Modifica tus unidades de medidas";
                txtName.Text = DataUnitOfMeasurements.Name;
                txtAbbreviation.Text = DataUnitOfMeasurements.Abbreviation;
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
            if (DataUnitOfMeasurements.Name == "")
            {
                string Message = "";

                ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);
                ClassRepeat.AddOption(2, txtName, "Abreviatura", txtAbbreviation.Text);
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }

                if (CustomMessageBox.Show("¿Seguro desea guardar la unidad de medida?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
                    {
                        Name = txtName.Text,
                        Abbreviation = txtAbbreviation.Text,
                        CreationAt = DateTime.Now,
                        oUsersCreator = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    int IdGenerateByDatabase = new BUnitOfmeasurements().Create(unitOfMeasurement, out Message);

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

            if (DataUnitOfMeasurements.Name != "")
            {
                string Message = "";

                ClassRepeat.AddOption(1, txtName, "Nombre", txtName.Text);
                ClassRepeat.AddOption(2, txtName, "Abreviatura", txtAbbreviation.Text);
                bool fieldsEmpty = FnValidateFields();

                if (fieldsEmpty == false)
                {
                    return;
                }

                if (CustomMessageBox.Show("¿Seguro desea modificar la unidad de medida?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
                    {
                        Id = DataUnitOfMeasurements.Id,
                        Name = txtName.Text,
                        Abbreviation = txtAbbreviation.Text,
                        ModificationAt = DateTime.Now,
                        oUsersModification = new EUsers() { Id = CurrentUser.oUser.Id }
                    };

                    bool Result = new BUnitOfmeasurements().Edit(unitOfMeasurement, out Message);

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

        private void FormNewUnitOfMeasurements_FormClosing(object sender, FormClosingEventArgs e)
        {
            FnCloseForm();
        }

        private void FormNewUnitOfMeasurements_Load(object sender, EventArgs e)
        {
            FnValidateFormOpen();
        }
    }
}
