using System.Configuration;

namespace DataLayer
{
    public class Connection
    {
        public static string ConnectionString = ConfigurationManager.ConnectionStrings["Connection"].ToString();
    }
}
