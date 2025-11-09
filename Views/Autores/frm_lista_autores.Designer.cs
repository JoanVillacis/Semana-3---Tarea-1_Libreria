namespace Semana3_Tr1_Instpubs.Views.Autores
{
    partial class frm_lista_autores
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
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Salir_Autor = new Button();
            btn_Eliminar_Autor = new Button();
            btn_Editar_Autor = new Button();
            btn_Crear_Autor = new Button();
            dgv_Lista_Autores = new DataGridView();
            panel2 = new Panel();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Autores).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5, 4, 5, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(524, 52);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(173, 9);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(177, 32);
            label1.TabIndex = 0;
            label1.Text = "LISTA AUTORES";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btn_Salir_Autor, 3, 0);
            tableLayoutPanel1.Controls.Add(btn_Eliminar_Autor, 2, 0);
            tableLayoutPanel1.Controls.Add(btn_Editar_Autor, 1, 0);
            tableLayoutPanel1.Controls.Add(btn_Crear_Autor, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 489);
            tableLayoutPanel1.Margin = new Padding(5, 4, 5, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(524, 79);
            tableLayoutPanel1.TabIndex = 2;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // btn_Salir_Autor
            // 
            btn_Salir_Autor.BackColor = Color.FromArgb(0, 119, 182);
            btn_Salir_Autor.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Salir_Autor.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Salir_Autor.FlatStyle = FlatStyle.Flat;
            btn_Salir_Autor.ForeColor = Color.White;
            btn_Salir_Autor.Location = new Point(396, 3);
            btn_Salir_Autor.Name = "btn_Salir_Autor";
            btn_Salir_Autor.Size = new Size(125, 64);
            btn_Salir_Autor.TabIndex = 4;
            btn_Salir_Autor.Text = "Salir";
            btn_Salir_Autor.UseVisualStyleBackColor = false;
            btn_Salir_Autor.Click += btn_Salir_Click;
            // 
            // btn_Eliminar_Autor
            // 
            btn_Eliminar_Autor.BackColor = Color.FromArgb(0, 180, 216);
            btn_Eliminar_Autor.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Eliminar_Autor.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Eliminar_Autor.FlatStyle = FlatStyle.Flat;
            btn_Eliminar_Autor.ForeColor = Color.White;
            btn_Eliminar_Autor.Location = new Point(265, 3);
            btn_Eliminar_Autor.Name = "btn_Eliminar_Autor";
            btn_Eliminar_Autor.Size = new Size(125, 64);
            btn_Eliminar_Autor.TabIndex = 3;
            btn_Eliminar_Autor.Text = "Eliminar";
            btn_Eliminar_Autor.UseVisualStyleBackColor = false;
            // 
            // btn_Editar_Autor
            // 
            btn_Editar_Autor.BackColor = Color.FromArgb(0, 180, 216);
            btn_Editar_Autor.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Editar_Autor.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Editar_Autor.FlatStyle = FlatStyle.Flat;
            btn_Editar_Autor.ForeColor = Color.White;
            btn_Editar_Autor.Location = new Point(134, 3);
            btn_Editar_Autor.Name = "btn_Editar_Autor";
            btn_Editar_Autor.Size = new Size(125, 64);
            btn_Editar_Autor.TabIndex = 2;
            btn_Editar_Autor.Text = "Editar";
            btn_Editar_Autor.UseVisualStyleBackColor = false;
            btn_Editar_Autor.Click += btn_Editar_Click;
            // 
            // btn_Crear_Autor
            // 
            btn_Crear_Autor.BackColor = Color.FromArgb(0, 119, 182);
            btn_Crear_Autor.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Crear_Autor.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Crear_Autor.FlatStyle = FlatStyle.Flat;
            btn_Crear_Autor.ForeColor = Color.White;
            btn_Crear_Autor.Location = new Point(3, 3);
            btn_Crear_Autor.Name = "btn_Crear_Autor";
            btn_Crear_Autor.Size = new Size(125, 64);
            btn_Crear_Autor.TabIndex = 1;
            btn_Crear_Autor.Text = "Crear";
            btn_Crear_Autor.UseVisualStyleBackColor = false;
            btn_Crear_Autor.Click += btn_Crear_Click;
            // 
            // dgv_Lista_Autores
            // 
            dgv_Lista_Autores.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_Lista_Autores.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgv_Lista_Autores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgv_Lista_Autores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle4.ForeColor = Color.White;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgv_Lista_Autores.DefaultCellStyle = dataGridViewCellStyle4;
            dgv_Lista_Autores.EnableHeadersVisualStyles = false;
            dgv_Lista_Autores.GridColor = Color.FromArgb(202, 240, 248);
            dgv_Lista_Autores.Location = new Point(5, 4);
            dgv_Lista_Autores.Margin = new Padding(5, 4, 5, 4);
            dgv_Lista_Autores.Name = "dgv_Lista_Autores";
            dgv_Lista_Autores.RowHeadersVisible = false;
            dgv_Lista_Autores.RowHeadersWidth = 51;
            dgv_Lista_Autores.Size = new Size(519, 430);
            dgv_Lista_Autores.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgv_Lista_Autores);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Margin = new Padding(5, 4, 5, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(524, 516);
            panel2.TabIndex = 1;
            // 
            // frm_lista_autores
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(524, 568);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 4, 5, 4);
            MaximizeBox = false;
            Name = "frm_lista_autores";
            Text = "Menú";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Autores).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Button btn_Salir_Autor;
        private Button btn_Eliminar_Autor;
        private Button btn_Editar_Autor;
        private Button btn_Crear_Autor;
        private DataGridView dgv_Lista_Autores;
        private Panel panel2;
    }
}