using System;
using System.Windows.Forms;
using MyBibit.Models;

namespace MyBibit
{
    public partial class FormLogin : Form
    {
        UserContext context = new UserContext();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Username dan password wajib diisi!");
                return;
            }

            bool berhasil = context.Login(username, password);

            if (berhasil)
            {
                MessageBox.Show("Login berhasil!");

                FormBibit form = new FormBibit();
                form.Show();

                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau password salah!");
            }
        }

        private void btnDaftar_Click(object sender, EventArgs e)
        {
            FormRegister form = new FormRegister();
            form.ShowDialog();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}