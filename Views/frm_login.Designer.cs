namespace Semana3_Tr1_Instpubs.Views
{
    partial class frm_login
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
            btn_Ingresar = new Button();
            label1 = new Label();
            label2 = new Label();
            txt_Usuario_Login = new TextBox();
            txt_Password_Login = new TextBox();
            pictureBox1 = new PictureBox();
            btn_Salir_Login = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_Ingresar
            // 
            btn_Ingresar.BackColor = Color.FromArgb(0, 119, 182);
            btn_Ingresar.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Ingresar.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Ingresar.FlatStyle = FlatStyle.Flat;
            btn_Ingresar.ForeColor = Color.White;
            btn_Ingresar.Location = new Point(14, 338);
            btn_Ingresar.Margin = new Padding(5);
            btn_Ingresar.Name = "btn_Ingresar";
            btn_Ingresar.Size = new Size(153, 45);
            btn_Ingresar.TabIndex = 0;
            btn_Ingresar.Text = "Ingresar";
            btn_Ingresar.UseVisualStyleBackColor = false;
            btn_Ingresar.Click += btn_Ingresar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(3, 4, 94);
            label1.Location = new Point(125, 126);
            label1.Name = "label1";
            label1.Size = new Size(106, 32);
            label1.TabIndex = 1;
            label1.Text = "Usuario: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(101, 220);
            label2.Name = "label2";
            label2.Size = new Size(139, 32);
            label2.TabIndex = 2;
            label2.Text = "Contraseña:";
            label2.Click += label2_Click;
            // 
            // txt_Usuario_Login
            // 
            txt_Usuario_Login.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Usuario_Login.Location = new Point(48, 168);
            txt_Usuario_Login.Name = "txt_Usuario_Login";
            txt_Usuario_Login.Size = new Size(257, 39);
            txt_Usuario_Login.TabIndex = 3;
            // 
            // txt_Password_Login
            // 
            txt_Password_Login.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Password_Login.Location = new Point(48, 269);
            txt_Password_Login.Name = "txt_Password_Login";
            txt_Password_Login.Size = new Size(257, 39);
            txt_Password_Login.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.account_username_people_avatar_profile_person_user_icon_258905__1_;
            pictureBox1.InitialImage = null;
            pictureBox1.Location = new Point(137, 37);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(76, 77);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btn_Salir_Login
            // 
            btn_Salir_Login.BackColor = Color.FromArgb(0, 180, 216);
            btn_Salir_Login.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Salir_Login.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Salir_Login.FlatStyle = FlatStyle.Flat;
            btn_Salir_Login.ForeColor = Color.White;
            btn_Salir_Login.Location = new Point(181, 338);
            btn_Salir_Login.Name = "btn_Salir_Login";
            btn_Salir_Login.Size = new Size(153, 45);
            btn_Salir_Login.TabIndex = 6;
            btn_Salir_Login.Text = "Salir";
            btn_Salir_Login.UseVisualStyleBackColor = false;
            btn_Salir_Login.Click += btn_Salir_Login_Click;
            // 
            // frm_login
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(346, 397);
            Controls.Add(btn_Salir_Login);
            Controls.Add(pictureBox1);
            Controls.Add(txt_Password_Login);
            Controls.Add(txt_Usuario_Login);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_Ingresar);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_login";
            Text = "Login";
            Load += frm_login_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_Ingresar;
        private Label label1;
        private Label label2;
        private TextBox txt_Usuario_Login;
        private TextBox txt_Password_Login;
        private PictureBox pictureBox1;
        private Button btn_Salir_Login;
    }
}