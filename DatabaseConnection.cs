using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace SmartAcademyManagementSystem
{
    class DatabaseConnection
    {

        private static string connectionString =
           "Host=localhost;Port=5433;Database=SmartAcademy;Username=postgres;Password=12345";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }

    }


}
