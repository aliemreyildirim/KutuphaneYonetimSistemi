using Kutuphane.BLL;
using Kutuphane.DAL;
using System;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class BorrowForm : Form
    {
        BorrowService borrowService = new BorrowService();
        BookService bookService = new BookService();
        MemberService memberService = new MemberService();
        ReturnService returnService = new ReturnService();

        public BorrowForm()
        {
            InitializeComponent();
        }

        private void BorrowForm_Load(object sender, EventArgs e)
        {
            SetupGrid();
            LoadComboBoxes();
            LoadBorrows();
        }

        // Comboboxlar
        void LoadComboBoxes()
        {
            cmbBook.DataSource = null;
            cmbBook.DataSource = bookService.GetBooks();
            cmbBook.DisplayMember = "bookName";
            cmbBook.ValueMember = "bookId";

            cmbMember.DataSource = null;
            cmbMember.DataSource = memberService.GetMembers();
            cmbMember.DisplayMember = "name";
            cmbMember.ValueMember = "memberId";
        }

        // Grid sadece 1 kere kurulur
        void SetupGrid()
        {
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.Columns.Clear();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "borrowId",
                DataPropertyName = "borrowId",
                Visible = false
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "bookId",
                DataPropertyName = "bookId",
                Visible = false
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Kitap",
                DataPropertyName = "bookName"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ad",
                DataPropertyName = "name"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Soyad",
                DataPropertyName = "surname"
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Ödünç Tarihi",
                DataPropertyName = "borrowDate"
            });
        }

        // Borrow listesi 
        void LoadBorrows()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = borrowService.GetBorrows();
            dataGridView1.ClearSelection();
        }

        // Ödünç ver
        private void btnBorrow_Click_1(object sender, EventArgs e)
        {
            try
            {
                Borrow borrow = new Borrow
                {
                    BookId = Convert.ToInt32(cmbBook.SelectedValue),
                    MemberId = Convert.ToInt32(cmbMember.SelectedValue)
                };

                borrowService.BorrowBook(borrow);

                MessageBox.Show("Kitap ödünç verildi");

                LoadComboBoxes();
                LoadBorrows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        // İade et
        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir kayıt seçin");
                return;
            }

            try
            {
                int borrowId = Convert.ToInt32(
                    dataGridView1.SelectedRows[0].Cells["borrowId"].Value);

                returnService.ReturnBook(borrowId);

                MessageBox.Show("Kitap başarıyla iade edildi");

                LoadComboBoxes();
                LoadBorrows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İade hatası:\n" + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}



