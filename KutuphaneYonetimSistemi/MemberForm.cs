using Kutuphane.BLL;
using Kutuphane.DAL;
using System;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class MemberForm : Form
    {
        // BLL katmanı
        MemberService memberService = new MemberService();

        public MemberForm()
        {
            InitializeComponent();
            LoadMembers();
        }

        // Üyeleri yükle
        void LoadMembers()
        {
            try
            {
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = memberService.GetMembers();

                // ID'leri gizle
                if (dataGridView1.Columns["MemberId"] != null)
                    dataGridView1.Columns["MemberId"].Visible = false;

                if (dataGridView1.Columns["UserId"] != null)
                    dataGridView1.Columns["UserId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Üye ekle
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                Member member = new Member
                {
                    Name = txtName.Text,
                    Surname = txtSurname.Text,
                    UserId = Session.CurrentUser.UserId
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

        // Grid'den seçilen üyeyi textboxlara doldur
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtName.Text = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                txtSurname.Text = dataGridView1.Rows[e.RowIndex].Cells["Surname"].Value.ToString();
            }
        }

        

        // Üye sil
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek üyeyi seçin");
                return;
            }

            int memberId = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["memberId"].Value);

            try
            {
                memberService.Delete(memberId);
                LoadMembers();
                MessageBox.Show("Üye silindi");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void MemberForm_Load(object sender, EventArgs e)
        {
        }
    }
}


