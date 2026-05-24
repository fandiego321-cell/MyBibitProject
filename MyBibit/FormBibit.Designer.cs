namespace MyBibit
{
    partial class FormBibit
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvBibit = new DataGridView();
            btnTambah = new Button();
            btnEdit = new Button();
            btnHapus = new Button();
            lblJudul = new Label();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBibit).BeginInit();
            SuspendLayout();
            // 
            // dgvBibit
            // 
            dgvBibit.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBibit.BackgroundColor = Color.White;
            dgvBibit.BorderStyle = BorderStyle.None;
            dgvBibit.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBibit.Location = new Point(43, 103);
            dgvBibit.Name = "dgvBibit";
            dgvBibit.RowHeadersWidth = 62;
            dgvBibit.Size = new Size(844, 221);
            dgvBibit.TabIndex = 4;
            dgvBibit.CellClick += dgvBibit_CellClick;
            dgvBibit.CellContentClick += dgvBibit_CellContentClick;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = Color.SeaGreen;
            btnTambah.FlatStyle = FlatStyle.Flat;
            btnTambah.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTambah.ForeColor = Color.White;
            btnTambah.Location = new Point(43, 361);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(164, 42);
            btnTambah.TabIndex = 5;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.SeaGreen;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(270, 361);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(164, 42);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnHapus
            // 
            btnHapus.BackColor = Color.IndianRed;
            btnHapus.FlatStyle = FlatStyle.Flat;
            btnHapus.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHapus.ForeColor = Color.White;
            btnHapus.Location = new Point(723, 361);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(164, 42);
            btnHapus.TabIndex = 7;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.BackColor = Color.WhiteSmoke;
            lblJudul.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = Color.DarkGreen;
            lblJudul.Location = new Point(270, 40);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(383, 45);
            lblJudul.TabIndex = 8;
            lblJudul.Text = "Sistem Manajemen Bibit";
            lblJudul.Click += lblJudul_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.DimGray;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(500, 361);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(164, 42);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Lougout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // FormBibit
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            BackgroundImage = Properties.Resources.file_0000000081b47208bd3ccd7be75a4ff4;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(916, 449);
            Controls.Add(btnLogout);
            Controls.Add(lblJudul);
            Controls.Add(btnHapus);
            Controls.Add(btnEdit);
            Controls.Add(btnTambah);
            Controls.Add(dgvBibit);
            Name = "FormBibit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistem Manajemen Bibit";
            Load += FormBibit_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBibit).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvBibit;
        private Button btnTambah;
        private Button btnEdit;
        private Button btnHapus;
        private Label lblJudul;
        private Button btnLogout;
    }
}
