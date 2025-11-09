namespace Semana3_Tr1_Instpubs.Views.Puestos_Trabajos
{
    partial class frm_guar_edi_pues_trabajo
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
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Guardar_Pues_Trab = new Button();
            btn_Cancelar_Pues_Trab = new Button();
            txt_Nivel_Max_Pues_Trab = new TextBox();
            label5 = new Label();
            txt_Nivel_Min_Pues_Trab = new TextBox();
            label4 = new Label();
            txt_Descrip_Pues_Trab = new TextBox();
            label3 = new Label();
            txt_Id_Pues_Trab = new TextBox();
            label2 = new Label();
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
            panel1.Size = new Size(600, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(211, 9);
            label1.Name = "label1";
            label1.Size = new Size(182, 32);
            label1.TabIndex = 0;
            label1.Text = "CREAR / EDITAR";
            // 
            // panel2
            // 
            panel2.Controls.Add(tableLayoutPanel1);
            panel2.Controls.Add(txt_Nivel_Max_Pues_Trab);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Nivel_Min_Pues_Trab);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Descrip_Pues_Trab);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Id_Pues_Trab);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(600, 319);
            panel2.TabIndex = 4;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(btn_Guardar_Pues_Trab, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Pues_Trab, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 251);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(600, 68);
            tableLayoutPanel1.TabIndex = 8;
            // 
            // btn_Guardar_Pues_Trab
            // 
            btn_Guardar_Pues_Trab.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Pues_Trab.Dock = DockStyle.Fill;
            btn_Guardar_Pues_Trab.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Pues_Trab.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Pues_Trab.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Pues_Trab.ForeColor = Color.White;
            btn_Guardar_Pues_Trab.Location = new Point(3, 3);
            btn_Guardar_Pues_Trab.Name = "btn_Guardar_Pues_Trab";
            btn_Guardar_Pues_Trab.Size = new Size(294, 62);
            btn_Guardar_Pues_Trab.TabIndex = 1;
            btn_Guardar_Pues_Trab.Text = "Guardar";
            btn_Guardar_Pues_Trab.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Pues_Trab
            // 
            btn_Cancelar_Pues_Trab.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Pues_Trab.Dock = DockStyle.Fill;
            btn_Cancelar_Pues_Trab.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Pues_Trab.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Pues_Trab.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Pues_Trab.ForeColor = Color.White;
            btn_Cancelar_Pues_Trab.Location = new Point(303, 3);
            btn_Cancelar_Pues_Trab.Name = "btn_Cancelar_Pues_Trab";
            btn_Cancelar_Pues_Trab.Size = new Size(294, 62);
            btn_Cancelar_Pues_Trab.TabIndex = 0;
            btn_Cancelar_Pues_Trab.Text = "Cancelar";
            btn_Cancelar_Pues_Trab.UseVisualStyleBackColor = false;
            btn_Cancelar_Pues_Trab.Click += btn_Cancelar_Pues_Trab_Click;
            // 
            // txt_Nivel_Max_Pues_Trab
            // 
            txt_Nivel_Max_Pues_Trab.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nivel_Max_Pues_Trab.Location = new Point(185, 182);
            txt_Nivel_Max_Pues_Trab.Name = "txt_Nivel_Max_Pues_Trab";
            txt_Nivel_Max_Pues_Trab.Size = new Size(381, 39);
            txt_Nivel_Max_Pues_Trab.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(167, 32);
            label5.TabIndex = 6;
            label5.Text = "Nivel Máximo:";
            // 
            // txt_Nivel_Min_Pues_Trab
            // 
            txt_Nivel_Min_Pues_Trab.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nivel_Min_Pues_Trab.Location = new Point(185, 125);
            txt_Nivel_Min_Pues_Trab.Name = "txt_Nivel_Min_Pues_Trab";
            txt_Nivel_Min_Pues_Trab.Size = new Size(381, 39);
            txt_Nivel_Min_Pues_Trab.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(164, 32);
            label4.TabIndex = 4;
            label4.Text = "Nivel Mínimo:";
            // 
            // txt_Descrip_Pues_Trab
            // 
            txt_Descrip_Pues_Trab.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Descrip_Pues_Trab.Location = new Point(169, 69);
            txt_Descrip_Pues_Trab.Name = "txt_Descrip_Pues_Trab";
            txt_Descrip_Pues_Trab.Size = new Size(381, 39);
            txt_Descrip_Pues_Trab.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(143, 32);
            label3.TabIndex = 2;
            label3.Text = "Descripción:";
            // 
            // txt_Id_Pues_Trab
            // 
            txt_Id_Pues_Trab.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Id_Pues_Trab.Location = new Point(128, 12);
            txt_Id_Pues_Trab.Name = "txt_Id_Pues_Trab";
            txt_Id_Pues_Trab.Size = new Size(381, 39);
            txt_Id_Pues_Trab.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(118, 32);
            label2.TabIndex = 0;
            label2.Text = "Id Puesto:";
            // 
            // frm_guar_edi_pues_trabajo
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(600, 370);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_pues_trabajo";
            Text = "Puesto de Trabajo";
            Load += frm_guar_edi_pues_trabajo_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Button btn_Guardar_Pues_Trab;
        private Panel panel2;
        private TextBox txt_Estado_Autor;
        private Label label6;
        private TextBox txt_Nivel_Max_Pues_Trab;
        private Label label5;
        private TextBox txt_Nivel_Min_Pues_Trab;
        private Label label4;
        private TextBox txt_Descrip_Pues_Trab;
        private Label label3;
        private TextBox txt_Id_Pues_Trab;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Cancelar_Pues_Trab;
    }
}