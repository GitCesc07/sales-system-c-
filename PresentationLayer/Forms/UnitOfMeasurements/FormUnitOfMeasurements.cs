using BusinessLayer;
using EntitiesLayer;
using PresentationLayer.Class;
using PresentationLayer.Components;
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
        public FormUnitOfMeasurements(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();
        }
        #region Load data databse
        private void FnLoadUnitOfMeasurements()
        {
            List<EUnitOfMeasurement> ListUnitOfMeasurements = new BUnitOfmeasurements().ListUnitOfMeasurements();

            if (ListUnitOfMeasurements.Count > 0)
            {
                dataGridViewBrands.Rows.Clear();
                foreach (EUnitOfMeasurement item in ListUnitOfMeasurements)
                {
                    dataGridViewBrands.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.Abbreviation,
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
        private void DeleteBrand(int idBrand)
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
            dataGridViewBrands.Columns.Add(button);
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
                EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
                {
                    Id = 0,
                    Name = "",
                    Abbreviation = ""
                };
                FnOpenNewUnitOfMeeasurement(unitOfMeasurement);
            }
        }

        private void btnNewBrand_Click(object sender, EventArgs e)
        {
            EUnitOfMeasurement unitOfMeasurement = new EUnitOfMeasurement()
            {
                Id = 0,
                Name = "",
                Abbreviation = ""
            };
            FnOpenNewUnitOfMeeasurement(unitOfMeasurement);
        }
    }
}
