using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
using PresentationLayer.Controls.Class;
using PresentationLayer.Forms.Users;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PresentationLayer.Forms
{
    public partial class FormUsers : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        EUsers user = new EUsers()
        {
            Id = 0,
            Name = "",
            NationalID = "",
            Email = "",
            TypeUser = "",
            State = false
        };
        public FormUsers(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
            Rounded.PropertiesButton(btnNewUser, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnNewUser, 10);
        }

        #region Load data databse
        private void FnLoadUsers()
        {
            List<EUsers> ListUsers = new BUsers().ListUsersGrid();

            if (ListUsers.Count > 0)
            {
                dataGridViewUsers.Rows.Clear();
                foreach (EUsers item in ListUsers)
                {
                    dataGridViewUsers.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.NationalID,
                    item.Email,
                    item.TypeUser,
                    item.State == true ? "Activo" : "Inactivo",
                    item.CreationAt
                });
                    //dataGridViewUsers.Refresh();
                    dataGridViewUsers.Columns["Id"].Visible = false;
                }

                if (dataGridViewUsers.Columns.Contains("btnEdit") && dataGridViewUsers.Columns.Contains("btnDelete"))
                {
                    dataGridViewUsers.Columns.Remove("btnEdit");
                    dataGridViewUsers.Columns.Remove("btnDelete");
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
        private void FnOpenNewUser(EUsers user)
        {
            using (var frm = new FormNewUser(CurrentUser, user))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadUsers();
                }
            }
        }
        private void DeleteUser(int idUser)
        {
            string Message = "";

            EUsers user = new EUsers()
            {
                Id = idUser,
                ModificationAt = new DateTime(),
                oUsersModification = new EUsers() { Id = CurrentUser.Id }
            };

            bool Result = new BUsers().Delete(user, out Message);

            if (Result)
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                FnLoadUsers();
            }
            else
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            dataGridViewUsers.Columns.Add(button);
        }
        private void FnOnClickButtonNew(EUsers eUsers)
        {
            EUsers user = new EUsers()
            {
                Id = eUsers.Id,
                Name = eUsers.Name,
                NationalID = eUsers.NationalID,
                Email = eUsers.Email,
                TypeUser = eUsers.TypeUser,
                State = eUsers.State
            };
            FnOpenNewUser(user);
        }
        #endregion
        private void btnNewUser_Click(object sender, EventArgs e)
        {
            FnOnClickButtonNew(user);
        }

        private void FormUsers_Load(object sender, EventArgs e)
        {
            FnLoadUsers();
        }

        private void FormUsers_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                FnOnClickButtonNew(user);
            }
        }

        private void dataGridViewUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridViewUsers.Columns[e.ColumnIndex].Name == "State" && e.Value != null)
            {
                if (e.Value.ToString() == "Activo")
                {
                    e.CellStyle.ForeColor = Color.Teal;
                }
                else
                {
                    e.CellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar encabezados
            if (e.RowIndex < 0)
                return;

            if (dataGridViewUsers.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int id = Convert.ToInt32(dataGridViewUsers.Rows[e.RowIndex].Cells["Id"].Value);
                string nombre = dataGridViewUsers.Rows[e.RowIndex].Cells["NameUsers"].Value.ToString();

                if (CustomMessageBox.Show($"¿Seguro deseas eliminar el usuario: {nombre}?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    DeleteUser(id);
                }
            }
            if (dataGridViewUsers.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int id = Convert.ToInt32(dataGridViewUsers.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewUsers.Rows[e.RowIndex].Cells["NameUsers"].Value.ToString();
                string nationalId = dataGridViewUsers.Rows[e.RowIndex].Cells["NationalID"].Value.ToString();
                string email = dataGridViewUsers.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                string typeUser = dataGridViewUsers.Rows[e.RowIndex].Cells["TypeUser"].Value.ToString();
                string state = dataGridViewUsers.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                EUsers DataUser = new EUsers()
                {
                    Id = id,
                    Name = name,
                    NationalID = nationalId,
                    Email = email,
                    TypeUser = typeUser,
                    State = valueState
                };

                FnOnClickButtonNew(DataUser);
            }
        }

        private void dataGridViewUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewUsers.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewUsers.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewUsers.Rows[e.RowIndex].Cells["NameUsers"].Value.ToString();
                string nationalId = dataGridViewUsers.Rows[e.RowIndex].Cells["NationalID"].Value.ToString();
                string email = dataGridViewUsers.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                string typeUser = dataGridViewUsers.Rows[e.RowIndex].Cells["TypeUser"].Value.ToString();
                string state = dataGridViewUsers.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool valueState = state == "Activo" ? true : false;

                EUsers DataUser = new EUsers()
                {
                    Id = id,
                    Name = name,
                    NationalID = nationalId,
                    Email = email,
                    TypeUser = typeUser,
                    State = valueState
                };

                FnOnClickButtonNew(DataUser);
            }
            else
            {
                CustomMessageBox.Show("Aún no hay registros en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
