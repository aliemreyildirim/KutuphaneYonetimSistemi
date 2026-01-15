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
            {
                User user = userService.Login(txtUser.Text, txtPass.Text);

                if (user == null)
                {
                    MessageBox.Show("Hatalý giriþ");
                    return;
                }

                Session.CurrentUser = user;

                if (user.Role == "Admin" || user.Role == "Staff")
                {
                    BookForm bf = new BookForm();
                    bf.Show();
                }
                else if (user.Role == "Member")
                {
                    MemberPanelForm mp = new MemberPanelForm();
                    mp.Show();
                }

                this.Hide();
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}



