using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Kutuphane.DAL
{
    public class DbConnection
    {
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection
            (
                "server=172.21.54.253;database=26_132430044;user=26_132430044;password=İnif123.;"
            );
        }
    }
}

