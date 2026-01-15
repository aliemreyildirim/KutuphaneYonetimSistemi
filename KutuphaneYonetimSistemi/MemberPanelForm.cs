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
    public partial class MemberPanelForm : Form
    {
        BorrowService borrowService = new BorrowService();

        public MemberPanelForm()
        {
            InitializeComponent();
        }

        private void MemberPanelForm_Load(object sender, EventArgs e)
        {
            LoadMyBooks();
        }

        void LoadMyBooks()
        {
            try
            {
                int memberId = Session.CurrentUser.UserId;

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = borrowService.GetBorrowsByMember(memberId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
       
        private void btnRequest_Click_1(object sender, EventArgs e)
        {
            {
                //Oturum kontrolü
                if (Session.CurrentUser == null)
                {
                    MessageBox.Show("Oturum bulunamadı");
                    return;
                }

                //Sadece Member açabilir
                if (Session.CurrentUser.Role != "Member")
                {
                    MessageBox.Show("Bu işlem sadece üyeler içindir");
                    return;
                }

                //Kitap Talep Formu aç
                BookRequestForm brf = new BookRequestForm();
                brf.Show();
            }
        }
    }
}

