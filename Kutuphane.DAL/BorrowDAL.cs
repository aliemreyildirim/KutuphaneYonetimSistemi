using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Kutuphane.DAL
{
    public class BorrowDAL
    {
        //ödünç verme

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

        //bütün ödünç alınan kitaplar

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

        //sadece iade edilmemiş ödünç alınan kitaplar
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

        //üyeye göre ödünç alınan kitaplar
        public DataTable GetBorrowsByMember(int memberId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(@"
            SELECT 
                b.borrowId,
                bk.bookName,
                b.borrowDate
            FROM borrow b
            JOIN books bk ON b.bookId = bk.bookId
            WHERE b.memberId = @mid AND b.returned = 0
        ", con);

                da.SelectCommand.Parameters.AddWithValue("@mid", memberId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

    }
}


