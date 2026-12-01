using EntitiesLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

namespace DataLayer
{
    public class DUsers
    {
        public List<EPermissions> ListUsers()
        {
            List<EPermissions> List = new List<EPermissions>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.CompanyView, p.CompanyCreate, p.CompanyUpdate,");
                    query.AppendLine("p.UsersView, p.UsersCreate, p.UsersUpdate, p.UsersDelete,");
                    query.AppendLine("p.BrandsView, p.BrandsCreate, p.BrandsUpdate, p.BrandsDelete,");
                    query.AppendLine("p.CategoriesView, p.CategoriesCreate, p.CategoriesUpdate, p.CategoriesDelete,");
                    query.AppendLine("p.StoreView, p.StoreCreate, p.StoreUpdate, p.StoreDelete,");
                    query.AppendLine("p.UnitOfMeasurementView, p.UnitOfMeasurementCreate, p.UnitOfMeasurementUpdate, p.UnitOfMeasurementDelete,");
                    query.AppendLine("p.MethodPaymentView, p.MethodPaymentCreate, p.MethodPaymentUpdate, p.MethodPaymentDelete,");
                    query.AppendLine("p.DollarExchangeRateView, p.DollarExchangeRateCreate, p.DollarExchangeRateUpdate, p.DollarExchangeRateDelete,");
                    query.AppendLine("p.ProductsView, p.ProductsCreate, p.ProductsUpdate, p.ProductsDelete,");
                    query.AppendLine("p.SuppliersView, p.SuppliersCreate, p.SuppliersUpdate, p.SuppliersDelete, p.SuppliersReport,");
                    query.AppendLine("p.CustomersView, p.CustomersCreate, p.CustomersUpdate, p.CustomersDelete, p.CustomersReport,");
                    query.AppendLine("p.BuysView,");
                    query.AppendLine("p.BuysCreate, p.BuysUpdate, p.BuysDelete, p.BuysReport,");
                    query.AppendLine("p.SalesView, p.SalesCreate, p.SalesUpdate, p.SalesDelete, p.SalesReport,");
                    query.AppendLine("p.InventoryView, p.InventoryCreate, p.InventoryUpdate, p.InventoryDelete, p.InventoryReport,");
                    query.AppendLine("p.KardexView, p.KardexReport,");
                    query.AppendLine("p.BalanceSuppliersView, p.BalanceSuppliersCreate, p.BalanceSuppliersUpdate, p.BalanceSuppliersDelete, p.BalanceSuppliersReport,");
                    query.AppendLine("p.BalanceCustomersView, p.BalanceCustomersCreate, p.BalanceCustomersUpdate, p.BalanceCustomersDelete, p.BalanceCustomersReport,");
                    query.AppendLine("p.CashRegisterOpen, p.CashRegisterClose,");
                    query.AppendLine("u.Id, u.Name, u.NationalID, u.Email, u.Password, u.TypeUser, u.State");
                    query.AppendLine("FROM Permissions p INNER JOIN Users u ON u.Id= p.IdUser");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new EPermissions()
                            {
                                CompanyView = Convert.ToBoolean(sqlDataReader["CompanyView"]),
                                CompanyCreate = Convert.ToBoolean(sqlDataReader["CompanyCreate"]),
                                CompanyUpdate = Convert.ToBoolean(sqlDataReader["CompanyUpdate"]),
                                UsersView = Convert.ToBoolean(sqlDataReader["UsersView"]),
                                UsersCreate = Convert.ToBoolean(sqlDataReader["UsersCreate"]),
                                UsersUpdate = Convert.ToBoolean(sqlDataReader["UsersUpdate"]),
                                UsersDelete = Convert.ToBoolean(sqlDataReader["UsersDelete"]),
                                BrandsView = Convert.ToBoolean(sqlDataReader["BrandsView"]),
                                BrandsCreate = Convert.ToBoolean(sqlDataReader["BrandsCreate"]),
                                BrandsUpdate = Convert.ToBoolean(sqlDataReader["BrandsUpdate"]),
                                BrandsDelete = Convert.ToBoolean(sqlDataReader["BrandsDelete"]),
                                CategoriesView = Convert.ToBoolean(sqlDataReader["CategoriesView"]),
                                CategoriesCreate = Convert.ToBoolean(sqlDataReader["CategoriesCreate"]),
                                CategoriesUpdate = Convert.ToBoolean(sqlDataReader["CategoriesUpdate"]),
                                CategoriesDelete = Convert.ToBoolean(sqlDataReader["CategoriesDelete"]),
                                StoreView = Convert.ToBoolean(sqlDataReader["StoreView"]),
                                StoreCreate = Convert.ToBoolean(sqlDataReader["StoreCreate"]),
                                StoreUpdate = Convert.ToBoolean(sqlDataReader["StoreUpdate"]),
                                StoreDelete = Convert.ToBoolean(sqlDataReader["StoreDelete"]),
                                UnitOfMeasurementView = Convert.ToBoolean(sqlDataReader["UnitOfMeasurementView"]),
                                UnitOfMeasurementCreate = Convert.ToBoolean(sqlDataReader["UnitOfMeasurementCreate"]),
                                UnitOfMeasurementUpdate = Convert.ToBoolean(sqlDataReader["UnitOfMeasurementUpdate"]),
                                UnitOfMeasurementDelete = Convert.ToBoolean(sqlDataReader["UnitOfMeasurementDelete"]),
                                MethodPaymentView = Convert.ToBoolean(sqlDataReader["MethodPaymentView"]),
                                MethodPaymentCreate = Convert.ToBoolean(sqlDataReader["MethodPaymentCreate"]),
                                MethodPaymentUpdate = Convert.ToBoolean(sqlDataReader["MethodPaymentUpdate"]),
                                MethodPaymentDelete = Convert.ToBoolean(sqlDataReader["MethodPaymentDelete"]),
                                DollarExchangeRateView = Convert.ToBoolean(sqlDataReader["DollarExchangeRateView"]),
                                DollarExchangeRateCreate = Convert.ToBoolean(sqlDataReader["DollarExchangeRateCreate"]),
                                DollarExchangeRateUpdate = Convert.ToBoolean(sqlDataReader["DollarExchangeRateUpdate"]),
                                DollarExchangeRateDelete = Convert.ToBoolean(sqlDataReader["DollarExchangeRateDelete"]),
                                ProductsView = Convert.ToBoolean(sqlDataReader["ProductsView"]),
                                ProductsCreate = Convert.ToBoolean(sqlDataReader["ProductsCreate"]),
                                ProductsUpdate = Convert.ToBoolean(sqlDataReader["ProductsUpdate"]),
                                ProductsDelete = Convert.ToBoolean(sqlDataReader["ProductsDelete"]),
                                SuppliersView = Convert.ToBoolean(sqlDataReader["SuppliersView"]),
                                SuppliersCreate = Convert.ToBoolean(sqlDataReader["SuppliersCreate"]),
                                SuppliersUpdate = Convert.ToBoolean(sqlDataReader["SuppliersUpdate"]),
                                SuppliersDelete = Convert.ToBoolean(sqlDataReader["SuppliersDelete"]),
                                SuppliersReport = Convert.ToBoolean(sqlDataReader["SuppliersReport"]),
                                CustomersView = Convert.ToBoolean(sqlDataReader["CustomersView"]),
                                CustomersCreate = Convert.ToBoolean(sqlDataReader["CustomersCreate"]),
                                CustomersUpdate = Convert.ToBoolean(sqlDataReader["CustomersUpdate"]),
                                CustomersDelete = Convert.ToBoolean(sqlDataReader["CustomersDelete"]),
                                CustomersReport = Convert.ToBoolean(sqlDataReader["CustomersReport"]),
                                BuysView = Convert.ToBoolean(sqlDataReader["BuysView"]),
                                BuysCreate = Convert.ToBoolean(sqlDataReader["BuysCreate"]),
                                BuysUpdate = Convert.ToBoolean(sqlDataReader["BuysUpdate"]),
                                BuysDelete = Convert.ToBoolean(sqlDataReader["BuysDelete"]),
                                BuysReport = Convert.ToBoolean(sqlDataReader["BuysReport"]),
                                SalesView = Convert.ToBoolean(sqlDataReader["SalesView"]),
                                SalesCreate = Convert.ToBoolean(sqlDataReader["SalesCreate"]),
                                SalesUpdate = Convert.ToBoolean(sqlDataReader["SalesUpdate"]),
                                SalesDelete = Convert.ToBoolean(sqlDataReader["SalesDelete"]),
                                SalesReport = Convert.ToBoolean(sqlDataReader["SalesReport"]),
                                InventoryView = Convert.ToBoolean(sqlDataReader["InventoryView"]),
                                InventoryCreate = Convert.ToBoolean(sqlDataReader["InventoryCreate"]),
                                InventoryUpdate = Convert.ToBoolean(sqlDataReader["InventoryUpdate"]),
                                InventoryDelete = Convert.ToBoolean(sqlDataReader["InventoryDelete"]),
                                InventoryReport = Convert.ToBoolean(sqlDataReader["InventoryReport"]),
                                KardexView = Convert.ToBoolean(sqlDataReader["KardexView"]),
                                KardexReport = Convert.ToBoolean(sqlDataReader["KardexReport"]),
                                BalanceSuppliersView = Convert.ToBoolean(sqlDataReader["BalanceSuppliersView"]),
                                BalanceSuppliersCreate = Convert.ToBoolean(sqlDataReader["BalanceSuppliersCreate"]),
                                BalanceSuppliersUpdate = Convert.ToBoolean(sqlDataReader["BalanceSuppliersUpdate"]),
                                BalanceSuppliersDelete = Convert.ToBoolean(sqlDataReader["BalanceSuppliersDelete"]),
                                BalanceSuppliersReport = Convert.ToBoolean(sqlDataReader["BalanceSuppliersReport"]),
                                BalanceCustomersView = Convert.ToBoolean(sqlDataReader["BalanceCustomersView"]),
                                BalanceCustomersCreate = Convert.ToBoolean(sqlDataReader["BalanceCustomersCreate"]),
                                BalanceCustomersUpdate = Convert.ToBoolean(sqlDataReader["BalanceCustomersUpdate"]),
                                BalanceCustomersDelete = Convert.ToBoolean(sqlDataReader["BalanceCustomersDelete"]),
                                BalanceCustomersReport = Convert.ToBoolean(sqlDataReader["BalanceCustomersReport"]),
                                CashRegisterOpen = Convert.ToBoolean(sqlDataReader["CashRegisterOpen"]),
                                CashRegisterClose = Convert.ToBoolean(sqlDataReader["CashRegisterClose"]),
                                oUser = new EUsers()
                                {
                                    Id = Convert.ToInt32(sqlDataReader["Id"]),
                                    Name = sqlDataReader["Name"].ToString(),
                                    NationalID = sqlDataReader["NationalID"].ToString(),
                                    Email = sqlDataReader["Email"].ToString(),
                                    Password = sqlDataReader["Password"].ToString(),
                                    TypeUser = sqlDataReader["TypeUser"].ToString(),
                                    State = Convert.ToBoolean(sqlDataReader["State"])
                                }
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    List = new List<EPermissions>();
                }

                return List;
            }
        }
        public List<EUsers> ListUsersGrid()
        {
            List<EUsers> List = new List<EUsers>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT Id, Name, NationalID, Email, Password, TypeUser, State, CreationAt");
                    query.AppendLine("FROM Users");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new EUsers()
                            {
                                Id = Convert.ToInt32(sqlDataReader["Id"]),
                                Name = sqlDataReader["Name"].ToString(),
                                NationalID = sqlDataReader["NationalID"].ToString(),
                                Email = sqlDataReader["Email"].ToString(),
                                Password = sqlDataReader["Password"].ToString(),
                                TypeUser = sqlDataReader["TypeUser"].ToString(),
                                State = Convert.ToBoolean(sqlDataReader["State"]),
                                CreationAt = Convert.ToDateTime(sqlDataReader["CreationAt"]),
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    List = new List<EUsers>();
                }

                return List;
            }
        }
        public int CreateFirstUser(EUsers user, out string Message)
        {
            int IdUserGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertFirstUser", connection);
                    sqlCommand.Parameters.AddWithValue("Name", user.Name);
                    sqlCommand.Parameters.AddWithValue("Email", user.Email);
                    sqlCommand.Parameters.AddWithValue("NationalID", user.NationalID);
                    sqlCommand.Parameters.AddWithValue("Password", user.Password);
                    sqlCommand.Parameters.AddWithValue("TypeUser", user.TypeUser);
                    sqlCommand.Parameters.AddWithValue("State", user.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", user.CreationAt);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdUserGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdUserGenerate = 0;
                Message = ex.Message;
            }

            return IdUserGenerate;
        }
        public int Create(EUsers user, out string Message)
        {
            int IdUserGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertUser", connection);
                    sqlCommand.Parameters.AddWithValue("Name", user.Name);
                    sqlCommand.Parameters.AddWithValue("Email", user.Email);
                    sqlCommand.Parameters.AddWithValue("NationalID", user.NationalID);
                    sqlCommand.Parameters.AddWithValue("Password", user.Password);
                    sqlCommand.Parameters.AddWithValue("TypeUser", user.TypeUser);
                    sqlCommand.Parameters.AddWithValue("State", user.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", user.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", user.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdUserGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdUserGenerate = 0;
                Message = ex.Message;
            }

            return IdUserGenerate;
        }

        public bool Edit(EUsers user, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateUser", connection);
                    sqlCommand.Parameters.AddWithValue("Id", user.Id);
                    sqlCommand.Parameters.AddWithValue("Name", user.Name);
                    sqlCommand.Parameters.AddWithValue("Email", user.Email);
                    sqlCommand.Parameters.AddWithValue("NationalID", user.NationalID);
                    sqlCommand.Parameters.AddWithValue("TypeUser", user.TypeUser);
                    sqlCommand.Parameters.AddWithValue("State", user.State);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", user.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", user.oUsersModification.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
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

        public bool Delete(EUsers user, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteUser", connection);
                    sqlCommand.Parameters.AddWithValue("Id", user.Id);                    
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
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