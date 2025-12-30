using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace Kutuphane.DAL
{
    public class MemberDAL
    {
        public void Add(Member member)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO members(name, surname) VALUES (@n,@s)", con);

                cmd.Parameters.AddWithValue("@n", member.Name);
                cmd.Parameters.AddWithValue("@s", member.Surname);

                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAll()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da =
                new MySqlDataAdapter("SELECT * FROM members", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}


