using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace Kutuphane.DAL
{
    public class LateReportDAL
    {
        public DataTable GetLateBorrows()
        {
            using (MySqlConnection con = DbConnection.GetConnection())
            {
                MySqlDataAdapter da = new MySqlDataAdapter(
                    @"SELECT 
                        bk.bookName AS 'Kitap Adı',
                        mb.name AS 'Üye Adı',
                        mb.surname AS 'Üye Soyadı',
                        br.borrowDate AS 'Ödünç Tarihi',
                         DATEDIFF(CURDATE(), br.borrowDate) AS 'Gecikme (Gün)'
                      FROM borrow br
                      JOIN books bk ON br.bookId = bk.bookId
                      JOIN members mb ON br.memberId = mb.memberId
                      WHERE br.returned = 0
                        AND DATEDIFF(CURDATE(), br.borrowDate) > 7
",
                    con);

                //gecikme gün sayısı 7 gün sınırını burda ekledik

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
} //geciken gün sayısı ve iade edilmemiş kitapları listelemek için bu kodu yazdık
