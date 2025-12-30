using MySql.Data.MySqlClient;
using System;

namespace Kutuphane.DAL
{
    public class ReturnDAL
    {
        public void ReturnBook(int borrowId)
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                con.Open();
                MySqlTransaction tr = con.BeginTransaction();

                try
                {
                    //  Borrow tablosundan bookId al
                    MySqlCommand getCmd = new MySqlCommand(
                        "SELECT bookId FROM borrow WHERE borrowId = @bid",
                        con, tr);

                    getCmd.Parameters.AddWithValue("@bid", borrowId);

                    object result = getCmd.ExecuteScalar();
                    if (result == null)
                        throw new Exception("Borrow kaydı bulunamadı");

                    int bookId = Convert.ToInt32(result);

                    // Borrow'u iade edildi olarak işaretle
                    MySqlCommand borrowCmd = new MySqlCommand(
                        "UPDATE borrow SET returned = 1 WHERE borrowId = @bid",
                        con, tr);

                    borrowCmd.Parameters.AddWithValue("@bid", borrowId);
                    borrowCmd.ExecuteNonQuery();

                    //  Kitap stoğunu 1 artır
                    MySqlCommand stockCmd = new MySqlCommand(
                        "UPDATE books SET stock = stock + 1 WHERE bookId = @kid",
                        con, tr);

                    stockCmd.Parameters.AddWithValue("@kid", bookId);
                    stockCmd.ExecuteNonQuery();

                    //  Her şey okeyse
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
