using System;
using System.Windows.Forms;
using MyBibit.Models;

namespace MyBibit
{
    public partial class FormBibit : Form
    {
        BibitContext context = new BibitContext();
        int selectedId = -1;

        public FormBibit()
        {
            InitializeComponent();
            TampilData();
        }

        public void TampilData()
        {
            dgvBibit.DataSource = context.GetAll();
        }

        private void FormBibit_Load(object sender, EventArgs e)
        {
        }

        private void dgvBibit_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedId = Convert.ToInt32(
                    dgvBibit.Rows[e.RowIndex].Cells["IdBibit"].Value
                );
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            FormTambahBibit form = new FormTambahBibit();
            form.ShowDialog();
            TampilData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                var data = context.GetAll().Find(x => x.IdBibit == selectedId);

                if (data != null)
                {
                    FormEditBibit form = new FormEditBibit(data);
                    form.ShowDialog();
                    TampilData();
                }
                else
                {
                    MessageBox.Show("Data tidak ditemukan!");
                }
            }
            else
            {
                MessageBox.Show("Pilih data dulu!");
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (selectedId != -1)
            {
                context.Delete(selectedId);
                TampilData();
                MessageBox.Show("Data berhasil dihapus!");
            }
            else
            {
                MessageBox.Show("Pilih data dulu!");
            }
        }

        //Logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin form = new FormLogin();
            form.Show();
            this.Close();
        }

        private void lblJudul_Click(object sender, EventArgs e)
        {

        }

        private void dgvBibit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}