using Kutuphane.BLL;
using Kutuphane.DAL;
using System;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class MemberForm : Form
    {
        //  BLL katmanı
        MemberService memberService = new MemberService();

        public MemberForm()
        {
            InitializeComponent();
            LoadMembers();
        }

        
        void LoadMembers()
        {
            try
            {
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = memberService.GetMembers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        //  Üye ekleme (BLL üzerinden)
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                Member member = new Member
                {
                    Name = txtName.Text,
                    Surname = txtSurname.Text
                };

                memberService.AddMember(member);
                LoadMembers();

                MessageBox.Show("Üye başarıyla eklendi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("HATA: " + ex.Message);
            }
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}


