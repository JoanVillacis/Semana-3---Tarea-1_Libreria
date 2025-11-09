namespace Semana3_Tr1_Instpubs.Views.Ventas
{
    partial class frm_guar_edi_tienda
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
            btn_Guardar_Tienda = new Button();
            btn_Cancelar_Tienda = new Button();
            panel2 = new Panel();
            txt_Cod_Pos_Tienda = new TextBox();
            label6 = new Label();
            txt_Estado_Tienda = new TextBox();
            label5 = new Label();
            txt_Ciudad_Tienda = new TextBox();
            label4 = new Label();
            txt_Dirrecion_Autor = new TextBox();
            label3 = new Label();
            txt_Nombre_Tienda = new TextBox();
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
            panel1.Size = new Size(579, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(165, 9);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Tienda, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Tienda, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 347);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(579, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Tienda
            // 
            btn_Guardar_Tienda.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Tienda.Dock = DockStyle.Fill;
            btn_Guardar_Tienda.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Tienda.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Tienda.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Tienda.ForeColor = Color.White;
            btn_Guardar_Tienda.Location = new Point(3, 3);
            btn_Guardar_Tienda.Name = "btn_Guardar_Tienda";
            btn_Guardar_Tienda.Size = new Size(283, 62);
            btn_Guardar_Tienda.TabIndex = 1;
            btn_Guardar_Tienda.Text = "Guardar";
            btn_Guardar_Tienda.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Tienda
            // 
            btn_Cancelar_Tienda.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Tienda.Dock = DockStyle.Fill;
            btn_Cancelar_Tienda.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Tienda.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Tienda.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Tienda.ForeColor = Color.White;
            btn_Cancelar_Tienda.Location = new Point(292, 3);
            btn_Cancelar_Tienda.Name = "btn_Cancelar_Tienda";
            btn_Cancelar_Tienda.Size = new Size(284, 62);
            btn_Cancelar_Tienda.TabIndex = 0;
            btn_Cancelar_Tienda.Text = "Cancelar";
            btn_Cancelar_Tienda.UseVisualStyleBackColor = false;
            btn_Cancelar_Tienda.Click += btn_Cancelar_Tienda_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(txt_Cod_Pos_Tienda);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Estado_Tienda);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Ciudad_Tienda);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Dirrecion_Autor);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Nombre_Tienda);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(579, 296);
            panel2.TabIndex = 4;
            // 
            // txt_Cod_Pos_Tienda
            // 
            txt_Cod_Pos_Tienda.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Cod_Pos_Tienda.Location = new Point(183, 240);
            txt_Cod_Pos_Tienda.Name = "txt_Cod_Pos_Tienda";
            txt_Cod_Pos_Tienda.Size = new Size(381, 39);
            txt_Cod_Pos_Tienda.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 247);
            label6.Name = "label6";
            label6.Size = new Size(165, 32);
            label6.TabIndex = 8;
            label6.Text = "Código Postal:";
            // 
            // txt_Estado_Tienda
            // 
            txt_Estado_Tienda.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Estado_Tienda.Location = new Point(128, 182);
            txt_Estado_Tienda.Name = "txt_Estado_Tienda";
            txt_Estado_Tienda.Size = new Size(381, 39);
            txt_Estado_Tienda.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(89, 32);
            label5.TabIndex = 6;
            label5.Text = "Estado:";
            // 
            // txt_Ciudad_Tienda
            // 
            txt_Ciudad_Tienda.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Ciudad_Tienda.Location = new Point(128, 125);
            txt_Ciudad_Tienda.Name = "txt_Ciudad_Tienda";
            txt_Ciudad_Tienda.Size = new Size(381, 39);
            txt_Ciudad_Tienda.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(94, 32);
            label4.TabIndex = 4;
            label4.Text = "Ciudad:";
            // 
            // txt_Dirrecion_Autor
            // 
            txt_Dirrecion_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Dirrecion_Autor.Location = new Point(128, 69);
            txt_Dirrecion_Autor.Name = "txt_Dirrecion_Autor";
            txt_Dirrecion_Autor.Size = new Size(381, 39);
            txt_Dirrecion_Autor.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(119, 32);
            label3.TabIndex = 2;
            label3.Text = "Dirección:";
            // 
            // txt_Nombre_Tienda
            // 
            txt_Nombre_Tienda.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nombre_Tienda.Location = new Point(128, 12);
            txt_Nombre_Tienda.Name = "txt_Nombre_Tienda";
            txt_Nombre_Tienda.Size = new Size(381, 39);
            txt_Nombre_Tienda.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(114, 32);
            label2.TabIndex = 0;
            label2.Text = "Nombre: ";
            // 
            // frm_guar_edi_tienda
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(579, 415);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_tienda";
            Text = "Tienda";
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
        private Button btn_Guardar_Tienda;
        private Button btn_Cancelar_Tienda;
        private Panel panel2;
        private TextBox txt_Cod_Pos_Tienda;
        private Label label6;
        private TextBox txt_Estado_Tienda;
        private Label label5;
        private TextBox txt_Ciudad_Tienda;
        private Label label4;
        private TextBox txt_Dirrecion_Autor;
        private Label label3;
        private TextBox txt_Nombre_Tienda;
        private Label label2;
    }
}