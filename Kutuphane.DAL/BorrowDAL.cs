using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Kutuphane.DAL
{
    public class BorrowDAL
    {
        //  ÖDÜNÇ VERME
        public void Add(Borrow borrow)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                MySqlTransaction tr = con.BeginTransaction();

                try
                {
                    // Borrow ekle
                    MySqlCommand cmd = new MySqlCommand(
                        "INSERT INTO borrow (bookId, memberId, borrowDate, returned) " +
                        "VALUES (@b,@m,@d,0)", con, tr);

                    cmd.Parameters.AddWithValue("@b", borrow.BookId);
                    cmd.Parameters.AddWithValue("@m", borrow.MemberId);
                    cmd.Parameters.AddWithValue("@d", borrow.BorrowDate);

                    cmd.ExecuteNonQuery();

                    // Kitap stoğunu azalt
                    MySqlCommand stockCmd = new MySqlCommand(
                        "UPDATE books SET stock = stock - 1 WHERE bookId = @id",
                        con, tr);

                    stockCmd.Parameters.AddWithValue("@id", borrow.BookId);
                    stockCmd.ExecuteNonQuery();

                    tr.Commit();
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

        // 🔵 TÜM BORROW KAYITLARI (RAPOR AMAÇLI)
        public DataTable GetAll()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(@"
                    SELECT 
                        br.borrowId,
                        br.bookId,
                        bk.bookName,
                        mb.name,
                        mb.surname,
                        br.borrowDate,
                        br.returned
                    FROM borrow br
                    JOIN books bk ON br.bookId = bk.bookId
                    JOIN members mb ON br.memberId = mb.memberId
                ", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // 🔵 SADECE İADE EDİLMEMİŞ KİTAPLAR (BORROW EKRANI)
        public DataTable GetBorrows()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(@"
                    SELECT 
                        br.borrowId,
                        br.bookId,
                        bk.bookName,
                        mb.name,
                        mb.surname,
                        br.borrowDate
                    FROM borrow br
                    JOIN books bk ON br.bookId = bk.bookId
                    JOIN members mb ON br.memberId = mb.memberId
                    WHERE br.returned = 0
                ", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}


