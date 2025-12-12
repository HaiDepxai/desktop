using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace QuanLySinhVien.DAO
{
    public class BaseDAO
    {
        public string ConnectionString { get; private set; }

        public BaseDAO(String connectionString)
        {
            ConnectionString = connectionString;
        }

        protected DbConnection GetConnection()
        {
            SqlConnection cnn = new SqlConnection();
            cnn.ConnectionString = ConnectionString;
            cnn.Open();

           //var cnn = new MySql.Data.MySqlClient.MySqlConnection();
           // cnn.ConnectionString = ConnectionString;

            return cnn;
        }
    }
}
