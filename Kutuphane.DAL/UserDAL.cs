using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System;
using Kutuphane.Entities;

namespace Kutuphane.DAL
{
    public class UserDAL
    {
        public User Login(string username, string password)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT userId, username, role FROM users WHERE username=@u AND password=@p",
                    con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                con.Open();
                MySqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new User
                    {
                        UserId = Convert.ToInt32(dr["userId"]),
                        Username = dr["username"].ToString(),
                        Role = dr["role"].ToString()
                    };
                }

                return null;
            }
        }
    }
}
