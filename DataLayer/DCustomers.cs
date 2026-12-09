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
    public class DCustomers
    {
        public List<ECustomers> ListCustomers()
        {
            List<ECustomers> List = new List<ECustomers>();

            using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    string Query = "SELECT Id, Name, Address, City, Email, Phone, Cellular, Ruc, Contact, State, CreationAt, ModificationAt, CreatorUser, ModificationUser  FROM Customers";

                    SqlCommand sqlCommand = new SqlCommand(Query, connection);
                    sqlCommand.CommandType = CommandType.Text;

                    connection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new ECustomers()
                            {
                                Id = Convert.ToInt32(sqlDataReader["Id"]),
                                Name = sqlDataReader["Name"].ToString(),
                                Address = sqlDataReader["Address"].ToString(),
                                City = sqlDataReader["City"].ToString(),
                                Email = sqlDataReader["Email"].ToString(),
                                Phone = sqlDataReader["Phone"].ToString(),
                                Cellular = sqlDataReader["Cellular"].ToString(),
                                Ruc = sqlDataReader["Ruc"].ToString(),
                                Contact = sqlDataReader["Contact"].ToString(),
                                State = Convert.ToBoolean(sqlDataReader["State"]),
                                CreationAt = Convert.ToDateTime(sqlDataReader["CreationAt"])
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    List = new List<ECustomers>();
                }
                return List;
            }
        }
        public int Create(ECustomers customer, out string Message)
        {
            Message = "";
            int IdGenerateCustomer = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertCustomer", connection);
                    sqlCommand.Parameters.AddWithValue("Name", customer.Name);
                    sqlCommand.Parameters.AddWithValue("Address", customer.Address);
                    sqlCommand.Parameters.AddWithValue("City", customer.City);
                    sqlCommand.Parameters.AddWithValue("Email", customer.Email);
                    sqlCommand.Parameters.AddWithValue("Phone", customer.Phone);
                    sqlCommand.Parameters.AddWithValue("Cellular", customer.Cellular);
                    sqlCommand.Parameters.AddWithValue("Ruc", customer.Ruc);
                    sqlCommand.Parameters.AddWithValue("Contact", customer.Contact);
                    sqlCommand.Parameters.AddWithValue("State", customer.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", customer.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", customer.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdGenerateCustomer = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdGenerateCustomer = 0;
                Message = ex.Message;
            }
            return IdGenerateCustomer;
        }
        public bool Update(ECustomers customer, out string Message)
        {
            bool Result = false;
            Message = "";

            try
            {
                using (SqlConnection connetion = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateCustomers", connetion);
                    sqlCommand.Parameters.AddWithValue("Id", customer.Id);
                    sqlCommand.Parameters.AddWithValue("Name", customer.Name);
                    sqlCommand.Parameters.AddWithValue("Address", customer.Address);
                    sqlCommand.Parameters.AddWithValue("City", customer.City);
                    sqlCommand.Parameters.AddWithValue("Email", customer.Email);
                    sqlCommand.Parameters.AddWithValue("Phone", customer.Phone);
                    sqlCommand.Parameters.AddWithValue("Cellular", customer.Cellular);
                    sqlCommand.Parameters.AddWithValue("Ruc", customer.Ruc);
                    sqlCommand.Parameters.AddWithValue("Contact", customer.Contact);
                    sqlCommand.Parameters.AddWithValue("State", customer.State);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", customer.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", customer.oUsersModification.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connetion.Open();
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
        public bool Delete(ECustomers customer, out string Message)
        {
            Message = "";
            bool Result = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteCustomer", connection);
                    sqlCommand.Parameters.AddWithValue("Id", customer.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.BigInt).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.BigInt).Direction = ParameterDirection.Output;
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
