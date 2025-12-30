using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace Kutuphane.DAL
{
    public class ReportDAL
    {
        //En çok ödünç alınan kitap
        public DataTable GetMostBorrowedBooks()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter
                (
                  @"SELECT bk.bookName, COUNT(*) AS borrowCount FROM borrow br JOIN books bk ON br.bookId = bk.bookId GROUP BY bk.bookName ORDER BY borrowCount DESC"
                 , con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // En aktif üyeler listesi
        public DataTable GetMostActiveMembers()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
                    @"SELECT mb.name, mb.surname, COUNT(*) AS borrowCount
                      FROM borrow br
                      JOIN members mb ON br.memberId = mb.memberId
                      GROUP BY mb.memberId
                      ORDER BY borrowCount DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        //Toplam ödünç sayısı listesi
        public int GetTotalBorrowCount()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "SELECT COUNT(*) FROM borrow", con);

                return System.Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}

