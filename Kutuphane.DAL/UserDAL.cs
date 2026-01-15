using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace Kutuphane.DAL
{
    public class UserDAL
    {
        public DataTable Login(string username, string password)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
                    "SELECT userId, username, role FROM users WHERE username=@u AND password=@p",
                    con);

                da.SelectCommand.Parameters.AddWithValue("@u", username);
                da.SelectCommand.Parameters.AddWithValue("@p", password);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void AddUser(string username, string password, string role)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO users(username, password, role) VALUES (@u,@p,@r)",
                    con);

                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                cmd.Parameters.AddWithValue("@r", role);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}




