using Kutuphane.BLL;
using Kutuphane.DAL;
using System;
using System.Data;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class BookForm : Form
    {
        
        BookService bookService = new BookService();

        public BookForm()
        {
            InitializeComponent();
            LoadBooks(); // Form açılır açılmaz kitapları yükler
        }

        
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



        //Kitap ekleme 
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



        // Üye formu açma 
        private void btnMember_Click(object sender, EventArgs e)
        {
            MemberForm mf = new MemberForm();
            mf.Show();
        }

        // Ödünç formu açma
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            BorrowForm bf = new BorrowForm();
            bf.Show();
        }

        private void BookForm_Load(object sender, EventArgs e)
        {
            //oturum ve rol kontrolü

            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Oturum bulunamadı");
                this.Close();
                return;
            }

            string role = Session.CurrentUser.Role;

           
            if (role == "Member")
            {
                MessageBox.Show("Bu alana erişim yetkiniz yok");
                this.Close();
                return;
            }

            
            if (role == "Staff")
            {
                btnReport.Visible = false;      
                btnRequests.Visible = false;    
                btnUserAdd.Visible = false;     
           
            }
        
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

        private void btnUserAdd_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser.Role != "Admin")
            {
                MessageBox.Show("Yetkiniz yok");
                return;
            }

            UserAddForm uf = new UserAddForm();
            uf.ShowDialog();
        }

        private void btnRequests_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser.Role != "Admin")
            {
                MessageBox.Show("Bu alana sadece admin erişebilir");
                return;
            }

            RequestAdminForm raf = new RequestAdminForm(this);
            raf.Show();
        }


        private void btnBookRequest_Click(object sender, EventArgs e)
        {
            new BookRequestForm().Show();
        }

        public void RefreshBooks()
        {
            LoadBooks();
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kitap seçin");
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];
            int bookId = Convert.ToInt32(row.Cells["bookId"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Yeni stok miktarını girin:", "Stok Güncelle", "0");

            if (!int.TryParse(input, out int newStock) || newStock < 0)
            {
                MessageBox.Show("Geçersiz stok değeri");
                return;
            }

            bookService.UpdateStock(bookId, newStock);

            MessageBox.Show("Stok güncellendi");
            LoadBooks();
        }
    }
}





