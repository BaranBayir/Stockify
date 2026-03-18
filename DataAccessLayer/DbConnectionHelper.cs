using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace DataAccessLayer
{
    public static class DbConnectionHelper
    {
        private const string Connection = "Data Source = (localdb)\\MSSQLLocalDB; initial catalog = StockifyDB; integrated security = true; Encrypt = true; TrustServerCertificate = true";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(Connection);
        }
    }
}
