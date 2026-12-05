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
    public class DCategories
    {
        public List<ECategories> ListCategories()
        {
            List<ECategories> List = new List<ECategories>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT Id, Name, State, CreationAt, ModificationAt, CreatorUser, ModificationUser FROM Categories");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new ECategories()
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
                    List = new List<ECategories>();
                }

                return List;
            }
        }
        public int Create(ECategories category, out string Message)
        {
            int IdCategoryGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertCategory", connection);
                    sqlCommand.Parameters.AddWithValue("Name", category.Name);
                    sqlCommand.Parameters.AddWithValue("State", category.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", category.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", category.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdCategoryGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdCategoryGenerate = 0;
                Message = ex.Message;
            }

            return IdCategoryGenerate;
        }
        public bool Edit(ECategories category, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateCategory", connection);
                    sqlCommand.Parameters.AddWithValue("Id", category.Id);
                    sqlCommand.Parameters.AddWithValue("Name", category.Name);
                    sqlCommand.Parameters.AddWithValue("State", category.State);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", category.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", category.oUsersModification.Id);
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
        public bool Delete(ECategories category, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteCategory", connection);
                    sqlCommand.Parameters.AddWithValue("Id", category.Id);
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
