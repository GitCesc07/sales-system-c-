using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Controls.Class;
using PresentationLayer.Forms.Users;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Forms.Brands
{
    public partial class FormBrands : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        EBrands brand = new EBrands()
        {
            Id = 0,
            Name = "",
            State = false
        };
        public FormBrands(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
            Rounded.PropertiesButton(btnNewBrand, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnNewBrand, 10);
        }
        #region Load data databse
        private void FnLoadBrands()
        {
            List<EBrands> ListBrands = new BBrands().ListBrands();

            if (ListBrands.Count > 0)
            {
                dataGridViewBrands.Rows.Clear();
                foreach (EBrands item in ListBrands)
                {
                    dataGridViewBrands.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.State == true ? "Activo" : "Inactivo",
                    item.CreationAt
                });
                    //dataGridViewUsers.Refresh();
                    dataGridViewBrands.Columns["Id"].Visible = false;
                }

                if (dataGridViewBrands.Columns.Contains("btnEdit") && dataGridViewBrands.Columns.Contains("btnDelete"))
                {
                    dataGridViewBrands.Columns.Remove("btnEdit");
                    dataGridViewBrands.Columns.Remove("btnDelete");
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
        private void FnOpenNewBrand(EBrands brand)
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
        private void DeleteBrand(int idBrand)
        {
            string Message = "";

            EBrands brand = new EBrands()
            {
                Id = idBrand,
                ModificationAt = new DateTime(),
                oUsersModification = new EUsers() { Id = CurrentUser.Id }
            };

            bool Result = new BBrands().Delete(brand, out Message);

            if (Result)
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                FnLoadBrands();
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
            dataGridViewBrands.Columns.Add(button);
        }
        private void FnOnClicButtonNew(EBrands eBrands)
        {
            EBrands brand = new EBrands()
            {
                Id = eBrands.Id,
                Name = eBrands.Name,
                State = eBrands.State
            };

            FnOpenNewBrand(brand);
        }
        #endregion

        private void FormBrands_Load(object sender, EventArgs e)
        {
            FnLoadBrands();
        }

        private void FormBrands_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                FnOnClicButtonNew(brand);
            }
        }

        private void btnNewBrand_Click(object sender, EventArgs e)
        {
            FnOnClicButtonNew(brand);
        }

        private void dataGridViewBrands_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar encabezados
            if (e.RowIndex < 0)
                return;

            if (dataGridViewBrands.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int id = Convert.ToInt32(dataGridViewBrands.Rows[e.RowIndex].Cells["Id"].Value);
                string nombre = dataGridViewBrands.Rows[e.RowIndex].Cells["NameBrands"].Value.ToString();

                if (CustomMessageBox.Show($"¿Seguro deseas eliminar la marca: {nombre}?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    DeleteBrand(id);
                }
            }
            if (dataGridViewBrands.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int id = Convert.ToInt32(dataGridViewBrands.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewBrands.Rows[e.RowIndex].Cells["NameBrands"].Value.ToString();
                string state = dataGridViewBrands.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                EBrands brand = new EBrands()
                {
                    Id = id,
                    Name = name,
                    State = valueState
                };

                FnOpenNewBrand(brand);
            }
        }

        private void dataGridViewBrands_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewBrands.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewBrands.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewBrands.Rows[e.RowIndex].Cells["NameBrands"].Value.ToString();
                string state = dataGridViewBrands.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                EBrands DataBrand = new EBrands()
                {
                    Id = id,
                    Name = name,
                    State = valueState
                };

                FnOpenNewBrand(DataBrand);
            }
            else
            {
                CustomMessageBox.Show("Aún no hay registros en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
