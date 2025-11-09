namespace Semana3_Tr1_Instpubs.Views.Empleados
{
    partial class frm_lista_empleados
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
            btn_Salir_Empleado = new Button();
            btn_Eliminar_Empleado = new Button();
            btn_Editar_Empleado = new Button();
            btn_Crear_Empleado = new Button();
            panel2 = new Panel();
            dgv_Lista_Empleados = new DataGridView();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Empleados).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5, 4, 5, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(530, 52);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(173, 9);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(210, 32);
            label1.TabIndex = 0;
            label1.Text = "LISTA EMPLEADOS";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btn_Salir_Empleado, 3, 0);
            tableLayoutPanel1.Controls.Add(btn_Eliminar_Empleado, 2, 0);
            tableLayoutPanel1.Controls.Add(btn_Editar_Empleado, 1, 0);
            tableLayoutPanel1.Controls.Add(btn_Crear_Empleado, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 495);
            tableLayoutPanel1.Margin = new Padding(5, 4, 5, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(530, 79);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Salir_Empleado
            // 
            btn_Salir_Empleado.BackColor = Color.FromArgb(0, 119, 182);
            btn_Salir_Empleado.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Salir_Empleado.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Salir_Empleado.FlatStyle = FlatStyle.Flat;
            btn_Salir_Empleado.ForeColor = Color.White;
            btn_Salir_Empleado.Location = new Point(399, 3);
            btn_Salir_Empleado.Name = "btn_Salir_Empleado";
            btn_Salir_Empleado.Size = new Size(125, 64);
            btn_Salir_Empleado.TabIndex = 4;
            btn_Salir_Empleado.Text = "Salir";
            btn_Salir_Empleado.UseVisualStyleBackColor = false;
            btn_Salir_Empleado.Click += btn_Salir_Empleado_Click;
            // 
            // btn_Eliminar_Empleado
            // 
            btn_Eliminar_Empleado.BackColor = Color.FromArgb(0, 180, 216);
            btn_Eliminar_Empleado.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Eliminar_Empleado.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Eliminar_Empleado.FlatStyle = FlatStyle.Flat;
            btn_Eliminar_Empleado.ForeColor = Color.White;
            btn_Eliminar_Empleado.Location = new Point(267, 3);
            btn_Eliminar_Empleado.Name = "btn_Eliminar_Empleado";
            btn_Eliminar_Empleado.Size = new Size(125, 64);
            btn_Eliminar_Empleado.TabIndex = 3;
            btn_Eliminar_Empleado.Text = "Eliminar";
            btn_Eliminar_Empleado.UseVisualStyleBackColor = false;
            // 
            // btn_Editar_Empleado
            // 
            btn_Editar_Empleado.BackColor = Color.FromArgb(0, 180, 216);
            btn_Editar_Empleado.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Editar_Empleado.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Editar_Empleado.FlatStyle = FlatStyle.Flat;
            btn_Editar_Empleado.ForeColor = Color.White;
            btn_Editar_Empleado.Location = new Point(135, 3);
            btn_Editar_Empleado.Name = "btn_Editar_Empleado";
            btn_Editar_Empleado.Size = new Size(125, 64);
            btn_Editar_Empleado.TabIndex = 2;
            btn_Editar_Empleado.Text = "Editar";
            btn_Editar_Empleado.UseVisualStyleBackColor = false;
            btn_Editar_Empleado.Click += btn_Editar_Empleado_Click;
            // 
            // btn_Crear_Empleado
            // 
            btn_Crear_Empleado.BackColor = Color.FromArgb(0, 119, 182);
            btn_Crear_Empleado.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Crear_Empleado.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Crear_Empleado.FlatStyle = FlatStyle.Flat;
            btn_Crear_Empleado.ForeColor = Color.White;
            btn_Crear_Empleado.Location = new Point(3, 3);
            btn_Crear_Empleado.Name = "btn_Crear_Empleado";
            btn_Crear_Empleado.Size = new Size(125, 64);
            btn_Crear_Empleado.TabIndex = 1;
            btn_Crear_Empleado.Text = "Crear";
            btn_Crear_Empleado.UseVisualStyleBackColor = false;
            btn_Crear_Empleado.Click += btn_Crear_Empleado_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgv_Lista_Empleados);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 52);
            panel2.Margin = new Padding(5, 4, 5, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(530, 443);
            panel2.TabIndex = 4;
            // 
            // dgv_Lista_Empleados
            // 
            dgv_Lista_Empleados.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_Lista_Empleados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv_Lista_Empleados.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv_Lista_Empleados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv_Lista_Empleados.DefaultCellStyle = dataGridViewCellStyle2;
            dgv_Lista_Empleados.EnableHeadersVisualStyles = false;
            dgv_Lista_Empleados.GridColor = Color.FromArgb(202, 240, 248);
            dgv_Lista_Empleados.Location = new Point(5, 4);
            dgv_Lista_Empleados.Margin = new Padding(5, 4, 5, 4);
            dgv_Lista_Empleados.Name = "dgv_Lista_Empleados";
            dgv_Lista_Empleados.RowHeadersVisible = false;
            dgv_Lista_Empleados.RowHeadersWidth = 51;
            dgv_Lista_Empleados.Size = new Size(519, 430);
            dgv_Lista_Empleados.TabIndex = 0;
            // 
            // frm_lista_empleados
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(530, 574);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_lista_empleados";
            Text = "Menú";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Empleados).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Salir_Empleado;
        private Button btn_Eliminar_Empleado;
        private Button btn_Editar_Empleado;
        private Button btn_Crear_Empleado;
        private Panel panel2;
        private DataGridView dgv_Lista_Empleados;
    }
}