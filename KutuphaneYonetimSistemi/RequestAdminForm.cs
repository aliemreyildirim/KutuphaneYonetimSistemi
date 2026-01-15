using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Kutuphane.BLL;


namespace KutuphaneYonetimSistemi
{
    public partial class RequestAdminForm : Form
    {
        BookRequestService service = new BookRequestService();
        private BookForm _bookForm;
       
        public RequestAdminForm(BookForm bookForm)
        {
            InitializeComponent();
            _bookForm = bookForm;
        }


        private void RequestAdminForm_Load(object sender, EventArgs e)
        {
            //  Sadece Admin girebilir
            if (Session.CurrentUser == null ||
                Session.CurrentUser.Role != "Admin")
            {
                MessageBox.Show("Bu ekrana erişim yetkiniz yok");
                this.Close();
                return;
            }

            LoadRequests();
        }

        void LoadRequests()
        {
            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = service.GetAll();

            //  ID kolonlarını gizler
            if (dataGridView1.Columns["requestId"] != null)
                dataGridView1.Columns["requestId"].Visible = false;

            if (dataGridView1.Columns["memberId"] != null)
                dataGridView1.Columns["memberId"].Visible = false;

            //  İsim kolonlarıı gizler
            if (dataGridView1.Columns["name"] != null)
                dataGridView1.Columns["name"].Visible = false;

            if (dataGridView1.Columns["surname"] != null)
                dataGridView1.Columns["surname"].Visible = false;
        }





        private void btnApprove_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir talep seçin");
                return;
            }

            int requestId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["requestId"].Value);

            service.UpdateStatus(requestId, "Approved");

            MessageBox.Show("Talep onaylandı");
            _bookForm?.RefreshBooks();  //bookforumu yeniler
            LoadRequests();
        }

        private void btnReject_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir talep seçin");
                return;
            }

            int requestId = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["requestId"].Value);

            service.UpdateStatus(requestId, "Rejected");

            MessageBox.Show("Talep reddedildi");
            LoadRequests();
        }
    }
}

