using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
     public class BaseConfigurations
    {
        private string _connectionString { get; set; }

        public BaseConfigurations() { }

        public string GetDatabaseConnectionString()
        {
            _connectionString = "Server=localhost\\SQLEXPRESS01; Database=recipes; Integrated Security=True;";


            return _connectionString;
        }
    }
}
