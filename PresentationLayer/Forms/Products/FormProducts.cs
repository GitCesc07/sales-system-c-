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

namespace PresentationLayer.Forms.Products
{
    public partial class FormProducts : System.Windows.Forms.Form
    {
        public static EPermissions CurrentUser;
        EProducts product = new EProducts()
        {
            Id = 0,
            BarCode = "",
            Name = "",
            PurchasePrice = 0,
            AveragePrice = 0,
            MinimumQuantity = 0,
            MaximumQuantity = 0,
            State = false,
            Expiration = false,
            DueDate = new DateTime(),
            Image = "",
            Price1 = 0,
            Utility1 = 0,
            Price2 = 0,
            Utility2 = 0,
            Price3 = 0,
            Utility3 = 0,
            Price4 = 0,
            Utility4 = 0
        };
        public FormProducts(EPermissions Users)
        {
            CurrentUser = Users;
            InitializeComponent();

            Rounded.PropertiesButton(btnNewProduct, 0, false, 144, 202, 249, Color.Black);
            Rounded.SetRounded(btnNewProduct, 10);
        }
        #region Load data databse
        private void FnLoadProducts()
        {
            List<EProducts> Listproducts = new BProducts().ListProducts();

            if (Listproducts.Count > 0)
            {
                dataGridViewproducts.Rows.Clear();
                foreach (EProducts item in Listproducts)
                {
                    dataGridViewproducts.Rows.Add(new object[] {
                        item.Id,
                    item.Name,
                    item.MinimumQuantity,
                    item.MaximumQuantity,
                    item.State == true ? "Activo" : "Inactivo",
                    item.Expiration,
                    item.DueDate,
                    item.Image,
                    item.oBrands.Name,
                    item.oCategories.Name,
                    item.oUnitOfMeasurement.Name,
                    item.oStore.Name,
                    item.CreationAt
                });
                    //dataGridViewUsers.Refresh();
                    dataGridViewproducts.Columns["Id"].Visible = false;
                }

                if (dataGridViewproducts.Columns.Contains("btnEdit") && dataGridViewproducts.Columns.Contains("btnDelete"))
                {
                    dataGridViewproducts.Columns.Remove("btnEdit");
                    dataGridViewproducts.Columns.Remove("btnDelete");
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
        private void FnOpenNewProduct(EProducts product)
        {
            using (var frm = new FormNewProduct(CurrentUser, product))
            {
                DialogResult resultado = CustomeOpenFormChild.OpenModal(frm, this);

                if (resultado == DialogResult.OK)
                {
                    FnLoadProducts();
                }
            }
        }
        private void DeleteProduct(int idBrand)
        {
            string Message = "";

            EProducts product = new EProducts()
            {
                Id = idBrand,
                ModificationAt = new DateTime(),
                oUsersModification = new EUsers() { Id = CurrentUser.Id }
            };

            bool Result = new BProducts().Delete(product, out Message);

            if (Result)
            {
                CustomMessageBox.Show(Message, ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Information);
                FnLoadProducts();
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
            dataGridViewproducts.Columns.Add(button);
        }
        private void FnOnClicButtonNew(EProducts eProducts)
        {
            EProducts product = new EProducts()
            {
                Id = eProducts.Id,
                BarCode = eProducts.BarCode,
                Name = eProducts.Name,
                PurchasePrice = eProducts.PurchasePrice,
                AveragePrice = eProducts.AveragePrice,
                MinimumQuantity = eProducts.MinimumQuantity,
                MaximumQuantity = eProducts.MaximumQuantity,
                State = eProducts.State,
                Expiration = eProducts.Expiration,
                DueDate = eProducts.DueDate,
                Image = eProducts.Image,
                Price1 = eProducts.Price1,
                Utility1 = eProducts.Utility1,
                Price2 = eProducts.Price2,
                Utility2 = eProducts.Utility2,
                Price3 = eProducts.Price3,
                Utility3 = eProducts.Utility3,
                Price4 = eProducts.Price4,
                Utility4 = eProducts.Utility4,
                CreationAt = eProducts.CreationAt,
                oBrands = eProducts.oBrands,
                oCategories = eProducts.oCategories,
                oUnitOfMeasurement = eProducts.oUnitOfMeasurement,
                oStore = eProducts.oStore
            };

            FnOpenNewProduct(product);
        }
        #endregion

        private void FormProducts_Load(object sender, EventArgs e)
        {
            FnLoadProducts();
        }

        private void FormProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.N)
            {
                e.SuppressKeyPress = true;
                FnOnClicButtonNew(product);
            }
        }

        private void btnNewProduct_Click(object sender, EventArgs e)
        {
            FnOnClicButtonNew(product);
        }

        private void dataGridViewproducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Evitar encabezados
            if (e.RowIndex < 0)
                return;

            if (dataGridViewproducts.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int id = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["Id"].Value);
                string nombre = dataGridViewproducts.Rows[e.RowIndex].Cells["NameBrands"].Value.ToString();

                if (CustomMessageBox.Show($"¿Seguro deseas eliminar la marca: {nombre}?", ClassRepeat.MessageShow, MessageBoxButtons.YesNo, MessageBoxIcon.Question, this) == DialogResult.Yes)
                {
                    DeleteProduct(id);
                }
            }
            if (dataGridViewproducts.Columns[e.ColumnIndex].Name == "btnEdit")
            {
                int id = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewproducts.Rows[e.RowIndex].Cells["NameProducts"].Value.ToString();
                string barcode = dataGridViewproducts.Rows[e.RowIndex].Cells["BarCode"].Value.ToString();
                decimal purchasePrice = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["PurchasePrice"].Value.ToString());
                decimal averagePrice = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["AveragePrice"].Value.ToString());
                int minimumQuantity = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["MinimumQuantity"].Value.ToString());
                int maximumQuantity = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["MaximumQuantity"].Value.ToString());
                string state = dataGridViewproducts.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool expiration = Convert.ToBoolean(dataGridViewproducts.Rows[e.RowIndex].Cells["Expiration"].Value.ToString());
                DateTime dueDate = Convert.ToDateTime(dataGridViewproducts.Rows[e.RowIndex].Cells["DueDate"].Value.ToString());
                string image = dataGridViewproducts.Rows[e.RowIndex].Cells["Image"].Value.ToString();
                decimal price1 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price1"].Value.ToString());
                decimal utiliy1 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility1"].Value.ToString());
                decimal price2 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price2"].Value.ToString());
                decimal utiliy2 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility2"].Value.ToString());
                decimal price3 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price3"].Value.ToString());
                decimal utiliy3 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility3"].Value.ToString());
                decimal price4 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price4"].Value.ToString());
                decimal utiliy4 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility4"].Value.ToString());
                int brandId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["BrandId"].Value.ToString());
                int categoryId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["CategoryId"].Value.ToString());
                int unitOfMeasurementId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["UnitOfMeasurementId"].Value.ToString());
                int storeId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["StoreId"].Value.ToString());
                bool valueState = state == "Activo" ? true : false;

                EProducts Dataproduct = new EProducts()
                {
                    Id = id,
                    BarCode = barcode,
                    Name = name,
                    PurchasePrice = purchasePrice,
                    AveragePrice = averagePrice,
                    MinimumQuantity = minimumQuantity,
                    MaximumQuantity = maximumQuantity,
                    State = valueState,
                    Expiration = expiration,
                    DueDate = dueDate,
                    Image = image,
                    Price1 = price1,
                    Utility1 = utiliy1,
                    Price2 = price2,
                    Utility2 = utiliy2,
                    Price3 = price3,
                    Utility3 = utiliy3,
                    Price4 = price4,
                    Utility4 = utiliy4,
                    oBrands = new EBrands() { Id = brandId },
                    oCategories = new ECategories() { Id = categoryId },
                    oUnitOfMeasurement = new EUnitOfMeasurement() { Id = unitOfMeasurementId },
                    oStore = new EStore() { Id = storeId },
                };

                FnOpenNewProduct(Dataproduct);
            }
        }

        private void dataGridViewproducts_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewproducts.Rows.Count > 0)
            {
                int id = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["Id"].Value);
                string name = dataGridViewproducts.Rows[e.RowIndex].Cells["NameProducts"].Value.ToString();
                string barcode = dataGridViewproducts.Rows[e.RowIndex].Cells["BarCode"].Value.ToString();
                decimal purchasePrice = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["PurchasePrice"].Value.ToString());
                decimal averagePrice = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["AveragePrice"].Value.ToString());
                int minimumQuantity = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["MinimumQuantity"].Value.ToString());
                int maximumQuantity = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["MaximumQuantity"].Value.ToString());
                string state = dataGridViewproducts.Rows[e.RowIndex].Cells["State"].Value.ToString();
                bool expiration = Convert.ToBoolean(dataGridViewproducts.Rows[e.RowIndex].Cells["Expiration"].Value.ToString());
                DateTime dueDate = Convert.ToDateTime(dataGridViewproducts.Rows[e.RowIndex].Cells["DueDate"].Value.ToString());
                string image = dataGridViewproducts.Rows[e.RowIndex].Cells["Image"].Value.ToString();
                decimal price1 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price1"].Value.ToString());
                decimal utiliy1 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility1"].Value.ToString());
                decimal price2 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price2"].Value.ToString());
                decimal utiliy2 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility2"].Value.ToString());
                decimal price3 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price3"].Value.ToString());
                decimal utiliy3 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility3"].Value.ToString());
                decimal price4 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Price4"].Value.ToString());
                decimal utiliy4 = Convert.ToDecimal(dataGridViewproducts.Rows[e.RowIndex].Cells["Utility4"].Value.ToString());
                int brandId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["BrandId"].Value.ToString());
                int categoryId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["CategoryId"].Value.ToString());
                int unitOfMeasurementId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["UnitOfMeasurementId"].Value.ToString());
                int storeId = Convert.ToInt32(dataGridViewproducts.Rows[e.RowIndex].Cells["StoreId"].Value.ToString());
                bool valueState = state == "Activo" ? true : false;

                EProducts Dataproduct = new EProducts()
                {
                    Id = id,
                    BarCode = barcode,
                    Name = name,
                    PurchasePrice = purchasePrice,
                    AveragePrice = averagePrice,
                    MinimumQuantity = minimumQuantity,
                    MaximumQuantity = maximumQuantity,
                    State = valueState,
                    Expiration = expiration,
                    DueDate = dueDate,
                    Image = image,
                    Price1 = price1,
                    Utility1 = utiliy1,
                    Price2 = price2,
                    Utility2 = utiliy2,
                    Price3 = price3,
                    Utility3 = utiliy3,
                    Price4 = price4,
                    Utility4 = utiliy4,
                    oBrands = new EBrands() { Id = brandId },
                    oCategories = new ECategories() { Id = categoryId },
                    oUnitOfMeasurement = new EUnitOfMeasurement() { Id = unitOfMeasurementId },
                    oStore = new EStore() { Id = storeId },
                };

                FnOpenNewProduct(Dataproduct);
            }
            else
            {
                CustomMessageBox.Show("Aún no hay registros en la base de datos", ClassRepeat.MessageShow, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
