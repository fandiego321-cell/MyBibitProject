namespace MyBibit
{
    partial class FormRegister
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            btnRegisterNow = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.WhiteSmoke;
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.Location = new Point(306, 217);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(308, 37);
            txtUsername.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.WhiteSmoke;
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(306, 297);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(308, 37);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.WhiteSmoke;
            textBox1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.DarkGreen;
            textBox1.Location = new Point(273, 180);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(103, 34);
            textBox1.TabIndex = 3;
            textBox1.Text = "Username ";
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.WhiteSmoke;
            textBox2.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.DarkGreen;
            textBox2.Location = new Point(273, 260);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(103, 34);
            textBox2.TabIndex = 4;
            textBox2.Text = "Password ";
            // 
            // btnRegisterNow
            // 
            btnRegisterNow.BackColor = Color.SeaGreen;
            btnRegisterNow.FlatStyle = FlatStyle.Flat;
            btnRegisterNow.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegisterNow.ForeColor = Color.White;
            btnRegisterNow.Location = new Point(373, 340);
            btnRegisterNow.Name = "btnRegisterNow";
            btnRegisterNow.Size = new Size(169, 39);
            btnRegisterNow.TabIndex = 5;
            btnRegisterNow.Text = "Register Now";
            btnRegisterNow.UseVisualStyleBackColor = false;
            btnRegisterNow.Click += btnRegisterNow_Click;
            // 
            // FormRegister
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.AliceBlue;
            BackgroundImage = Properties.Resources.Registrasi_Form;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnRegisterNow);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "FormRegister";
            Text = "FormRegister";
            Load += FormRegister_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button btnRegisterNow;
    }
}