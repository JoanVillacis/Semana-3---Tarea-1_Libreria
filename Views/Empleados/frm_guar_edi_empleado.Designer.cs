namespace Semana3_Tr1_Instpubs.Views.Empleados
{
    partial class frm_guar_edi_empleado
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
            btn_Guardar_Empleado = new Button();
            btn_Cancelar_Empleado = new Button();
            panel2 = new Panel();
            cb_Edito_Id_Empleado = new ComboBox();
            cb_Pues_Id_Empleado = new ComboBox();
            dtp_Fecha_Contra = new DateTimePicker();
            label9 = new Label();
            label7 = new Label();
            txt_Nivel_Pues_Empleado = new TextBox();
            label8 = new Label();
            label6 = new Label();
            txt_Apellido_Empleado = new TextBox();
            label5 = new Label();
            txt_Inicial_Empleado = new TextBox();
            label4 = new Label();
            txt_Nombre_Empleado = new TextBox();
            label3 = new Label();
            txt_Id_Empleado = new TextBox();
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
            panel1.Size = new Size(695, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(245, 9);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Empleado, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Empleado, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 511);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(695, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Empleado
            // 
            btn_Guardar_Empleado.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Empleado.Dock = DockStyle.Fill;
            btn_Guardar_Empleado.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Empleado.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Empleado.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Empleado.ForeColor = Color.White;
            btn_Guardar_Empleado.Location = new Point(3, 3);
            btn_Guardar_Empleado.Name = "btn_Guardar_Empleado";
            btn_Guardar_Empleado.Size = new Size(341, 62);
            btn_Guardar_Empleado.TabIndex = 1;
            btn_Guardar_Empleado.Text = "Guardar";
            btn_Guardar_Empleado.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Empleado
            // 
            btn_Cancelar_Empleado.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Empleado.Dock = DockStyle.Fill;
            btn_Cancelar_Empleado.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Empleado.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Empleado.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Empleado.ForeColor = Color.White;
            btn_Cancelar_Empleado.Location = new Point(350, 3);
            btn_Cancelar_Empleado.Name = "btn_Cancelar_Empleado";
            btn_Cancelar_Empleado.Size = new Size(342, 62);
            btn_Cancelar_Empleado.TabIndex = 0;
            btn_Cancelar_Empleado.Text = "Cancelar";
            btn_Cancelar_Empleado.UseVisualStyleBackColor = false;
            btn_Cancelar_Empleado.Click += btn_Cancelar_Empleado_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(cb_Edito_Id_Empleado);
            panel2.Controls.Add(cb_Pues_Id_Empleado);
            panel2.Controls.Add(dtp_Fecha_Contra);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txt_Nivel_Pues_Empleado);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Apellido_Empleado);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Inicial_Empleado);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Nombre_Empleado);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Id_Empleado);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(695, 460);
            panel2.TabIndex = 4;
            // 
            // cb_Edito_Id_Empleado
            // 
            cb_Edito_Id_Empleado.BackColor = SystemColors.Window;
            cb_Edito_Id_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Edito_Id_Empleado.FormattingEnabled = true;
            cb_Edito_Id_Empleado.Location = new Point(215, 353);
            cb_Edito_Id_Empleado.Name = "cb_Edito_Id_Empleado";
            cb_Edito_Id_Empleado.Size = new Size(381, 39);
            cb_Edito_Id_Empleado.TabIndex = 23;
            // 
            // cb_Pues_Id_Empleado
            // 
            cb_Pues_Id_Empleado.BackColor = SystemColors.Window;
            cb_Pues_Id_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Pues_Id_Empleado.FormattingEnabled = true;
            cb_Pues_Id_Empleado.Location = new Point(187, 240);
            cb_Pues_Id_Empleado.Name = "cb_Pues_Id_Empleado";
            cb_Pues_Id_Empleado.Size = new Size(381, 39);
            cb_Pues_Id_Empleado.TabIndex = 22;
            // 
            // dtp_Fecha_Contra
            // 
            dtp_Fecha_Contra.CalendarForeColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Contra.CalendarTitleBackColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Contra.CalendarTitleForeColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Contra.Location = new Point(244, 409);
            dtp_Fecha_Contra.Name = "dtp_Fecha_Contra";
            dtp_Fecha_Contra.Size = new Size(419, 39);
            dtp_Fecha_Contra.TabIndex = 21;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.FromArgb(3, 4, 94);
            label9.Location = new Point(12, 416);
            label9.Name = "label9";
            label9.Size = new Size(224, 32);
            label9.TabIndex = 14;
            label9.Text = "Fecha Contratación:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(3, 4, 94);
            label7.Location = new Point(12, 360);
            label7.Name = "label7";
            label7.Size = new Size(191, 32);
            label7.TabIndex = 12;
            label7.Text = "Editorial(pub_id):";
            // 
            // txt_Nivel_Pues_Empleado
            // 
            txt_Nivel_Pues_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nivel_Pues_Empleado.Location = new Point(175, 295);
            txt_Nivel_Pues_Empleado.Name = "txt_Nivel_Pues_Empleado";
            txt_Nivel_Pues_Empleado.Size = new Size(381, 39);
            txt_Nivel_Pues_Empleado.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(3, 4, 94);
            label8.Location = new Point(12, 302);
            label8.Name = "label8";
            label8.Size = new Size(153, 32);
            label8.TabIndex = 10;
            label8.Text = "Nivel Puesto:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 247);
            label6.Name = "label6";
            label6.Size = new Size(169, 32);
            label6.TabIndex = 8;
            label6.Text = "Puesto(job_id):";
            // 
            // txt_Apellido_Empleado
            // 
            txt_Apellido_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Apellido_Empleado.Location = new Point(122, 182);
            txt_Apellido_Empleado.Name = "txt_Apellido_Empleado";
            txt_Apellido_Empleado.Size = new Size(381, 39);
            txt_Apellido_Empleado.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(107, 32);
            label5.TabIndex = 6;
            label5.Text = "Apellido:";
            // 
            // txt_Inicial_Empleado
            // 
            txt_Inicial_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Inicial_Empleado.Location = new Point(98, 125);
            txt_Inicial_Empleado.Name = "txt_Inicial_Empleado";
            txt_Inicial_Empleado.Size = new Size(381, 39);
            txt_Inicial_Empleado.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(80, 32);
            label4.TabIndex = 4;
            label4.Text = "Inicial:";
            // 
            // txt_Nombre_Empleado
            // 
            txt_Nombre_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nombre_Empleado.Location = new Point(125, 69);
            txt_Nombre_Empleado.Name = "txt_Nombre_Empleado";
            txt_Nombre_Empleado.Size = new Size(381, 39);
            txt_Nombre_Empleado.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(107, 32);
            label3.TabIndex = 2;
            label3.Text = "Nombre:";
            // 
            // txt_Id_Empleado
            // 
            txt_Id_Empleado.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Id_Empleado.Location = new Point(170, 12);
            txt_Id_Empleado.Name = "txt_Id_Empleado";
            txt_Id_Empleado.Size = new Size(381, 39);
            txt_Id_Empleado.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(152, 32);
            label2.TabIndex = 0;
            label2.Text = "Id Empleado:";
            // 
            // frm_guar_edi_empleado
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(695, 579);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_empleado";
            Text = "Empleado";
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
        private Button btn_Guardar_Empleado;
        private Button btn_Cancelar_Empleado;
        private Panel panel2;
        private TextBox txt_Estado_Autor;
        private Label label6;
        private TextBox txt_Apellido_Empleado;
        private Label label5;
        private TextBox txt_Inicial_Empleado;
        private Label label4;
        private TextBox txt_Nombre_Empleado;
        private Label label3;
        private TextBox txt_Id_Empleado;
        private Label label2;
        private TextBox textBox3;
        private Label label9;
        private TextBox textBox1;
        private Label label7;
        private TextBox txt_Nivel_Pues_Empleado;
        private Label label8;
        private DateTimePicker dtp_Fecha_Contra;
        private ComboBox cb_Edito_Id_Empleado;
        private ComboBox cb_Pues_Id_Empleado;
    }
}