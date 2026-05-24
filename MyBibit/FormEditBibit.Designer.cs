namespace MyBibit
{
    partial class FormEditBibit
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtNama = new TextBox();
            txtJenis = new TextBox();
            txtHarga = new TextBox();
            txtStok = new TextBox();
            btnSimpan = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtNama
            // 
            txtNama.BackColor = Color.Honeydew;
            txtNama.BorderStyle = BorderStyle.FixedSingle;
            txtNama.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNama.Location = new Point(584, 126);
            txtNama.Multiline = true;
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(186, 30);
            txtNama.TabIndex = 1;
            // 
            // txtJenis
            // 
            txtJenis.BackColor = Color.Honeydew;
            txtJenis.BorderStyle = BorderStyle.FixedSingle;
            txtJenis.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtJenis.Location = new Point(584, 173);
            txtJenis.Multiline = true;
            txtJenis.Name = "txtJenis";
            txtJenis.Size = new Size(186, 30);
            txtJenis.TabIndex = 2;
            // 
            // txtHarga
            // 
            txtHarga.BackColor = Color.Honeydew;
            txtHarga.BorderStyle = BorderStyle.FixedSingle;
            txtHarga.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHarga.Location = new Point(584, 225);
            txtHarga.Multiline = true;
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(186, 30);
            txtHarga.TabIndex = 3;
            // 
            // txtStok
            // 
            txtStok.BackColor = Color.Honeydew;
            txtStok.BorderStyle = BorderStyle.FixedSingle;
            txtStok.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtStok.Location = new Point(584, 272);
            txtStok.Multiline = true;
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(186, 30);
            txtStok.TabIndex = 4;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.SeaGreen;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(122, 265);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(243, 40);
            btnSimpan.TabIndex = 5;
            btnSimpan.Text = "Update";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.WhiteSmoke;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGreen;
            label1.Location = new Point(423, 129);
            label1.Name = "label1";
            label1.Size = new Size(119, 28);
            label1.TabIndex = 6;
            label1.Text = "Nama Bibit";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkGreen;
            label2.Location = new Point(483, 175);
            label2.Name = "label2";
            label2.Size = new Size(59, 28);
            label2.TabIndex = 7;
            label2.Text = "Jenis";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.WhiteSmoke;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkGreen;
            label3.Location = new Point(473, 228);
            label3.Name = "label3";
            label3.Size = new Size(69, 28);
            label3.TabIndex = 8;
            label3.Text = "Harga";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.WhiteSmoke;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkGreen;
            label4.Location = new Point(488, 275);
            label4.Name = "label4";
            label4.Size = new Size(54, 28);
            label4.TabIndex = 9;
            label4.Text = "Stok";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnSimpan);
            panel1.Location = new Point(405, 68);
            panel1.Name = "panel1";
            panel1.Size = new Size(383, 322);
            panel1.TabIndex = 15;
            panel1.Paint += panel1_Paint;
            // 
            // FormEditBibit
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            BackgroundImage = Properties.Resources.sparta;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtStok);
            Controls.Add(txtHarga);
            Controls.Add(txtJenis);
            Controls.Add(txtNama);
            Controls.Add(panel1);
            Name = "FormEditBibit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormEditBibit";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtNama;
        private TextBox txtJenis;
        private TextBox txtHarga;
        private TextBox txtStok;
        private Button btnSimpan;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Panel panel1;
    }
}