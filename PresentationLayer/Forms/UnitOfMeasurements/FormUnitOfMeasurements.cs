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

namespace PresentationLayer.Forms.UnitOfMeasurements
{
    public partial class FormUnitOfMeasurements : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
        {
            Id = 0,
            Name = "",
            Abbreviation = ""
        };
        public FormUnitOfMeasurements(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();

            Rounded.PropertiesButton(btnNewUnitOfMeasurements, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnNewUnitOfMeasurements, 10);
        }
        #region Load data databse
        private void FnLoadUnitOfMeasurements()
        {
            List<EUnitOfMeasurement> ListUnitOfMeasurements = new BUnitOfmeasurements().ListUnitOfMeasurements();

            if (ListUnitOfMeasurements.Count > 0)
            {
                dataGridViewUnitOfMeasurements.Rows.Clear();
                foreach (EUnitOfMeasurement item in ListUnitOfMeasurements)
                {
                    dataGridViewUnitOfMeasurements.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.Abbreviation,
                    item.CreationAt
                });
                    //dataGridViewUsers.Refresh();
                    dataGridViewUnitOfMeasurements.Columns["Id"].Visible = false;
                }

                if (dataGridViewUnitOfMeasurements.Columns.Contains("btnEdit") && dataGridViewUnitOfMeasurements.Columns.Contains("btnDelete"))
                {
                    dataGridViewUnitOfMeasurements.Columns.Remove("btnEdit");
                    dataGridViewUnitOfMeasurements.Columns.Remove("btnDelete");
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
        private void FnOpenNewUnitOfMeeasurement(EUnitOfMeasurement unitOfMeasurement)
        {
            using (var frm = new FormNewUnitOfMeasurements(CurrentUser, unitOfMeasurement))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadUnitOfMeasurements();
                }
            }
        }
        private void DeleteUnitOfMeasurements(int idBrand)
        {
            string Message = "";

            EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
            {
                Id = idBrand,
                ModificationAt = new DateTime(),
                oUsersModification = new EUsers() { Id = CurrentUser.Id }
            };

            bool Result = new BUnitOfmeasurements().Delete(unitOfMeasurement, out Message);

            if (Result)
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                FnLoadUnitOfMeasurements();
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
            dataGridViewUnitOfMeasurements.Columns.Add(button);
        }
        private void FnOnClickButtonNew(EUnitOfMeasurement eUnitOfMeasurement)
        {
            EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
            {
                Id = eUnitOfMeasurement.Id,
                Name = eUnitOfMeasurement.Name,
                Abbreviation = eUnitOfMeasurement.Abbreviation
            };
            FnOpenNewUnitOfMeeasurement(unitOfMeasurement);
        }
        #endregion

        private void FormUnitOfMeasurements_Load(object sender, EventArgs e)
        {
            FnLoadUnitOfMeasurements();
        }

        private void FormUnitOfMeasurements_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                FnOnClickButtonNew(unitOfMeasurement);
            }
        }

        private void btnNewBrand_Click(object sender, EventArgs e)
        {
            FnOnClickButtonNew(unitOfMeasurement);
        }

        private void dataGridViewBrands_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar encabezados
            if (e.RowIndex < 0)
                return;

            if (dataGridViewUnitOfMeasurements.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int id = Convert.ToInt32(dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["Id"].Value);
                string nombre = dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["NameBrands"].Value.ToString();

                if (CustomMessageBox.Show($"¿Seguro deseas eliminar la marca: {nombre}?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    DeleteUnitOfMeasurements(id);
                }
            }
            if (dataGridViewUnitOfMeasurements.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int id = Convert.ToInt32(dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["NameUnitOfMeasurement"].Value.ToString();
                string abbreviature = dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["Abbreviation"].Value.ToString();

                EUnitOfMeasurement DataUnitOfMeasurements = new EUnitOfMeasurement()
                {
                    Id = id,
                    Name = name,
                    Abbreviation = abbreviature
                };

                FnOpenNewUnitOfMeeasurement(DataUnitOfMeasurements);
            }
        }

        private void dataGridViewUnitOfMeasurements_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewUnitOfMeasurements.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["NameUnitOfMeasurement"].Value.ToString();
                string abbreviature = dataGridViewUnitOfMeasurements.Rows[e.RowIndex].Cells["State"].Value.ToString();

                EUnitOfMeasurement DataUnitOfMeasurements = new EUnitOfMeasurement()
                {
                    Id = id,
                    Name = name,
                    Abbreviation = abbreviature
                };

                FnOpenNewUnitOfMeeasurement(DataUnitOfMeasurements);
            }
            else
            {
                CustomMessageBox.Show("Aún no hay registros en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
