namespace Semana3_Tr1_Instpubs.Views.Titulos
{
    partial class frm_lista_titulos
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Salir_Titulo = new Button();
            btn_Eliminar_Titulo = new Button();
            btn_Editar_Titulo = new Button();
            btn_Crear_Titulo = new Button();
            panel2 = new Panel();
            dgv_Lista_Titulos = new DataGridView();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Titulos).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5, 4, 5, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(528, 52);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(183, 8);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(166, 32);
            label1.TabIndex = 0;
            label1.Text = "LISTA TÍTULOS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btn_Salir_Titulo, 3, 0);
            tableLayoutPanel1.Controls.Add(btn_Eliminar_Titulo, 2, 0);
            tableLayoutPanel1.Controls.Add(btn_Editar_Titulo, 1, 0);
            tableLayoutPanel1.Controls.Add(btn_Crear_Titulo, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 490);
            tableLayoutPanel1.Margin = new Padding(5, 4, 5, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(528, 79);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Salir_Titulo
            // 
            btn_Salir_Titulo.BackColor = Color.FromArgb(0, 119, 182);
            btn_Salir_Titulo.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Salir_Titulo.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Salir_Titulo.FlatStyle = FlatStyle.Flat;
            btn_Salir_Titulo.ForeColor = Color.White;
            btn_Salir_Titulo.Location = new Point(399, 3);
            btn_Salir_Titulo.Name = "btn_Salir_Titulo";
            btn_Salir_Titulo.Size = new Size(125, 64);
            btn_Salir_Titulo.TabIndex = 4;
            btn_Salir_Titulo.Text = "Salir";
            btn_Salir_Titulo.UseVisualStyleBackColor = false;
            btn_Salir_Titulo.Click += btn_Salir_Titulo_Click;
            // 
            // btn_Eliminar_Titulo
            // 
            btn_Eliminar_Titulo.BackColor = Color.FromArgb(0, 180, 216);
            btn_Eliminar_Titulo.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Eliminar_Titulo.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Eliminar_Titulo.FlatStyle = FlatStyle.Flat;
            btn_Eliminar_Titulo.ForeColor = Color.White;
            btn_Eliminar_Titulo.Location = new Point(267, 3);
            btn_Eliminar_Titulo.Name = "btn_Eliminar_Titulo";
            btn_Eliminar_Titulo.Size = new Size(125, 64);
            btn_Eliminar_Titulo.TabIndex = 3;
            btn_Eliminar_Titulo.Text = "Eliminar";
            btn_Eliminar_Titulo.UseVisualStyleBackColor = false;
            // 
            // btn_Editar_Titulo
            // 
            btn_Editar_Titulo.BackColor = Color.FromArgb(0, 180, 216);
            btn_Editar_Titulo.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Editar_Titulo.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Editar_Titulo.FlatStyle = FlatStyle.Flat;
            btn_Editar_Titulo.ForeColor = Color.White;
            btn_Editar_Titulo.Location = new Point(135, 3);
            btn_Editar_Titulo.Name = "btn_Editar_Titulo";
            btn_Editar_Titulo.Size = new Size(125, 64);
            btn_Editar_Titulo.TabIndex = 2;
            btn_Editar_Titulo.Text = "Editar";
            btn_Editar_Titulo.UseVisualStyleBackColor = false;
            btn_Editar_Titulo.Click += btn_Editar_Titulo_Click;
            // 
            // btn_Crear_Titulo
            // 
            btn_Crear_Titulo.BackColor = Color.FromArgb(0, 119, 182);
            btn_Crear_Titulo.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Crear_Titulo.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Crear_Titulo.FlatStyle = FlatStyle.Flat;
            btn_Crear_Titulo.ForeColor = Color.White;
            btn_Crear_Titulo.Location = new Point(3, 3);
            btn_Crear_Titulo.Name = "btn_Crear_Titulo";
            btn_Crear_Titulo.Size = new Size(125, 64);
            btn_Crear_Titulo.TabIndex = 1;
            btn_Crear_Titulo.Text = "Crear";
            btn_Crear_Titulo.UseVisualStyleBackColor = false;
            btn_Crear_Titulo.Click += btn_Crear_Titulo_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgv_Lista_Titulos);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Margin = new Padding(5, 4, 5, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(528, 438);
            panel2.TabIndex = 4;
            // 
            // dgv_Lista_Titulos
            // 
            dgv_Lista_Titulos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_Lista_Titulos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv_Lista_Titulos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv_Lista_Titulos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv_Lista_Titulos.DefaultCellStyle = dataGridViewCellStyle2;
            dgv_Lista_Titulos.EnableHeadersVisualStyles = false;
            dgv_Lista_Titulos.GridColor = Color.FromArgb(202, 240, 248);
            dgv_Lista_Titulos.Location = new Point(5, 4);
            dgv_Lista_Titulos.Margin = new Padding(5, 4, 5, 4);
            dgv_Lista_Titulos.Name = "dgv_Lista_Titulos";
            dgv_Lista_Titulos.RowHeadersVisible = false;
            dgv_Lista_Titulos.RowHeadersWidth = 51;
            dgv_Lista_Titulos.Size = new Size(519, 430);
            dgv_Lista_Titulos.TabIndex = 0;
            // 
            // frm_lista_titulos
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(528, 569);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_lista_titulos";
            Text = "Menú";
            Load += frm_lista_titulos_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Titulos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Salir_Titulo;
        private Button btn_Eliminar_Titulo;
        private Button btn_Editar_Titulo;
        private Button btn_Crear_Titulo;
        private Panel panel2;
        private DataGridView dgv_Lista_Titulos;
    }
}