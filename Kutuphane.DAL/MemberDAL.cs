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
                    "INSERT INTO members(name, surname, userId) VALUES (@n,@s,@u)",
                    con);

                cmd.Parameters.AddWithValue("@n", member.Name);
                cmd.Parameters.AddWithValue("@s", member.Surname);
                cmd.Parameters.AddWithValue("@u", member.UserId); 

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

          
        public void Delete(int memberId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "DELETE FROM members WHERE memberId=@id", con);

                cmd.Parameters.AddWithValue("@id", memberId);
                cmd.ExecuteNonQuery();
            }
        }

        // üyenin aktif ödünç alımı var mı kontrol eder
        public bool HasActiveBorrow(int memberId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    @"SELECT COUNT(*) 
              FROM borrow 
              WHERE memberId = @id AND returned = 0", con);

                cmd.Parameters.AddWithValue("@id", memberId);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                return count > 0;
            }
        }


    }
}


