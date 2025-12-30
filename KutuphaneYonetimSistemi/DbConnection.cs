using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KutuphaneYonetimSistemi
{
    public class DbConnection
    {
        public static MySqlConnection GetConnection()
        {
            MySqlConnection con = new MySqlConnection
                (
                "server=172.21.54.253;database=26_132430044;user=26_132430044;password=İnif123.;"
                );
            return con;
        }
    }
}
