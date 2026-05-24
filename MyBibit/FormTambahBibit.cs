using System;
using System.Windows.Forms;
using MyBibit.Models;

namespace MyBibit
{
    public partial class FormTambahBibit : Form
    {
        BibitContext context = new BibitContext();

        public FormTambahBibit()
        {
            InitializeComponent();

            panel1.BackColor =
        Color.FromArgb(220, 255, 255, 255);
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            Bibit b = new Bibit();

            b.NamaBibit = txtNama.Text;
            b.Jenis = txtJenis.Text;
            b.Harga = int.Parse(txtHarga.Text);
            b.Stok = int.Parse(txtStok.Text);

            context.Insert(b);

            MessageBox.Show("Data berhasil ditambahkan!");

            this.Close(); //Nutup form stlh simpan
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}