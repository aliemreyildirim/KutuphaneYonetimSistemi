using System;
using System.Data;
using System.Windows.Forms;
using Kutuphane.BLL;

namespace KutuphaneYonetimSistemi
{
    public partial class BookRequestForm : Form
    {
        BookRequestService requestService = new BookRequestService();
        BookService bookService = new BookService();

        public BookRequestForm()
        {
            InitializeComponent();
        }

        private void BookRequestForm_Load(object sender, EventArgs e)
        {
            // Oturum + rol kontrolü
            if (Session.CurrentUser == null || Session.CurrentUser.Role != "Member")
            {
                MessageBox.Show("Bu sayfaya erişim yetkiniz yok");
                this.Close();
                return;
            }

            LoadBooks();       
            LoadMyRequests();  
        }

        // Kütüphanedeki kitapları gösterir
        void LoadBooks()
        {
            try
            {
                dataGridViewBooks.AutoGenerateColumns = true;
                dataGridViewBooks.DataSource = null;
                dataGridViewBooks.DataSource = bookService.GetBooks();

                // Gereksiz kolonları gizler
                if (dataGridViewBooks.Columns["bookId"] != null)
                    dataGridViewBooks.Columns["bookId"].Visible = false;

                if (dataGridViewBooks.Columns["stock"] != null)
                    dataGridViewBooks.Columns["stock"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kitaplar yüklenemedi: " + ex.Message);
            }
        }

        // Üyenin kendi talepleri
        void LoadMyRequests()
        {
            try
            {
                dataGridViewRequests.AutoGenerateColumns = true;
                dataGridViewRequests.DataSource = null;
                dataGridViewRequests.DataSource =
                    requestService.GetByMember(Session.CurrentUser.MemberId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talepler yüklenemedi: " + ex.Message);
            }
        }

        // Kitap seçilince textbox doldur
        private void dataGridViewBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtBookName.Text =
                    dataGridViewBooks.Rows[e.RowIndex].Cells["bookName"].Value.ToString();

                txtAuthor.Text =
                    dataGridViewBooks.Rows[e.RowIndex].Cells["author"].Value.ToString();
            }
        }

        // Kitap Talep Et
        private void btnRequest_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBookName.Text))
                {
                    MessageBox.Show("Kitap adı boş olamaz");
                    return;
                }

                requestService.Add(
                    Session.CurrentUser.MemberId,
                    txtBookName.Text,
                    txtAuthor.Text
                );

                MessageBox.Show("Kitap talebi oluşturuldu");

                txtBookName.Clear();
                txtAuthor.Clear();

                LoadMyRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}

