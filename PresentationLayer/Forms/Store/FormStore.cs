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

namespace PresentationLayer.Forms.Store
{
    public partial class FormStore : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        EStore store = new EStore()
        {
            Id = 0,
            Name = "",
            State = false
        };
        public FormStore(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
            Rounded.PropertiesButton(btnNewStore, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnNewStore, 10);
        }
        #region Load data databse
        private void FnLoadStore()
        {
            List<EStore> ListStore = new BStore().ListStore();

            if (ListStore.Count > 0)
            {
                dataGridViewStore.Rows.Clear();
                foreach (EStore item in ListStore)
                {
                    dataGridViewStore.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.State == true ? "Activo" : "Inactivo",
                    item.CreationAt
                });
                    dataGridViewStore.Columns["Id"].Visible = false;
                }

                if (dataGridViewStore.Columns.Contains("btnEdit") && dataGridViewStore.Columns.Contains("btnDelete"))
                {
                    dataGridViewStore.Columns.Remove("btnEdit");
                    dataGridViewStore.Columns.Remove("btnDelete");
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
        private void FnOpenNewStore(EStore store)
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
        private void DeleteStore(int idCategory)
        {
            string Message = "";

            EStore store = new EStore()
            {
                Id = idCategory,
                ModificationAt = new DateTime(),
                oUsersModification = new EUsers() { Id = CurrentUser.Id }
            };

            bool Result = new BStore().Delete(store, out Message);

            if (Result)
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                FnLoadStore();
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
            dataGridViewStore.Columns.Add(button);
        }
        private void FnOnClickButtonNew(EStore eStore)
        {
            EStore store = new EStore()
            {
                Id = eStore.Id,
                Name = eStore.Name,
                State = eStore.State
            };
            FnOpenNewStore(store);
        }
        #endregion

        private void FormStore_Load(object sender, EventArgs e)
        {
            FnLoadStore();
        }

        private void FormStore_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                FnOnClickButtonNew(store);
            }
        }

        private void btnNewStore_Click(object sender, EventArgs e)
        {
            FnOnClickButtonNew(store);
        }

        private void dataGridViewStore_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar encabezados
            if (e.RowIndex < 0)
                return;

            if (dataGridViewStore.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int id = Convert.ToInt32(dataGridViewStore.Rows[e.RowIndex].Cells["Id"].Value);
                string nombre = dataGridViewStore.Rows[e.RowIndex].Cells["NameStore"].Value.ToString();

                if (CustomMessageBox.Show($"¿Seguro deseas eliminar la tienda: {nombre}?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    DeleteStore(id);
                }
            }
            if (dataGridViewStore.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int id = Convert.ToInt32(dataGridViewStore.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewStore.Rows[e.RowIndex].Cells["NameStore"].Value.ToString();
                string state = dataGridViewStore.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                EStore DataStore = new EStore()
                {
                    Id = id,
                    Name = name,
                    State = valueState
                };

                FnOnClickButtonNew(DataStore);
            }
        }

        private void dataGridViewStore_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewStore.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewStore.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewStore.Rows[e.RowIndex].Cells["NameStore"].Value.ToString();
                string state = dataGridViewStore.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                EStore DataStore = new EStore()
                {
                    Id = id,
                    Name = name,
                    State = valueState
                };

                FnOnClickButtonNew(DataStore);
            }
            else
            {
                CustomMessageBox.Show("Aún no hay registros en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
