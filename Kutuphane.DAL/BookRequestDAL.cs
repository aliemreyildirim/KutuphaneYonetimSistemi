using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace Kutuphane.DAL
{
    public class BookRequestDAL
    {
        //  Üye kitap talebi ekler
        public void AddRequest(int memberId, string bookName, string author)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    @"INSERT INTO book_requests 
                      (memberId, bookName, author, requestDate, status)
                      VALUES (@m, @b, @a, CURDATE(), 'Pending')", con);

                cmd.Parameters.AddWithValue("@m", memberId);
                cmd.Parameters.AddWithValue("@b", bookName);
                cmd.Parameters.AddWithValue("@a", author);

                cmd.ExecuteNonQuery();
            }
        }


        //  Admin tüm talepleri görür
        public DataTable GetAllRequests()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
                    @"SELECT r.requestId,
                     r.memberId,
                     IFNULL(m.name, 'Üye Bulunamadı') AS name,
                     IFNULL(m.surname, '') AS surname,
                     r.bookName,
                     r.author,
                     r.requestDate,
                     r.status
              FROM book_requests r
              LEFT JOIN members m ON r.memberId = m.memberId", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }



        //  Üye sadece kendi taleplerini görür
        public DataTable GetRequestsByMember(int memberId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
                    @"SELECT bookName, author, requestDate, status
                      FROM book_requests
                      WHERE memberId = @m", con);

                da.SelectCommand.Parameters.AddWithValue("@m", memberId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        //Admin talep durumunu günceller ve kitap onaylanırsa sisteme kitap ekler
        public void UpdateStatus(int requestId, string status)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                MySqlTransaction tr = con.BeginTransaction();

                try
                {
                    // Talep bilgilerini al
                    MySqlCommand getCmd = new MySqlCommand(@"
                SELECT bookName, author
                FROM book_requests
                WHERE requestId = @id
            ", con, tr);

                    getCmd.Parameters.AddWithValue("@id", requestId);

                    MySqlDataReader dr = getCmd.ExecuteReader();

                    if (!dr.Read())
                        throw new Exception("Talep bulunamadı");

                    string bookName = dr["bookName"].ToString();
                    string author = dr["author"].ToString();
                    dr.Close();

                    
                    MySqlCommand statusCmd = new MySqlCommand(@"
                UPDATE book_requests
                SET status = @s
                WHERE requestId = @id
            ", con, tr);

                    statusCmd.Parameters.AddWithValue("@s", status);
                    statusCmd.Parameters.AddWithValue("@id", requestId);
                    statusCmd.ExecuteNonQuery();

                   
                    if (status == "Approved")
                    {
                        // kitap var mı?
                        MySqlCommand checkCmd = new MySqlCommand(@"
                    SELECT COUNT(*) FROM books
                    WHERE bookName = @bn AND author = @a
                ", con, tr);

                        checkCmd.Parameters.AddWithValue("@bn", bookName);
                        checkCmd.Parameters.AddWithValue("@a", author);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count == 0)
                        {
                            // yeni kitap ekle
                            MySqlCommand insertCmd = new MySqlCommand(@"
                        INSERT INTO books (bookName, author, stock)
                        VALUES (@bn, @a, 1)
                    ", con, tr);

                            insertCmd.Parameters.AddWithValue("@bn", bookName);
                            insertCmd.Parameters.AddWithValue("@a", author);
                            insertCmd.ExecuteNonQuery();
                        }                       
                    }

                    tr.Commit();
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }


        //  Talep onaylandığında kitap ekler ve talep durumunu günceller
        public void ApproveRequestAndAddBook(int requestId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                MySqlTransaction tr = con.BeginTransaction();

                try
                {
                    // Talep bilgilerini alır
                    MySqlCommand getCmd = new MySqlCommand(
                        @"SELECT bookName, author 
                     FROM book_requests 
                     WHERE requestId = @id", con, tr);

                    getCmd.Parameters.AddWithValue("@id", requestId);

                    MySqlDataReader dr = getCmd.ExecuteReader();

                    if (!dr.Read())
                        throw new Exception("Talep bulunamadı");

                    string bookName = dr["bookName"].ToString();
                    string author = dr["author"].ToString();
                    dr.Close();

                    // Kitap var mı kontrol et
                    MySqlCommand checkCmd = new MySqlCommand(
                        @"SELECT COUNT(*) 
                     FROM books 
                     WHERE bookName = @b AND author = @a", con, tr);

                    checkCmd.Parameters.AddWithValue("@b", bookName);
                    checkCmd.Parameters.AddWithValue("@a", author);

                    int bookCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                    // sadece kitap yoksa ekle
                    if (bookCount == 0)
                    {
                        MySqlCommand insertCmd = new MySqlCommand(
                            @"INSERT INTO books (bookName, author, stock) 
                             VALUES (@b, @a, 1)", con, tr);

                        insertCmd.Parameters.AddWithValue("@b", bookName);
                        insertCmd.Parameters.AddWithValue("@a", author);
                        insertCmd.ExecuteNonQuery();
                    }

                    // Talep durumunu Approved yap
                    MySqlCommand updateCmd = new MySqlCommand(
                        @"UPDATE book_requests 
                      SET status = 'Approved' 
                      WHERE requestId = @id", con, tr);

                    updateCmd.Parameters.AddWithValue("@id", requestId);
                    updateCmd.ExecuteNonQuery();

                    tr.Commit();
                }
                catch
                {
                    tr.Rollback();
                    throw;
                }
            }
        }

    }
}
