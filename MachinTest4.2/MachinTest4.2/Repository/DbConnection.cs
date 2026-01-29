using System;
using System.Configuration;
using Microsoft.Data.SqlClient;

namespace MachinTest4._2.Repository
{
    public class DbConnection
    {
        public static SqlConnection GetConnection()
        {
            var conn = ConfigurationManager.ConnectionStrings["FlyWithMeDB"];

            if (conn == null)
            {
                throw new Exception("Connection string not found in App.config");
            }

            return new SqlConnection(conn.ConnectionString);
        }
    }
}
