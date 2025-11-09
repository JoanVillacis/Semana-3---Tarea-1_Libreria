namespace Semana3_Tr1_Instpubs.Views.Editoriales
{
    partial class frm_lista_editoriales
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
            btn_Salir_Editorial = new Button();
            btn_Eliminar_Editorial = new Button();
            btn_Editar_Editorial = new Button();
            btn_Crear_Editorial = new Button();
            panel2 = new Panel();
            dgv_Lista_Editoriales = new DataGridView();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Editoriales).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(8, 6, 8, 6);
            panel1.Name = "panel1";
            panel1.Size = new Size(528, 47);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(158, 8);
            label1.Margin = new Padding(8, 0, 8, 0);
            label1.Name = "label1";
            label1.Size = new Size(213, 32);
            label1.TabIndex = 0;
            label1.Text = "LISTA EDITORIALES";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btn_Salir_Editorial, 3, 0);
            tableLayoutPanel1.Controls.Add(btn_Eliminar_Editorial, 2, 0);
            tableLayoutPanel1.Controls.Add(btn_Editar_Editorial, 1, 0);
            tableLayoutPanel1.Controls.Add(btn_Crear_Editorial, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 488);
            tableLayoutPanel1.Margin = new Padding(5, 4, 5, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(528, 79);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Salir_Editorial
            // 
            btn_Salir_Editorial.BackColor = Color.FromArgb(0, 119, 182);
            btn_Salir_Editorial.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Salir_Editorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Salir_Editorial.FlatStyle = FlatStyle.Flat;
            btn_Salir_Editorial.ForeColor = Color.White;
            btn_Salir_Editorial.Location = new Point(399, 3);
            btn_Salir_Editorial.Name = "btn_Salir_Editorial";
            btn_Salir_Editorial.Size = new Size(125, 64);
            btn_Salir_Editorial.TabIndex = 4;
            btn_Salir_Editorial.Text = "Salir";
            btn_Salir_Editorial.UseVisualStyleBackColor = false;
            btn_Salir_Editorial.Click += btn_Salir_Editorial_Click;
            // 
            // btn_Eliminar_Editorial
            // 
            btn_Eliminar_Editorial.BackColor = Color.FromArgb(0, 180, 216);
            btn_Eliminar_Editorial.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Eliminar_Editorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Eliminar_Editorial.FlatStyle = FlatStyle.Flat;
            btn_Eliminar_Editorial.ForeColor = Color.White;
            btn_Eliminar_Editorial.Location = new Point(267, 3);
            btn_Eliminar_Editorial.Name = "btn_Eliminar_Editorial";
            btn_Eliminar_Editorial.Size = new Size(125, 64);
            btn_Eliminar_Editorial.TabIndex = 3;
            btn_Eliminar_Editorial.Text = "Eliminar";
            btn_Eliminar_Editorial.UseVisualStyleBackColor = false;
            // 
            // btn_Editar_Editorial
            // 
            btn_Editar_Editorial.BackColor = Color.FromArgb(0, 180, 216);
            btn_Editar_Editorial.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Editar_Editorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Editar_Editorial.FlatStyle = FlatStyle.Flat;
            btn_Editar_Editorial.ForeColor = Color.White;
            btn_Editar_Editorial.Location = new Point(135, 3);
            btn_Editar_Editorial.Name = "btn_Editar_Editorial";
            btn_Editar_Editorial.Size = new Size(125, 64);
            btn_Editar_Editorial.TabIndex = 2;
            btn_Editar_Editorial.Text = "Editar";
            btn_Editar_Editorial.UseVisualStyleBackColor = false;
            btn_Editar_Editorial.Click += btn_Editar_Editorial_Click;
            // 
            // btn_Crear_Editorial
            // 
            btn_Crear_Editorial.BackColor = Color.FromArgb(0, 119, 182);
            btn_Crear_Editorial.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Crear_Editorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Crear_Editorial.FlatStyle = FlatStyle.Flat;
            btn_Crear_Editorial.ForeColor = Color.White;
            btn_Crear_Editorial.Location = new Point(3, 3);
            btn_Crear_Editorial.Name = "btn_Crear_Editorial";
            btn_Crear_Editorial.Size = new Size(125, 64);
            btn_Crear_Editorial.TabIndex = 1;
            btn_Crear_Editorial.Text = "Crear";
            btn_Crear_Editorial.UseVisualStyleBackColor = false;
            btn_Crear_Editorial.Click += btn_Crear_Editorial_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgv_Lista_Editoriales);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 47);
            panel2.Margin = new Padding(5, 4, 5, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(528, 441);
            panel2.TabIndex = 4;
            // 
            // dgv_Lista_Editoriales
            // 
            dgv_Lista_Editoriales.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_Lista_Editoriales.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv_Lista_Editoriales.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv_Lista_Editoriales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv_Lista_Editoriales.DefaultCellStyle = dataGridViewCellStyle2;
            dgv_Lista_Editoriales.EnableHeadersVisualStyles = false;
            dgv_Lista_Editoriales.GridColor = Color.FromArgb(202, 240, 248);
            dgv_Lista_Editoriales.Location = new Point(5, 4);
            dgv_Lista_Editoriales.Margin = new Padding(5, 4, 5, 4);
            dgv_Lista_Editoriales.Name = "dgv_Lista_Editoriales";
            dgv_Lista_Editoriales.RowHeadersVisible = false;
            dgv_Lista_Editoriales.RowHeadersWidth = 51;
            dgv_Lista_Editoriales.Size = new Size(519, 430);
            dgv_Lista_Editoriales.TabIndex = 0;
            // 
            // frm_lista_editoriales
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(528, 567);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_lista_editoriales";
            Text = "Menú";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Editoriales).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Salir_Editorial;
        private Button btn_Eliminar_Editorial;
        private Button btn_Editar_Editorial;
        private Button btn_Crear_Editorial;
        private Panel panel2;
        private DataGridView dgv_Lista_Editoriales;
    }
}