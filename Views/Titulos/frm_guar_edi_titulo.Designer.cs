namespace Semana3_Tr1_Instpubs.Views.Titulos
{
    partial class frm_guar_edi_titulo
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
            btn_Guardar_Tit = new Button();
            btn_Cancelar_Tit = new Button();
            panel2 = new Panel();
            cb_titulo = new ComboBox();
            dtp_Fecha_Publi = new DateTimePicker();
            cb_Titulo_Tipo = new ComboBox();
            txt_Titulo_Nota = new TextBox();
            txt_Titulo_Adel = new TextBox();
            label6 = new Label();
            txt_Titulo_Precio = new TextBox();
            txt_Titulo_Ventas_Anio = new TextBox();
            label5 = new Label();
            txt_Titulo_Regal = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txt_Titulo = new TextBox();
            label2 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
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
            panel1.Size = new Size(683, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(241, 9);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Tit, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Tit, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 572);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(683, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Tit
            // 
            btn_Guardar_Tit.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Tit.Dock = DockStyle.Fill;
            btn_Guardar_Tit.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Tit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Tit.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Tit.ForeColor = Color.White;
            btn_Guardar_Tit.Location = new Point(3, 3);
            btn_Guardar_Tit.Name = "btn_Guardar_Tit";
            btn_Guardar_Tit.Size = new Size(335, 62);
            btn_Guardar_Tit.TabIndex = 1;
            btn_Guardar_Tit.Text = "Guardar";
            btn_Guardar_Tit.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Tit
            // 
            btn_Cancelar_Tit.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Tit.Dock = DockStyle.Fill;
            btn_Cancelar_Tit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Tit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Tit.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Tit.ForeColor = Color.White;
            btn_Cancelar_Tit.Location = new Point(344, 3);
            btn_Cancelar_Tit.Name = "btn_Cancelar_Tit";
            btn_Cancelar_Tit.Size = new Size(336, 62);
            btn_Cancelar_Tit.TabIndex = 0;
            btn_Cancelar_Tit.Text = "Cancelar";
            btn_Cancelar_Tit.UseVisualStyleBackColor = false;
            btn_Cancelar_Tit.Click += btn_Cancelar_Autor_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(cb_titulo);
            panel2.Controls.Add(dtp_Fecha_Publi);
            panel2.Controls.Add(cb_Titulo_Tipo);
            panel2.Controls.Add(txt_Titulo_Nota);
            panel2.Controls.Add(txt_Titulo_Adel);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Titulo_Precio);
            panel2.Controls.Add(txt_Titulo_Ventas_Anio);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Titulo_Regal);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Titulo);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(683, 521);
            panel2.TabIndex = 4;
            // 
            // cb_titulo
            // 
            cb_titulo.BackColor = SystemColors.Window;
            cb_titulo.ForeColor = Color.FromArgb(3, 4, 94);
            cb_titulo.FormattingEnabled = true;
            cb_titulo.Location = new Point(218, 129);
            cb_titulo.Name = "cb_titulo";
            cb_titulo.Size = new Size(381, 39);
            cb_titulo.TabIndex = 21;
            // 
            // dtp_Fecha_Publi
            // 
            dtp_Fecha_Publi.CalendarForeColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Publi.CalendarTitleBackColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Publi.CalendarTitleForeColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Publi.Location = new Point(226, 417);
            dtp_Fecha_Publi.Name = "dtp_Fecha_Publi";
            dtp_Fecha_Publi.Size = new Size(419, 39);
            dtp_Fecha_Publi.TabIndex = 20;
            // 
            // cb_Titulo_Tipo
            // 
            cb_Titulo_Tipo.BackColor = SystemColors.Window;
            cb_Titulo_Tipo.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Titulo_Tipo.FormattingEnabled = true;
            cb_Titulo_Tipo.Location = new Point(132, 73);
            cb_Titulo_Tipo.Name = "cb_Titulo_Tipo";
            cb_Titulo_Tipo.Size = new Size(381, 39);
            cb_Titulo_Tipo.TabIndex = 19;
            // 
            // txt_Titulo_Nota
            // 
            txt_Titulo_Nota.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Titulo_Nota.Location = new Point(100, 467);
            txt_Titulo_Nota.Name = "txt_Titulo_Nota";
            txt_Titulo_Nota.Size = new Size(481, 39);
            txt_Titulo_Nota.TabIndex = 17;
            // 
            // txt_Titulo_Adel
            // 
            txt_Titulo_Adel.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Titulo_Adel.Location = new Point(132, 240);
            txt_Titulo_Adel.Name = "txt_Titulo_Adel";
            txt_Titulo_Adel.Size = new Size(381, 39);
            txt_Titulo_Adel.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 247);
            label6.Name = "label6";
            label6.Size = new Size(115, 32);
            label6.TabIndex = 8;
            label6.Text = "Adelanto:";
            // 
            // txt_Titulo_Precio
            // 
            txt_Titulo_Precio.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Titulo_Precio.Location = new Point(132, 182);
            txt_Titulo_Precio.Name = "txt_Titulo_Precio";
            txt_Titulo_Precio.Size = new Size(381, 39);
            txt_Titulo_Precio.TabIndex = 7;
            // 
            // txt_Titulo_Ventas_Anio
            // 
            txt_Titulo_Ventas_Anio.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Titulo_Ventas_Anio.Location = new Point(226, 354);
            txt_Titulo_Ventas_Anio.Name = "txt_Titulo_Ventas_Anio";
            txt_Titulo_Ventas_Anio.Size = new Size(355, 39);
            txt_Titulo_Ventas_Anio.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(84, 32);
            label5.TabIndex = 6;
            label5.Text = "Precio:";
            // 
            // txt_Titulo_Regal
            // 
            txt_Titulo_Regal.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Titulo_Regal.Location = new Point(180, 297);
            txt_Titulo_Regal.Name = "txt_Titulo_Regal";
            txt_Titulo_Regal.Size = new Size(381, 39);
            txt_Titulo_Regal.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(198, 32);
            label4.TabIndex = 4;
            label4.Text = "Editorial (pub_id):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(66, 32);
            label3.TabIndex = 2;
            label3.Text = "Tipo:";
            // 
            // txt_Titulo
            // 
            txt_Titulo.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Titulo.Location = new Point(132, 12);
            txt_Titulo.Name = "txt_Titulo";
            txt_Titulo.Size = new Size(381, 39);
            txt_Titulo.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(80, 32);
            label2.TabIndex = 0;
            label2.Text = "Título:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(3, 4, 94);
            label8.Location = new Point(13, 525);
            label8.Name = "label8";
            label8.Size = new Size(81, 32);
            label8.TabIndex = 16;
            label8.Text = "Notas:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(3, 4, 94);
            label9.Location = new Point(13, 468);
            label9.Name = "label9";
            label9.Size = new Size(216, 32);
            label9.TabIndex = 14;
            label9.Text = "Fecha Publicación: ";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.FromArgb(3, 4, 94);
            label10.Location = new Point(13, 412);
            label10.Name = "label10";
            label10.Size = new Size(210, 32);
            label10.TabIndex = 12;
            label10.Text = "Ventas Año (YTD): ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.FromArgb(3, 4, 94);
            label11.Location = new Point(13, 355);
            label11.Name = "label11";
            label11.Size = new Size(136, 32);
            label11.TabIndex = 10;
            label11.Text = "Regalía (%):";
            // 
            // frm_guar_edi_titulo
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(683, 640);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_titulo";
            Text = "Título";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Guardar_Tit;
        private Button btn_Cancelar_Tit;
        private Panel panel2;
        private TextBox txt_Titulo_Adel;
        private Label label6;
        private TextBox txt_Titulo_Precio;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txt_Titulo;
        private Label label2;
        private TextBox txt_Titulo_Nota;
        private Label label8;
        private Label label9;
        private TextBox txt_Titulo_Ventas_Anio;
        private Label label10;
        private TextBox txt_Titulo_Regal;
        private Label label11;
        private ComboBox cb_Titulo_Tipo;
        private DateTimePicker dtp_Fecha_Publi;
        private ComboBox cb_titulo;
    }
}