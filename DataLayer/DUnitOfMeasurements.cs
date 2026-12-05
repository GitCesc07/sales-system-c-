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
    public class DUnitOfMeasurements
    {
        public List<EUnitOfMeasurement> ListUnitOfMeasurement()
        {
            List<EUnitOfMeasurement> List = new List<EUnitOfMeasurement>();

            using (SqlConnection oConnection = new SqlConnection(Connection.ConnectionString))
            {
                try
                {
                    StringBuilder query = new StringBuilder();
                    query.AppendLine("SELECT Id, Name, Abbreviation, CreationAt, ModificationAt, CreatorUser, ModificationUser FROM UnitOfMeasurement");


                    SqlCommand sqlCommand = new SqlCommand(query.ToString(), oConnection);
                    sqlCommand.CommandType = CommandType.Text;

                    oConnection.Open();

                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            List.Add(new EUnitOfMeasurement()
                            {
                                Id = Convert.ToInt32(sqlDataReader["Id"]),
                                Name = sqlDataReader["Name"].ToString(),
                                Abbreviation = sqlDataReader["Abbreviation"].ToString(),
                                CreationAt = Convert.ToDateTime(sqlDataReader["CreationAt"]),
                            });
                        }
                    }
                }
                catch (Exception)
                {
                    List = new List<EUnitOfMeasurement>();
                }

                return List;
            }
        }
        public int Create(EUnitOfMeasurement unitOfMeasument, out string Message)
        {
            int IdUnitOfMeasurementGenerate = 0;
            Message = "";

            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spInsertUnitOfMeasurement", connection);
                    sqlCommand.Parameters.AddWithValue("Name", unitOfMeasument.Name);
                    sqlCommand.Parameters.AddWithValue("Abbreviation", unitOfMeasument.Abbreviation);
                    sqlCommand.Parameters.AddWithValue("CreationAt", unitOfMeasument.CreationAt);
                    sqlCommand.Parameters.AddWithValue("CreatorUser", unitOfMeasument.oUsersCreator.Id);
                    sqlCommand.Parameters.Add("Result", SqlDbType.Int).Direction = ParameterDirection.Output;
                    sqlCommand.Parameters.Add("Message", SqlDbType.VarChar, 100).Direction = ParameterDirection.Output;
                    sqlCommand.CommandType = CommandType.StoredProcedure;

                    connection.Open();
                    sqlCommand.ExecuteNonQuery();

                    IdUnitOfMeasurementGenerate = Convert.ToInt32(sqlCommand.Parameters["Result"].Value);
                    Message = sqlCommand.Parameters["Message"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                IdUnitOfMeasurementGenerate = 0;
                Message = ex.Message;
            }

            return IdUnitOfMeasurementGenerate;
        }
        public bool Edit(EUnitOfMeasurement unitOfMeasument, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spUpdateUnitOfMeasurement", connection);
                    sqlCommand.Parameters.AddWithValue("Id", unitOfMeasument.Id);
                    sqlCommand.Parameters.AddWithValue("Name", unitOfMeasument.Name);
                    sqlCommand.Parameters.AddWithValue("Abbreviation", unitOfMeasument.Abbreviation);
                    sqlCommand.Parameters.AddWithValue("ModificationAt", unitOfMeasument.ModificationAt);
                    sqlCommand.Parameters.AddWithValue("ModificationUser", unitOfMeasument.oUsersModification.Id);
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
        public bool Delete(EUnitOfMeasurement unitOfMeasurement, out string Message)
        {
            bool Result = false;
            Message = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Connection.ConnectionString))
                {
                    SqlCommand sqlCommand = new SqlCommand("spDeleteUnitOfMeasurement", connection);
                    sqlCommand.Parameters.AddWithValue("Id", unitOfMeasurement.Id);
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
