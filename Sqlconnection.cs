using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace Hospital_System
{
    internal class DatabaseConnection
    {
        public SqlConnection Connectt()
        {
            SqlConnection connect = new SqlConnection(@"Data Source=.\SQLEXPRESS01;Initial Catalog=Hospital;Integrated Security=True");
            connect.Open();     
            return connect;
        }
    }
}