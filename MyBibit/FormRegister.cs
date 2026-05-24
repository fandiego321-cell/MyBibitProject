using System;
using System.Windows.Forms;
using MyBibit.Models;

namespace MyBibit
{
    public partial class FormRegister : Form
    {
        UserContext context = new UserContext();

        public FormRegister()
        {
            InitializeComponent();
        }

        private void btnRegisterNow_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Username dan password wajib diisi!");
                return;
            }

            User user = new User();
            user.Username = username;
            user.Password = password;

            context.Register(user);

            MessageBox.Show("Register berhasil! Silakan login.");
            this.Close();
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }
    }
}