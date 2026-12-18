using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Controls.Class;
using PresentationLayer.Forms.Brands;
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
    public partial class FormCategories : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        ECategories category = new ECategories()
        {
            Id = 0,
            Name = "",
            State = false
        };
        public FormCategories(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
            Rounded.PropertiesButton(btnNewCategory, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnNewCategory, 10);
        }
        #region Load data databse
        private void FnLoadCategories()
        {
            List<ECategories> ListCategories = new BCategories().ListCategories();

            if (ListCategories.Count > 0)
            {
                dataGridViewCategories.Rows.Clear();
                foreach (ECategories item in ListCategories)
                {
                    dataGridViewCategories.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.State == true ? "Activo" : "Inactivo",
                    item.CreationAt
                });
                    //dataGridViewUsers.Refresh();
                    dataGridViewCategories.Columns["Id"].Visible = false;
                }

                if (dataGridViewCategories.Columns.Contains("btnEdit") && dataGridViewCategories.Columns.Contains("btnDelete"))
                {
                    dataGridViewCategories.Columns.Remove("btnEdit");
                    dataGridViewCategories.Columns.Remove("btnDelete");
                }

                FnGenerateButtonGridView(
                    "btnEdit",
                    "Acción",
                    "Editar",
                    142, 202, 230,
                    10, 9, 8);

                FnGenerateButtonGridView(
                    "btnDelete",
                    "Acción",
                    "Eliminar",
                    238, 198, 202,
                    218, 44, 56
                    );
            }

        }
        #endregion
        #region Functions
        private void FnOpenNewCategory(ECategories category)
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
        private void DeleteCategory(int idCategory)
        {
            string Message = "";

            ECategories category = new ECategories()
            {
                Id = idCategory,
                ModificationAt = new DateTime(),
                oUsersModification = new EUsers() { Id = CurrentUser.Id }
            };

            bool Result = new BCategories().Delete(category, out Message);

            if (Result)
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                FnLoadCategories();
            }
            else
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void FnGenerateButtonGridView(string Name, string Header, string Text, int R, int G, int B, int Rtext, int GText, int BText)
        {
            var button = new DataGridViewButtonColumn
            {
                Name = Name,
                HeaderText = Header,
                Text = Text,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat
            };

            button.DefaultCellStyle.BackColor = Color.FromArgb(R, G, B);
            button.DefaultCellStyle.ForeColor = Color.FromArgb(Rtext, GText, BText);
            dataGridViewCategories.Columns.Add(button);
        }
        private void FnOnClickButtonNew(ECategories eCategories)
        {
            ECategories category = new ECategories()
            {
                Id = eCategories.Id,
                Name = eCategories.Name,
                State = eCategories.State
            };
            FnOpenNewCategory(category);
        }
        #endregion

        private void FormCategories_Load(object sender, EventArgs e)
        {
            FnLoadCategories();
        }

        private void FormCategories_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                FnOnClickButtonNew(category);
            }
        }

        private void btnNewCategory_Click(object sender, EventArgs e)
        {
            FnOnClickButtonNew(category);
        }

        private void dataGridViewCategories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar encabezados
            if (e.RowIndex < 0)
                return;

            if (dataGridViewCategories.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int id = Convert.ToInt32(dataGridViewCategories.Rows[e.RowIndex].Cells["Id"].Value);
                string nombre = dataGridViewCategories.Rows[e.RowIndex].Cells["NameCategories"].Value.ToString();

                if (CustomMessageBox.Show($"¿Seguro deseas eliminar la categoría: {nombre}?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    DeleteCategory(id);
                }
            }
            if (dataGridViewCategories.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int id = Convert.ToInt32(dataGridViewCategories.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewCategories.Rows[e.RowIndex].Cells["NameCategories"].Value.ToString();
                string state = dataGridViewCategories.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                ECategories category = new ECategories()
                {
                    Id = id,
                    Name = name,
                    State = valueState
                };

                FnOpenNewCategory(category);
            }
        }

        private void dataGridViewCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewCategories.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewCategories.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewCategories.Rows[e.RowIndex].Cells["NameCategories"].Value.ToString();
                string state = dataGridViewCategories.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                ECategories DataCategory = new ECategories()
                {
                    Id = id,
                    Name = name,
                    State = valueState
                };

                FnOpenNewCategory(DataCategory);
            }
            else
            {
                CustomMessageBox.Show("Aún no hay registros en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
