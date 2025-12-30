using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Kutuphane.DAL;
using System.Data;

namespace Kutuphane.BLL
{
    public class BookService
    {
        BookDAL bookDal = new BookDAL();

        // Kitap ekleme işlemini burdaa yaapr
        public void AddBook(Book book)
        {
            if (string.IsNullOrWhiteSpace(book.BookName))
                throw new System.Exception("Kitap adı boş olamaz");

            if (book.Stock < 1)
                throw new System.Exception("Stok en az 1 olmalı");  // Stok en az 1 olmalı (sıkıntı çıkarsa çıkar bunu)

            bookDal.Add(book);
        }

        // Kitapları listeleme
        public DataTable GetBooks()
        {
            return bookDal.GetAll();
        }
    }
}



