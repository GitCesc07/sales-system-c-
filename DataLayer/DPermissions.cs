using EntitiesLayer;
using System;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;
using System.Text;

namespace DataLayer
{
    public class DPermissions
    {
        public List<EPermissions> GetPermissionsByUser(int Id)
        {
            List<EPermissions> ListPermissions = new List<EPermissions>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT p.Id, p.CompanyView, p.CompanyCreate, p.CompanyUpdate,");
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
                    query.AppendLine("p.CashRegisterOpen, p.CashRegisterClose");
                    query.AppendLine("FROM Permissions p INNER JOIN Users u ON u.Id= p.IdUser WHERE u.Id = @Id");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.Parameters.Add("@Id", SqlDbType.Int).Value = Id;
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            ListPermissions.Add(new EPermissions()
                            {
                                Id = Convert.ToInt32(sqlDataReader["Id"]),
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
                                CashRegisterClose = Convert.ToBoolean(sqlDataReader["CashRegisterClose"])                                
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    ListPermissions = new List<EPermissions>();
                }

                return ListPermissions;
            }
        }
        public int CreateFirstPermission(EPermissions permission, out string Message)
        {
            int IdGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertPermissionsFirstuser", connection);
                    sqlCommand.Parameters.AddWithValue("CompanyView", permission.CompanyView);
                    sqlCommand.Parameters.AddWithValue("CompanyCreate", permission.CompanyCreate);
                    sqlCommand.Parameters.AddWithValue("CompanyUpdate", permission.CompanyUpdate);
                    sqlCommand.Parameters.AddWithValue("UsersView", permission.UsersView);
                    sqlCommand.Parameters.AddWithValue("UsersCreate", permission.UsersCreate);
                    sqlCommand.Parameters.AddWithValue("UsersUpdate", permission.UsersUpdate);
                    sqlCommand.Parameters.AddWithValue("UsersDelete", permission.UsersDelete);
                    sqlCommand.Parameters.AddWithValue("BrandsView", permission.BrandsView);
                    sqlCommand.Parameters.AddWithValue("BrandsCreate", permission.BrandsCreate);
                    sqlCommand.Parameters.AddWithValue("BrandsUpdate", permission.BrandsUpdate);
                    sqlCommand.Parameters.AddWithValue("BrandsDelete", permission.BrandsDelete);
                    sqlCommand.Parameters.AddWithValue("CategoriesView", permission.CategoriesView);
                    sqlCommand.Parameters.AddWithValue("CategoriesCreate", permission.CategoriesCreate);
                    sqlCommand.Parameters.AddWithValue("CategoriesUpdate", permission.CategoriesUpdate);
                    sqlCommand.Parameters.AddWithValue("CategoriesDelete", permission.CategoriesDelete);
                    sqlCommand.Parameters.AddWithValue("StoreView", permission.StoreView);
                    sqlCommand.Parameters.AddWithValue("StoreCreate", permission.StoreCreate);
                    sqlCommand.Parameters.AddWithValue("StoreUpdate", permission.StoreUpdate);
                    sqlCommand.Parameters.AddWithValue("StoreDelete", permission.StoreDelete);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementView", permission.UnitOfMeasurementView);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementCreate", permission.UnitOfMeasurementCreate);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementUpdate", permission.UnitOfMeasurementUpdate);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementDelete", permission.UnitOfMeasurementDelete);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentView", permission.MethodPaymentView);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentCreate", permission.MethodPaymentCreate);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentUpdate", permission.MethodPaymentUpdate);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentDelete", permission.MethodPaymentDelete);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateView", permission.DollarExchangeRateView);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateCreate", permission.DollarExchangeRateCreate);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateUpdate", permission.DollarExchangeRateUpdate);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateDelete", permission.DollarExchangeRateDelete);
                    sqlCommand.Parameters.AddWithValue("ProductsView", permission.ProductsView);
                    sqlCommand.Parameters.AddWithValue("ProductsCreate", permission.ProductsCreate);
                    sqlCommand.Parameters.AddWithValue("ProductsUpdate", permission.ProductsUpdate);
                    sqlCommand.Parameters.AddWithValue("ProductsDelete", permission.ProductsDelete);
                    sqlCommand.Parameters.AddWithValue("SuppliersView", permission.SuppliersView);
                    sqlCommand.Parameters.AddWithValue("SuppliersCreate", permission.SuppliersCreate);
                    sqlCommand.Parameters.AddWithValue("SuppliersUpdate", permission.SuppliersUpdate);
                    sqlCommand.Parameters.AddWithValue("SuppliersDelete", permission.SuppliersDelete);
                    sqlCommand.Parameters.AddWithValue("SuppliersReport", permission.SuppliersReport);
                    sqlCommand.Parameters.AddWithValue("CustomersView", permission.CustomersView);
                    sqlCommand.Parameters.AddWithValue("CustomersCreate", permission.CustomersCreate);
                    sqlCommand.Parameters.AddWithValue("CustomersUpdate", permission.CustomersUpdate);
                    sqlCommand.Parameters.AddWithValue("CustomersDelete", permission.CustomersDelete);
                    sqlCommand.Parameters.AddWithValue("CustomersReport", permission.CustomersReport);
                    sqlCommand.Parameters.AddWithValue("BuysView", permission.BuysView);
                    sqlCommand.Parameters.AddWithValue("BuysCreate", permission.BuysCreate);
                    sqlCommand.Parameters.AddWithValue("BuysUpdate", permission.BuysUpdate);
                    sqlCommand.Parameters.AddWithValue("BuysDelete", permission.BuysDelete);
                    sqlCommand.Parameters.AddWithValue("BuysReport", permission.BuysReport);
                    sqlCommand.Parameters.AddWithValue("SalesView", permission.SalesView);
                    sqlCommand.Parameters.AddWithValue("SalesCreate", permission.SalesCreate);
                    sqlCommand.Parameters.AddWithValue("SalesUpdate", permission.SalesUpdate);
                    sqlCommand.Parameters.AddWithValue("SalesDelete", permission.SalesDelete);
                    sqlCommand.Parameters.AddWithValue("SalesReport", permission.SalesReport);
                    sqlCommand.Parameters.AddWithValue("InventoryView", permission.InventoryView);
                    sqlCommand.Parameters.AddWithValue("InventoryCreate", permission.InventoryCreate);
                    sqlCommand.Parameters.AddWithValue("InventoryUpdate", permission.InventoryUpdate);
                    sqlCommand.Parameters.AddWithValue("InventoryDelete", permission.InventoryDelete);
                    sqlCommand.Parameters.AddWithValue("InventoryReport", permission.InventoryReport);
                    sqlCommand.Parameters.AddWithValue("KardexView", permission.KardexView);
                    sqlCommand.Parameters.AddWithValue("KardexReport", permission.KardexReport);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersView", permission.BalanceSuppliersView);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersCreate", permission.BalanceSuppliersCreate);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersUpdate", permission.BalanceSuppliersUpdate);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersDelete", permission.BalanceSuppliersDelete);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersReport", permission.BalanceSuppliersReport);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersView", permission.BalanceCustomersView);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersCreate", permission.BalanceCustomersCreate);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersUpdate", permission.BalanceCustomersUpdate);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersDelete", permission.BalanceCustomersDelete);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersReport", permission.BalanceCustomersReport);
                    sqlCommand.Parameters.AddWithValue("CashRegisterOpen", permission.CashRegisterOpen);
                    sqlCommand.Parameters.AddWithValue("CashRegisterClose", permission.CashRegisterClose);
                    sqlCommand.Parameters.AddWithValue("IdUser", permission.oUser.Id);
                    sqlCommand.Parameters.AddWithValue("CreationAt", permission.CreationAt);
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
        public int Create(EPermissions permission, out string Message)
        {
            int IdGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertPermissions", connection);
                    sqlCommand.Parameters.AddWithValue("CompanyView", permission.CompanyView);
                    sqlCommand.Parameters.AddWithValue("CompanyCreate", permission.CompanyCreate);
                    sqlCommand.Parameters.AddWithValue("CompanyUpdate", permission.CompanyUpdate);                    
                    sqlCommand.Parameters.AddWithValue("UsersView", permission.UsersView);
                    sqlCommand.Parameters.AddWithValue("UsersCreate", permission.UsersCreate);
                    sqlCommand.Parameters.AddWithValue("UsersUpdate", permission.UsersUpdate);
                    sqlCommand.Parameters.AddWithValue("UsersDelete", permission.UsersDelete);
                    sqlCommand.Parameters.AddWithValue("BrandsView", permission.BrandsView);
                    sqlCommand.Parameters.AddWithValue("BrandsCreate", permission.BrandsCreate);
                    sqlCommand.Parameters.AddWithValue("BrandsUpdate", permission.BrandsUpdate);
                    sqlCommand.Parameters.AddWithValue("BrandsDelete", permission.BrandsDelete);
                    sqlCommand.Parameters.AddWithValue("CategoriesView", permission.CategoriesView);
                    sqlCommand.Parameters.AddWithValue("CategoriesCreate", permission.CategoriesCreate);
                    sqlCommand.Parameters.AddWithValue("CategoriesUpdate", permission.CategoriesUpdate);
                    sqlCommand.Parameters.AddWithValue("CategoriesDelete", permission.CategoriesDelete);
                    sqlCommand.Parameters.AddWithValue("StoreView", permission.StoreView);
                    sqlCommand.Parameters.AddWithValue("StoreCreate", permission.StoreCreate);
                    sqlCommand.Parameters.AddWithValue("StoreUpdate", permission.StoreUpdate);
                    sqlCommand.Parameters.AddWithValue("StoreDelete", permission.StoreDelete);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementView", permission.UnitOfMeasurementView);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementCreate", permission.UnitOfMeasurementCreate);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementUpdate", permission.UnitOfMeasurementUpdate);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementDelete", permission.UnitOfMeasurementDelete);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentView", permission.MethodPaymentView);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentCreate", permission.MethodPaymentCreate);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentUpdate", permission.MethodPaymentUpdate);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentDelete", permission.MethodPaymentDelete);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateView", permission.DollarExchangeRateView);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateCreate", permission.DollarExchangeRateCreate);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateUpdate", permission.DollarExchangeRateUpdate);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateDelete", permission.DollarExchangeRateDelete);
                    sqlCommand.Parameters.AddWithValue("ProductsView", permission.ProductsView);
                    sqlCommand.Parameters.AddWithValue("ProductsCreate", permission.ProductsCreate);
                    sqlCommand.Parameters.AddWithValue("ProductsUpdate", permission.ProductsUpdate);
                    sqlCommand.Parameters.AddWithValue("ProductsDelete", permission.ProductsDelete);
                    sqlCommand.Parameters.AddWithValue("SuppliersView", permission.SuppliersView);
                    sqlCommand.Parameters.AddWithValue("SuppliersCreate", permission.SuppliersCreate);
                    sqlCommand.Parameters.AddWithValue("SuppliersUpdate", permission.SuppliersUpdate);
                    sqlCommand.Parameters.AddWithValue("SuppliersDelete", permission.SuppliersDelete);
                    sqlCommand.Parameters.AddWithValue("SuppliersReport", permission.SuppliersReport);
                    sqlCommand.Parameters.AddWithValue("CustomersView", permission.CustomersView);
                    sqlCommand.Parameters.AddWithValue("CustomersCreate", permission.CustomersCreate);
                    sqlCommand.Parameters.AddWithValue("CustomersUpdate", permission.CustomersUpdate);
                    sqlCommand.Parameters.AddWithValue("CustomersDelete", permission.CustomersDelete);
                    sqlCommand.Parameters.AddWithValue("CustomersReport", permission.CustomersReport);
                    sqlCommand.Parameters.AddWithValue("BuysView", permission.BuysView);
                    sqlCommand.Parameters.AddWithValue("BuysCreate", permission.BuysCreate);
                    sqlCommand.Parameters.AddWithValue("BuysUpdate", permission.BuysUpdate);
                    sqlCommand.Parameters.AddWithValue("BuysDelete", permission.BuysDelete);
                    sqlCommand.Parameters.AddWithValue("BuysReport", permission.BuysReport);
                    sqlCommand.Parameters.AddWithValue("SalesView", permission.SalesView);
                    sqlCommand.Parameters.AddWithValue("SalesCreate", permission.SalesCreate);
                    sqlCommand.Parameters.AddWithValue("SalesUpdate", permission.SalesUpdate);
                    sqlCommand.Parameters.AddWithValue("SalesDelete", permission.SalesDelete);
                    sqlCommand.Parameters.AddWithValue("SalesReport", permission.SalesReport);
                    sqlCommand.Parameters.AddWithValue("InventoryView", permission.InventoryView);
                    sqlCommand.Parameters.AddWithValue("InventoryCreate", permission.InventoryCreate);
                    sqlCommand.Parameters.AddWithValue("InventoryUpdate", permission.InventoryUpdate);
                    sqlCommand.Parameters.AddWithValue("InventoryDelete", permission.InventoryDelete);
                    sqlCommand.Parameters.AddWithValue("InventoryReport", permission.InventoryReport);
                    sqlCommand.Parameters.AddWithValue("KardexView", permission.KardexView);
                    sqlCommand.Parameters.AddWithValue("KardexReport", permission.KardexReport);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersView", permission.BalanceSuppliersView);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersCreate", permission.BalanceSuppliersCreate);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersUpdate", permission.BalanceSuppliersUpdate);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersDelete", permission.BalanceSuppliersDelete);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersReport", permission.BalanceSuppliersReport);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersView", permission.BalanceCustomersView);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersCreate", permission.BalanceCustomersCreate);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersUpdate", permission.BalanceCustomersUpdate);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersDelete", permission.BalanceCustomersDelete);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersReport", permission.BalanceCustomersReport);
                    sqlCommand.Parameters.AddWithValue("CashRegisterOpen", permission.CashRegisterOpen);
                    sqlCommand.Parameters.AddWithValue("CashRegisterClose", permission.CashRegisterClose);
                    sqlCommand.Parameters.AddWithValue("IdUser", permission.oUser.Id);
                    sqlCommand.Parameters.AddWithValue("CreationAt", permission.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", permission.oUserCreator.Id);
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
        public bool Edit(EPermissions permission, out string Message)
        {
            bool Result = false;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdatePermissions", connection);
                    sqlCommand.Parameters.AddWithValue("Id", permission.Id);
                    sqlCommand.Parameters.AddWithValue("CompanyView", permission.CompanyView);
                    sqlCommand.Parameters.AddWithValue("CompanyCreate", permission.CompanyCreate);
                    sqlCommand.Parameters.AddWithValue("CompanyUpdate", permission.CompanyUpdate);                    
                    sqlCommand.Parameters.AddWithValue("UsersView", permission.UsersView);
                    sqlCommand.Parameters.AddWithValue("UsersCreate", permission.UsersCreate);
                    sqlCommand.Parameters.AddWithValue("UsersUpdate", permission.UsersUpdate);
                    sqlCommand.Parameters.AddWithValue("UsersDelete", permission.UsersDelete);
                    sqlCommand.Parameters.AddWithValue("BrandsView", permission.BrandsView);
                    sqlCommand.Parameters.AddWithValue("BrandsCreate", permission.BrandsCreate);
                    sqlCommand.Parameters.AddWithValue("BrandsUpdate", permission.BrandsUpdate);
                    sqlCommand.Parameters.AddWithValue("BrandsDelete", permission.BrandsDelete);
                    sqlCommand.Parameters.AddWithValue("CategoriesView", permission.CategoriesView);
                    sqlCommand.Parameters.AddWithValue("CategoriesCreate", permission.CategoriesCreate);
                    sqlCommand.Parameters.AddWithValue("CategoriesUpdate", permission.CategoriesUpdate);
                    sqlCommand.Parameters.AddWithValue("CategoriesDelete", permission.CategoriesDelete);
                    sqlCommand.Parameters.AddWithValue("StoreView", permission.StoreView);
                    sqlCommand.Parameters.AddWithValue("StoreCreate", permission.StoreCreate);
                    sqlCommand.Parameters.AddWithValue("StoreUpdate", permission.StoreUpdate);
                    sqlCommand.Parameters.AddWithValue("StoreDelete", permission.StoreDelete);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementView", permission.UnitOfMeasurementView);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementCreate", permission.UnitOfMeasurementCreate);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementUpdate", permission.UnitOfMeasurementUpdate);
                    sqlCommand.Parameters.AddWithValue("UnitOfMeasurementDelete", permission.UnitOfMeasurementDelete);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentView", permission.MethodPaymentView);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentCreate", permission.MethodPaymentCreate);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentUpdate", permission.MethodPaymentUpdate);
                    sqlCommand.Parameters.AddWithValue("MethodPaymentDelete", permission.MethodPaymentDelete);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateView", permission.DollarExchangeRateView);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateCreate", permission.DollarExchangeRateCreate);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateUpdate", permission.DollarExchangeRateUpdate);
                    sqlCommand.Parameters.AddWithValue("DollarExchangeRateDelete", permission.DollarExchangeRateDelete);
                    sqlCommand.Parameters.AddWithValue("ProductsView", permission.ProductsView);
                    sqlCommand.Parameters.AddWithValue("ProductsCreate", permission.ProductsCreate);
                    sqlCommand.Parameters.AddWithValue("ProductsUpdate", permission.ProductsUpdate);
                    sqlCommand.Parameters.AddWithValue("ProductsDelete", permission.ProductsDelete);
                    sqlCommand.Parameters.AddWithValue("SuppliersView", permission.SuppliersView);
                    sqlCommand.Parameters.AddWithValue("SuppliersCreate", permission.SuppliersCreate);
                    sqlCommand.Parameters.AddWithValue("SuppliersUpdate", permission.SuppliersUpdate);
                    sqlCommand.Parameters.AddWithValue("SuppliersDelete", permission.SuppliersDelete);
                    sqlCommand.Parameters.AddWithValue("SuppliersReport", permission.SuppliersReport);
                    sqlCommand.Parameters.AddWithValue("CustomersView", permission.CustomersView);
                    sqlCommand.Parameters.AddWithValue("CustomersCreate", permission.CustomersCreate);
                    sqlCommand.Parameters.AddWithValue("CustomersUpdate", permission.CustomersUpdate);
                    sqlCommand.Parameters.AddWithValue("CustomersDelete", permission.CustomersDelete);
                    sqlCommand.Parameters.AddWithValue("CustomersReport", permission.CustomersReport);
                    sqlCommand.Parameters.AddWithValue("BuysView", permission.BuysView);
                    sqlCommand.Parameters.AddWithValue("BuysCreate", permission.BuysCreate);
                    sqlCommand.Parameters.AddWithValue("BuysUpdate", permission.BuysUpdate);
                    sqlCommand.Parameters.AddWithValue("BuysDelete", permission.BuysDelete);
                    sqlCommand.Parameters.AddWithValue("BuysReport", permission.BuysReport);
                    sqlCommand.Parameters.AddWithValue("SalesView", permission.SalesView);
                    sqlCommand.Parameters.AddWithValue("SalesCreate", permission.SalesCreate);
                    sqlCommand.Parameters.AddWithValue("SalesUpdate", permission.SalesUpdate);
                    sqlCommand.Parameters.AddWithValue("SalesDelete", permission.SalesDelete);
                    sqlCommand.Parameters.AddWithValue("SalesReport", permission.SalesReport);
                    sqlCommand.Parameters.AddWithValue("InventoryView", permission.InventoryView);
                    sqlCommand.Parameters.AddWithValue("InventoryCreate", permission.InventoryCreate);
                    sqlCommand.Parameters.AddWithValue("InventoryUpdate", permission.InventoryUpdate);
                    sqlCommand.Parameters.AddWithValue("InventoryDelete", permission.InventoryDelete);
                    sqlCommand.Parameters.AddWithValue("InventoryReport", permission.InventoryReport);
                    sqlCommand.Parameters.AddWithValue("KardexView", permission.KardexView);
                    sqlCommand.Parameters.AddWithValue("KardexReport", permission.KardexReport);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersView", permission.BalanceSuppliersView);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersCreate", permission.BalanceSuppliersCreate);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersUpdate", permission.BalanceSuppliersUpdate);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersDelete", permission.BalanceSuppliersDelete);
                    sqlCommand.Parameters.AddWithValue("BalanceSuppliersReport", permission.BalanceSuppliersReport);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersView", permission.BalanceCustomersView);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersCreate", permission.BalanceCustomersCreate);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersUpdate", permission.BalanceCustomersUpdate);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersDelete", permission.BalanceCustomersDelete);
                    sqlCommand.Parameters.AddWithValue("BalanceCustomersReport", permission.BalanceCustomersReport);
                    sqlCommand.Parameters.AddWithValue("CashRegisterOpen", permission.CashRegisterOpen);
                    sqlCommand.Parameters.AddWithValue("CashRegisterClose", permission.CashRegisterClose);
                    sqlCommand.Parameters.AddWithValue("IdUser", permission.oUser.Id);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", permission.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", permission.oUserModification.Id);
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