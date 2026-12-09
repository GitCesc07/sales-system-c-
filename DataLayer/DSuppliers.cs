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
    public class DSuppliers
    {
        public List<ESuppliers> ListSuppliers()
        {
            List<ESuppliers> List = new List<ESuppliers>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    string Query = "SELECT Id, Name, Address, City, Email, Phone, Cellular, Ruc, Contact, State, CreationAt, ModificationAt, CreatorUser, ModificationUser  FROM Suppliers";

                    SqlCommand sqlCommand = new SqlCommand(Query, oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new ESuppliers()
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
                    List = new List<ESuppliers>();
                }
                return List;
            }
        }

        public int Create(ESuppliers supplier, out string Message)
        {
            int IdGenerateSupplier = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertSuppliers", connection);
                    sqlCommand.Parameters.AddWithValue("Name", supplier.Name);
                    sqlCommand.Parameters.AddWithValue("Address", supplier.Address);
                    sqlCommand.Parameters.AddWithValue("City", supplier.City);
                    sqlCommand.Parameters.AddWithValue("Email", supplier.Email);
                    sqlCommand.Parameters.AddWithValue("Phone", supplier.Phone);
                    sqlCommand.Parameters.AddWithValue("Cellular", supplier.Cellular);
                    sqlCommand.Parameters.AddWithValue("Ruc", supplier.Ruc);
                    sqlCommand.Parameters.AddWithValue("Contact", supplier.Contact);
                    sqlCommand.Parameters.AddWithValue("State", supplier.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", supplier.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", supplier.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdGenerateSupplier = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdGenerateSupplier = 0;
                Message = ex.Message;
            }

            return IdGenerateSupplier;
        }
        public bool Update(ESuppliers supplier, out string Message)
        {
            bool Result = false;
            Message = "";

            try
            {
                using (SqlConnection connetion = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateSuppliers", connetion);
                    sqlCommand.Parameters.AddWithValue("Id", supplier.Id);
                    sqlCommand.Parameters.AddWithValue("Name", supplier.Name);
                    sqlCommand.Parameters.AddWithValue("Address", supplier.Address);
                    sqlCommand.Parameters.AddWithValue("City", supplier.City);
                    sqlCommand.Parameters.AddWithValue("Email", supplier.Email);
                    sqlCommand.Parameters.AddWithValue("Phone", supplier.Phone);
                    sqlCommand.Parameters.AddWithValue("Cellular", supplier.Cellular);
                    sqlCommand.Parameters.AddWithValue("Ruc", supplier.Ruc);
                    sqlCommand.Parameters.AddWithValue("Contact", supplier.Contact);
                    sqlCommand.Parameters.AddWithValue("State", supplier.State);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", supplier.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", supplier.oUsersModification.Id);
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
        public bool Delete(ESuppliers supplier, out string Message)
        {
            Message = "";
            bool Result = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteSupplier", connection);
                    sqlCommand.Parameters.AddWithValue("Id", supplier.Id);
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
