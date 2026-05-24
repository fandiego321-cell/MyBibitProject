using MyBibit;
using MyBibit.Models;
using System;
using System.Windows.Forms;

namespace MyBibit
{
    public partial class FormEditBibit : Form
    {
        BibitContext context = new BibitContext();
        Bibit bibit; //Data yg mau diedit

        //Constructor terima data
        public FormEditBibit(Bibit b)
        {
            InitializeComponent();
            bibit = b;

            panel1.BackColor =
        Color.FromArgb(220, 255, 255, 255);

            //Isi Txtbox dari data
            txtNama.Text = b.NamaBibit;
            txtJenis.Text = b.Jenis;
            txtHarga.Text = b.Harga.ToString();
            txtStok.Text = b.Stok.ToString();
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            try
            {
                //Update isi object
                bibit.NamaBibit = txtNama.Text;
                bibit.Jenis = txtJenis.Text;
                bibit.Harga = int.Parse(txtHarga.Text);
                bibit.Stok = int.Parse(txtStok.Text);

                context.Update(bibit);

                MessageBox.Show("Data berhasil diupdate!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

