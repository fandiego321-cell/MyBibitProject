namespace MyBibit
{
    partial class FormTambahBibit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNama = new TextBox();
            txtJenis = new TextBox();
            txtHarga = new TextBox();
            txtStok = new TextBox();
            btnSimpan = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label5 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtNama
            // 
            txtNama.BackColor = Color.Honeydew;
            txtNama.BorderStyle = BorderStyle.FixedSingle;
            txtNama.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNama.Location = new Point(234, 8);
            txtNama.Multiline = true;
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(180, 30);
            txtNama.TabIndex = 0;
            // 
            // txtJenis
            // 
            txtJenis.BackColor = Color.Honeydew;
            txtJenis.BorderStyle = BorderStyle.FixedSingle;
            txtJenis.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJenis.Location = new Point(234, 88);
            txtJenis.Multiline = true;
            txtJenis.Name = "txtJenis";
            txtJenis.Size = new Size(180, 30);
            txtJenis.TabIndex = 1;
            // 
            // txtHarga
            // 
            txtHarga.BackColor = Color.Honeydew;
            txtHarga.BorderStyle = BorderStyle.FixedSingle;
            txtHarga.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHarga.Location = new Point(234, 155);
            txtHarga.Multiline = true;
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(180, 30);
            txtHarga.TabIndex = 2;
            // 
            // txtStok
            // 
            txtStok.BackColor = Color.Honeydew;
            txtStok.BorderStyle = BorderStyle.FixedSingle;
            txtStok.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStok.Location = new Point(234, 222);
            txtStok.Multiline = true;
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(180, 30);
            txtStok.TabIndex = 3;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.SeaGreen;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(149, 285);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(160, 40);
            btnSimpan.TabIndex = 4;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // label1
            // 
            label1.BackColor = Color.Honeydew;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGreen;
            label1.Location = new Point(32, 8);
            label1.Name = "label1";
            label1.Size = new Size(180, 30);
            label1.TabIndex = 7;
            label1.Text = "Nama Bibit";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.Honeydew;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(32, 88);
            label2.Name = "label2";
            label2.Size = new Size(180, 30);
            label2.TabIndex = 11;
            label2.Text = "Jenis Bibit";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = Color.Honeydew;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(32, 155);
            label3.Name = "label3";
            label3.Size = new Size(180, 30);
            label3.TabIndex = 12;
            label3.Text = "Harga Bibit";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.BackColor = Color.Honeydew;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkGreen;
            label5.Location = new Point(32, 222);
            label5.Name = "label5";
            label5.Size = new Size(180, 30);
            label5.TabIndex = 13;
            label5.Text = "Stok Bibit";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnSimpan);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(txtStok);
            panel1.Controls.Add(txtHarga);
            panel1.Controls.Add(txtJenis);
            panel1.Controls.Add(txtNama);
            panel1.Location = new Point(325, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(463, 339);
            panel1.TabIndex = 14;
            panel1.Paint += panel1_Paint;
            // 
            // FormTambahBibit
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            BackgroundImage = Properties.Resources.tambah_biji_adine;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "FormTambahBibit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormTambahBibit";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtNama;
        private TextBox txtJenis;
        private TextBox txtHarga;
        private TextBox txtStok;
        private Button btnSimpan;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label5;
        private Panel panel1;
    }
}