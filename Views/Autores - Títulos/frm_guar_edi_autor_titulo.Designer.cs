namespace Semana3_Tr1_Instpubs.Views.Autores___Títulos
{
    partial class frm_guar_edi_autor_titulo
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
            panel1 = new Panel();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Guardar_Autor_Titu = new Button();
            btn_Cancelar_Autor_Titu = new Button();
            panel2 = new Panel();
            cb_Id_Titulo = new ComboBox();
            cb_Id_Autor = new ComboBox();
            txt_Rega_Autor = new TextBox();
            label7 = new Label();
            txt_Orden_Autor = new TextBox();
            label6 = new Label();
            txt_Nombre_Titulo = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txt_Nombre_Autor = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(602, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(200, 9);
            label1.Name = "label1";
            label1.Size = new Size(182, 32);
            label1.TabIndex = 0;
            label1.Text = "CREAR / EDITAR";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btn_Guardar_Autor_Titu, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Autor_Titu, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 401);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(602, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Autor_Titu
            // 
            btn_Guardar_Autor_Titu.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Autor_Titu.Dock = DockStyle.Fill;
            btn_Guardar_Autor_Titu.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Autor_Titu.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Autor_Titu.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Autor_Titu.ForeColor = Color.White;
            btn_Guardar_Autor_Titu.Location = new Point(3, 3);
            btn_Guardar_Autor_Titu.Name = "btn_Guardar_Autor_Titu";
            btn_Guardar_Autor_Titu.Size = new Size(295, 62);
            btn_Guardar_Autor_Titu.TabIndex = 1;
            btn_Guardar_Autor_Titu.Text = "Guardar";
            btn_Guardar_Autor_Titu.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Autor_Titu
            // 
            btn_Cancelar_Autor_Titu.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Autor_Titu.Dock = DockStyle.Fill;
            btn_Cancelar_Autor_Titu.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Autor_Titu.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Autor_Titu.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Autor_Titu.ForeColor = Color.White;
            btn_Cancelar_Autor_Titu.Location = new Point(304, 3);
            btn_Cancelar_Autor_Titu.Name = "btn_Cancelar_Autor_Titu";
            btn_Cancelar_Autor_Titu.Size = new Size(295, 62);
            btn_Cancelar_Autor_Titu.TabIndex = 0;
            btn_Cancelar_Autor_Titu.Text = "Cancelar";
            btn_Cancelar_Autor_Titu.UseVisualStyleBackColor = false;
            btn_Cancelar_Autor_Titu.Click += btn_Cancelar_Autor_Titu_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(cb_Id_Titulo);
            panel2.Controls.Add(cb_Id_Autor);
            panel2.Controls.Add(txt_Rega_Autor);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txt_Orden_Autor);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Nombre_Titulo);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Nombre_Autor);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(602, 350);
            panel2.TabIndex = 4;
            // 
            // cb_Id_Titulo
            // 
            cb_Id_Titulo.BackColor = SystemColors.Window;
            cb_Id_Titulo.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Id_Titulo.FormattingEnabled = true;
            cb_Id_Titulo.Location = new Point(125, 125);
            cb_Id_Titulo.Name = "cb_Id_Titulo";
            cb_Id_Titulo.Size = new Size(381, 39);
            cb_Id_Titulo.TabIndex = 21;
            // 
            // cb_Id_Autor
            // 
            cb_Id_Autor.BackColor = SystemColors.Window;
            cb_Id_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Id_Autor.FormattingEnabled = true;
            cb_Id_Autor.Location = new Point(123, 12);
            cb_Id_Autor.Name = "cb_Id_Autor";
            cb_Id_Autor.Size = new Size(381, 39);
            cb_Id_Autor.TabIndex = 20;
            // 
            // txt_Rega_Autor
            // 
            txt_Rega_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Rega_Autor.Location = new Point(210, 295);
            txt_Rega_Autor.Name = "txt_Rega_Autor";
            txt_Rega_Autor.Size = new Size(381, 39);
            txt_Rega_Autor.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(3, 4, 94);
            label7.Location = new Point(12, 302);
            label7.Name = "label7";
            label7.Size = new Size(198, 32);
            label7.TabIndex = 10;
            label7.Text = "% Regalías Autor:";
            // 
            // txt_Orden_Autor
            // 
            txt_Orden_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Orden_Autor.Location = new Point(209, 240);
            txt_Orden_Autor.Name = "txt_Orden_Autor";
            txt_Orden_Autor.Size = new Size(381, 39);
            txt_Orden_Autor.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 247);
            label6.Name = "label6";
            label6.Size = new Size(192, 32);
            label6.TabIndex = 8;
            label6.Text = "Orden del Autor:";
            // 
            // txt_Nombre_Titulo
            // 
            txt_Nombre_Titulo.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nombre_Titulo.Location = new Point(189, 182);
            txt_Nombre_Titulo.Name = "txt_Nombre_Titulo";
            txt_Nombre_Titulo.Size = new Size(381, 39);
            txt_Nombre_Titulo.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(175, 32);
            label5.TabIndex = 6;
            label5.Text = "Nombre Título:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(107, 32);
            label4.TabIndex = 4;
            label4.Text = "Id Título:";
            // 
            // txt_Nombre_Autor
            // 
            txt_Nombre_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nombre_Autor.Location = new Point(189, 69);
            txt_Nombre_Autor.Name = "txt_Nombre_Autor";
            txt_Nombre_Autor.Size = new Size(381, 39);
            txt_Nombre_Autor.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(173, 32);
            label3.TabIndex = 2;
            label3.Text = "Nombre Autor:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(105, 32);
            label2.TabIndex = 0;
            label2.Text = "Id Autor:";
            // 
            // frm_guar_edi_autor_titulo
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(602, 469);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_autor_titulo";
            Text = "Autor - Título";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Guardar_Autor_Titu;
        private Button btn_Cancelar_Autor_Titu;
        private Panel panel2;
        private TextBox txt_Orden_Autor;
        private Label label6;
        private TextBox txt_Nombre_Titulo;
        private Label label5;
        private TextBox txt_Telefono_Autor;
        private Label label4;
        private TextBox txt_Nombre_Autor;
        private Label label3;
        private Label label2;
        private TextBox txt_Rega_Autor;
        private Label label7;
        private ComboBox cb_Id_Titulo;
        private ComboBox cb_Id_Autor;
    }
}