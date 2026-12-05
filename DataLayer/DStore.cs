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
    public class DStore
    {
        public List<EStore> ListStore()
        {
            List<EStore> List = new List<EStore>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT Id, Name, State, CreationAt, ModificationAt, CreatorUser, ModificationUser FROM Store");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new EStore()
                            {
                                Id = Convert.ToInt32(sqlDataReader["Id"]),
                                Name = sqlDataReader["Name"].ToString(),
                                State = Convert.ToBoolean(sqlDataReader["State"]),
                                CreationAt = Convert.ToDateTime(sqlDataReader["CreationAt"]),
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    List = new List<EStore>();
                }

                return List;
            }
        }
        public int Create(EStore store, out string Message)
        {
            int IdStoreGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertStore", connection);
                    sqlCommand.Parameters.AddWithValue("Name", store.Name);
                    sqlCommand.Parameters.AddWithValue("State", store.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", store.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", store.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdStoreGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdStoreGenerate = 0;
                Message = ex.Message;
            }

            return IdStoreGenerate;
        }
        public bool Edit(EStore store, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateStore", connection);
                    sqlCommand.Parameters.AddWithValue("Id", store.Id);
                    sqlCommand.Parameters.AddWithValue("Name", store.Name);
                    sqlCommand.Parameters.AddWithValue("State", store.State);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", store.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", store.oUsersModification.Id);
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
        public bool Delete(EStore store, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteStore", connection);
                    sqlCommand.Parameters.AddWithValue("Id", store.Id);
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
