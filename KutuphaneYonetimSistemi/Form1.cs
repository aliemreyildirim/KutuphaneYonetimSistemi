using Kutuphane.BLL;
using System;
using System.Windows.Forms;

namespace KutuphaneYonetimSistemi
{
    public partial class Form1 : Form
    {
        UserService userService = new UserService();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text;
            string password = txtPass.Text;

            User user = userService.Login(username, password);

            if (user == null)
            {
                MessageBox.Show("Kullanýcý adý veya þifre hatalý");
                return;
            }

            // ?? OTURUMU BAÞLAT
            Session.CurrentUser = user;

            // ?? ROLE GÖRE YÖNLENDÝR
            if (user.Role == "Member")
            {
                MemberMainForm mmf = new MemberMainForm();
                mmf.Show();
            }
            else
            {
                BookForm bf = new BookForm(); // Admin & Staff
                bf.Show();
            }

            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}



