namespace Semana3_Tr1_Instpubs.Views.Autores
{
    partial class frm_guar_edi_autor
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
            panel2 = new Panel();
            txt_Estado_Autor = new TextBox();
            label6 = new Label();
            txt_Ciudad_Autor = new TextBox();
            label5 = new Label();
            txt_Telefono_Autor = new TextBox();
            label4 = new Label();
            txt_Apellido_Autor = new TextBox();
            label3 = new Label();
            txt_Nombre_Autor = new TextBox();
            label2 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Guardar_Autor = new Button();
            btn_Cancelar_Autor = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(521, 51);
            panel1.TabIndex = 0;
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
            label1.Click += label1_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(txt_Estado_Autor);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Ciudad_Autor);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Telefono_Autor);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Apellido_Autor);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Nombre_Autor);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(521, 374);
            panel2.TabIndex = 1;
            // 
            // txt_Estado_Autor
            // 
            txt_Estado_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Estado_Autor.Location = new Point(128, 240);
            txt_Estado_Autor.Name = "txt_Estado_Autor";
            txt_Estado_Autor.Size = new Size(381, 39);
            txt_Estado_Autor.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 247);
            label6.Name = "label6";
            label6.Size = new Size(96, 32);
            label6.TabIndex = 8;
            label6.Text = "Estado: ";
            // 
            // txt_Ciudad_Autor
            // 
            txt_Ciudad_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Ciudad_Autor.Location = new Point(128, 182);
            txt_Ciudad_Autor.Name = "txt_Ciudad_Autor";
            txt_Ciudad_Autor.Size = new Size(381, 39);
            txt_Ciudad_Autor.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(101, 32);
            label5.TabIndex = 6;
            label5.Text = "Ciudad: ";
            // 
            // txt_Telefono_Autor
            // 
            txt_Telefono_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Telefono_Autor.Location = new Point(128, 125);
            txt_Telefono_Autor.Name = "txt_Telefono_Autor";
            txt_Telefono_Autor.Size = new Size(381, 39);
            txt_Telefono_Autor.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(119, 32);
            label4.TabIndex = 4;
            label4.Text = "Teléfono: ";
            // 
            // txt_Apellido_Autor
            // 
            txt_Apellido_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Apellido_Autor.Location = new Point(128, 69);
            txt_Apellido_Autor.Name = "txt_Apellido_Autor";
            txt_Apellido_Autor.Size = new Size(381, 39);
            txt_Apellido_Autor.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(107, 32);
            label3.TabIndex = 2;
            label3.Text = "Apellido:";
            // 
            // txt_Nombre_Autor
            // 
            txt_Nombre_Autor.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nombre_Autor.Location = new Point(128, 12);
            txt_Nombre_Autor.Name = "txt_Nombre_Autor";
            txt_Nombre_Autor.Size = new Size(381, 39);
            txt_Nombre_Autor.TabIndex = 1;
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
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btn_Guardar_Autor, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Autor, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 357);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(521, 68);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btn_Guardar_Autor
            // 
            btn_Guardar_Autor.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Autor.Dock = DockStyle.Fill;
            btn_Guardar_Autor.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Autor.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Autor.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Autor.ForeColor = Color.White;
            btn_Guardar_Autor.Location = new Point(3, 3);
            btn_Guardar_Autor.Name = "btn_Guardar_Autor";
            btn_Guardar_Autor.Size = new Size(254, 62);
            btn_Guardar_Autor.TabIndex = 1;
            btn_Guardar_Autor.Text = "Guardar";
            btn_Guardar_Autor.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Autor
            // 
            btn_Cancelar_Autor.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Autor.Dock = DockStyle.Fill;
            btn_Cancelar_Autor.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Autor.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Autor.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Autor.ForeColor = Color.White;
            btn_Cancelar_Autor.Location = new Point(263, 3);
            btn_Cancelar_Autor.Name = "btn_Cancelar_Autor";
            btn_Cancelar_Autor.Size = new Size(255, 62);
            btn_Cancelar_Autor.TabIndex = 0;
            btn_Cancelar_Autor.Text = "Cancelar";
            btn_Cancelar_Autor.UseVisualStyleBackColor = false;
            btn_Cancelar_Autor.Click += btn_Cancelar_Autor_Click;
            // 
            // frm_guar_edi_autor
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(521, 425);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(0);
            MaximizeBox = false;
            Name = "frm_guar_edi_autor";
            ShowIcon = false;
            Text = "Autor";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private TextBox txt_Apellido_Autor;
        private Label label3;
        private TextBox txt_Nombre_Autor;
        private Label label2;
        private TextBox txt_Estado_Autor;
        private Label label6;
        private TextBox txt_Ciudad_Autor;
        private Label label5;
        private TextBox txt_Telefono_Autor;
        private Label label4;
        private Button btn_Guardar_Autor;
        private Button btn_Cancelar_Autor;

    }
}