using Kutuphane.BLL;
using Kutuphane.DAL;
using System;
using System.Data;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class BookForm : Form
    {
        // 🔹 BLL nesnesi
        BookService bookService = new BookService();

        public BookForm()
        {
            InitializeComponent();
            LoadBooks(); // Form açılır açılmaz kitapları yükle
        }

        // 🔹 Artık MySQL yok, SQL yok
        void LoadBooks()
        {
            try
            {
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = bookService.GetBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 🔹 Kitap ekleme (BLL üzerinden)
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                Book book = new Book
                {
                    BookName = txtBookName.Text,
                    Author = txtAuthor.Text,
                    Stock = (int)numStock.Value
                };

                bookService.AddBook(book);
                LoadBooks();

                MessageBox.Show("Kitap başarıyla eklendi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }

        // 🔹 Üye formu açma (AYNI)
        private void btnMember_Click(object sender, EventArgs e)
        {
            MemberForm mf = new MemberForm();
            mf.Show();
        }

        // 🔹 Ödünç formu açma (AYNI)
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            BorrowForm bf = new BorrowForm();
            bf.Show();
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void txtAuthor_TextChanged(object sender, EventArgs e)
        {
        }



        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm rf = new ReportForm();
            rf.Show();

        }
    }
}




