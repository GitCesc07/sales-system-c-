using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class DProducts
    {
        public List<EProducts> ListProducts()
        {
            List<EProducts> List = new List<EProducts>();
            using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.Id, p.BarCode, p.Name, p.PurchasePrice, p.AveragePrice, p.MinimumQuantity, p.MaximumQuantity,");
                    query.AppendLine("p.State, p.Expiration, p.DueDate, p.Image, p.Price1, p.Utility1, Price2, p.Utility2,");
                    query.AppendLine("p.Price3, p.Utility3, Price4, p.Utility4, p.CreationAt, p.CreatorUser, ");
                    query.AppendLine("p.BrandId, b.Name AS NameBrand, p.CategoryId, c.Name AS NameCategory, p.UnitOfMeasurementId, uom.Name AS NameUnitOfMeasurement, p.StoreId, s.Name AS NameStore");
                    query.AppendLine("FROM Products p INNER JOIN Brands b ON b.Id =p.BrandId");
                    query.AppendLine("INNER JOIN Categories c ON C.Id=P.CategoryId INNER JOIN");
                    query.AppendLine("UnitOfMeasurement uom ON uom.Id=p.UnitOfMeasurementId INNER JOIN");
                    query.AppendLine("Store s ON s.Id = p.StoreId");

                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), connection);
                    sqlCommand.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            EProducts products = new EProducts()
                            {
                                Id = Convert.ToInt32(sqlDataReader["Id"]),
                                BarCode = sqlDataReader["BarCode"].ToString(),
                                Name = sqlDataReader["Name"].ToString(),
                                PurchasePrice = Convert.ToDecimal(sqlDataReader["PurchasePrice"]),
                                AveragePrice = Convert.ToDecimal(sqlDataReader["AveragePrice"]),
                                MinimumQuantity = Convert.ToInt32(sqlDataReader["MinimumQuantity"]),
                                MaximumQuantity = Convert.ToInt32(sqlDataReader["MaximumQuantity"]),
                                State = Convert.ToBoolean(sqlDataReader["State"]),
                                Expiration = Convert.ToBoolean(sqlDataReader["Expiration"]),
                                DueDate = Convert.ToDateTime(sqlDataReader["DueDate"]),
                                Image = sqlDataReader["DueDate"].ToString(),
                                Price1 = Convert.ToInt32(sqlDataReader["Price1"]),
                                Utility1 = Convert.ToInt32(sqlDataReader["Utility1"]),
                                Price2 = Convert.ToInt32(sqlDataReader["Price2"]),
                                Utility2 = Convert.ToInt32(sqlDataReader["Utility2"]),
                                Price3 = Convert.ToInt32(sqlDataReader["Price3"]),
                                Utility3 = Convert.ToInt32(sqlDataReader["Utility3"]),
                                Price4 = Convert.ToInt32(sqlDataReader["Price4"]),
                                Utility4 = Convert.ToInt32(sqlDataReader["Utility4"]),
                                CreationAt = Convert.ToDateTime(sqlDataReader["CreationAt"]),
                                oBrands = new EBrands() { Id = Convert.ToInt32(sqlDataReader["BrandId"]), Name = sqlDataReader["NameBrand"].ToString() },
                                oCategories = new ECategories() { Id = Convert.ToInt32(sqlDataReader["CategoryId"]), Name = sqlDataReader["NameCategory"].ToString() },
                                oUnitOfMeasurement = new EUnitOfMeasurement() { Id = Convert.ToInt32(sqlDataReader["UnitOfMeasurementId"]), Name = sqlDataReader["NameUnitOfMeasurement"].ToString() },
                                oStore = new EStore() { Id = Convert.ToInt32(sqlDataReader["StoreId"]), Name = sqlDataReader["NameStore"].ToString() },
                            };
                        }
                    }

                }
                catch (Exception)
                {
                    List = new List<EProducts>();
                }
                return List;
            }
        }
        public int Create(EProducts products, out string Message)
        {
            Message = "";
            int IdGenerate = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertProduct", connection);
                    sqlCommand.Parameters.AddWithValue("BarCode", products.BarCode);
                    sqlCommand.Parameters.AddWithValue("Name", products.Name);
                    sqlCommand.Parameters.AddWithValue("AveragePrice", products.AveragePrice);
                    sqlCommand.Parameters.AddWithValue("MinimumQuantity", products.MinimumQuantity);
                    sqlCommand.Parameters.AddWithValue("MaximumQuantity", products.MaximumQuantity);
                    sqlCommand.Parameters.AddWithValue("State", products.State);
                    sqlCommand.Parameters.AddWithValue("Expiration", products.Expiration);
                    sqlCommand.Parameters.AddWithValue("DueDate", products.DueDate);
                    sqlCommand.Parameters.AddWithValue("Image", products.Image);
                    sqlCommand.Parameters.AddWithValue("Price1", products.Price1);
                    sqlCommand.Parameters.AddWithValue("Utility1", products.Utility1);
                    sqlCommand.Parameters.AddWithValue("Price2", products.Price2);
                    sqlCommand.Parameters.AddWithValue("Utility2", products.Utility2);
                    sqlCommand.Parameters.AddWithValue("Price3", products.Price3);
                    sqlCommand.Parameters.AddWithValue("Utility3", products.Utility3);
                    sqlCommand.Parameters.AddWithValue("Price4", products.Price4);
                    sqlCommand.Parameters.AddWithValue("Utility4", products.Utility4);
                    sqlCommand.Parameters.AddWithValue("CreationAt", products.CreationAt);
                    sqlCommand.Parameters.AddWithValue("BrandId", products.oBrands.Id);
                    sqlCommand.Parameters.AddWithValue("CategoryId", products.oCategories.Id);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementId", products.oUnitOfMeasurement.Id);
                    sqlCommand.Parameters.AddWithValue("StoreId", products.oStore.Id);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", products.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdGenerate = 0;
                Message = ex.Message;
            }

            return IdGenerate;
        }
        public bool Edit(EProducts products, out string Message)
        {
            Message = "";
            bool Result = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateProduct", connection);
                    sqlCommand.Parameters.AddWithValue("Id", products.Id);
                    sqlCommand.Parameters.AddWithValue("BarCode", products.BarCode);
                    sqlCommand.Parameters.AddWithValue("Name", products.Name);
                    sqlCommand.Parameters.AddWithValue("AveragePrice", products.AveragePrice);
                    sqlCommand.Parameters.AddWithValue("MinimumQuantity", products.MinimumQuantity);
                    sqlCommand.Parameters.AddWithValue("MaximumQuantity", products.MaximumQuantity);
                    sqlCommand.Parameters.AddWithValue("State", products.State);
                    sqlCommand.Parameters.AddWithValue("Expiration", products.Expiration);
                    sqlCommand.Parameters.AddWithValue("DueDate", products.DueDate);
                    sqlCommand.Parameters.AddWithValue("Image", products.Image);
                    sqlCommand.Parameters.AddWithValue("Price1", products.Price1);
                    sqlCommand.Parameters.AddWithValue("Utility1", products.Utility1);
                    sqlCommand.Parameters.AddWithValue("Price2", products.Price2);
                    sqlCommand.Parameters.AddWithValue("Utility2", products.Utility2);
                    sqlCommand.Parameters.AddWithValue("Price3", products.Price3);
                    sqlCommand.Parameters.AddWithValue("Utility3", products.Utility3);
                    sqlCommand.Parameters.AddWithValue("Price4", products.Price4);
                    sqlCommand.Parameters.AddWithValue("Utility4", products.Utility4);
                    sqlCommand.Parameters.AddWithValue("CreationAt", products.CreationAt);
                    sqlCommand.Parameters.AddWithValue("BrandId", products.oBrands.Id);
                    sqlCommand.Parameters.AddWithValue("CategoryId", products.oCategories.Id);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementId", products.oUnitOfMeasurement.Id);
                    sqlCommand.Parameters.AddWithValue("StoreId", products.oStore.Id);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", products.oUsersModification.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    Result = Convert.ToBoolean(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                Result = false;
                Message = ex.Message;
            }

            return Result;
        }
        public bool Delete(EProducts products, out string Message)
        {
            Message = "";
            bool Result = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteproduct", connection);
                    sqlCommand.Parameters.AddWithValue("Id", products.Id);                    
                    sqlCommand.Parameters.Add("Result", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    Result = Convert.ToBoolean(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                Result = false;
                Message = ex.Message;
            }

            return Result;
        }
    }
}
