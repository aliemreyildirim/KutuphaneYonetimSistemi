using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace Kutuphane.DAL
{
    public class BookDAL
    {
        public void Add(Book book)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO books(bookName, author, stock) VALUES (@n,@a,@s)", con);

                cmd.Parameters.AddWithValue("@n", book.BookName);
                cmd.Parameters.AddWithValue("@a", book.Author);
                cmd.Parameters.AddWithValue("@s", book.Stock);

                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAll()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da =
                    new MySqlDataAdapter("SELECT * FROM books", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }



        public void DecreaseStock(int bookId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE books SET stock = stock - 1 WHERE bookId = @id AND stock > 0", con);

                cmd.Parameters.AddWithValue("@id", bookId);
                cmd.ExecuteNonQuery();
            }
        } //borrow kısmını kitap stoğunu azaltmak için buraya koyduk bu kodu

        public void UpdateStock(int bookId, int stock)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();

                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE books SET stock = @s WHERE bookId = @id", con);

                cmd.Parameters.AddWithValue("@s", stock);
                cmd.Parameters.AddWithValue("@id", bookId);

                cmd.ExecuteNonQuery();
            }
        }



    }
}