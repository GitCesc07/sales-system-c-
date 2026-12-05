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
    public class DBrands
    {
        public List<EBrands> ListBrands()
        {
            List<EBrands> List = new List<EBrands>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("select Id, Name, State, CreationAt, ModificationAt, CreatorUser, ModificationUser from Brands");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new EBrands()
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
                    List = new List<EBrands>();
                }

                return List;
            }
        }
        public int Create(EBrands brand, out string Message)
        {
            int IdBrandGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertBrand", connection);
                    sqlCommand.Parameters.AddWithValue("Name", brand.Name);                    
                    sqlCommand.Parameters.AddWithValue("State", brand.State);
                    sqlCommand.Parameters.AddWithValue("CreationAt", brand.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", brand.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdBrandGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdBrandGenerate = 0;
                Message = ex.Message;
            }

            return IdBrandGenerate;
        }
        public bool Edit(EBrands brand, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateBrand", connection);
                    sqlCommand.Parameters.AddWithValue("Id", brand.Id);
                    sqlCommand.Parameters.AddWithValue("Name", brand.Name);                    
                    sqlCommand.Parameters.AddWithValue("State", brand.State);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", brand.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", brand.oUsersModification.Id);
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
        public bool Delete(EBrands brand, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteBrand", connection);
                    sqlCommand.Parameters.AddWithValue("Id", brand.Id);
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
