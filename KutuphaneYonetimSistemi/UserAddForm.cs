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
    public partial class UserAddForm : Form
    {
        UserService userService = new UserService();

        public UserAddForm()
        {
            InitializeComponent();
        }



        private void btnSave_Click_1(object sender, EventArgs e)
        {

            if (txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Boş alan bırakmayın");
                return;
            }

            userService.AddUser(
                txtUsername.Text,
                txtPassword.Text,
                cmbRole.Text
            );

            MessageBox.Show("Kullanıcı eklendi");
        }

        private void UserAddForm_Load(object sender, EventArgs e)
        {

        }
    }
}

