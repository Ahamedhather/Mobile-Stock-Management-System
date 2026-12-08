using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Mobile_Stock_Management_System
{
    internal class DBConnect
    {
        // MySQL connection string format
        private MySqlConnection connection = new MySqlConnection("server=localhost;database=mobiledb;uid=root;pwd=your_password;");

        public MySqlConnection GetCon()
        {
            return connection;
        }

        public void OpenCon()
        {
            if (connection.State == System.Data.ConnectionState.Closed)
            {
                connection.Open();
            }
        }

        public void CloseCon()
        {
            if (connection.State == System.Data.ConnectionState.Open)
            {
                connection.Close();
            }
        }
}
