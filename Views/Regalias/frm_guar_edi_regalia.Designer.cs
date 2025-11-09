namespace Semana3_Tr1_Instpubs.Views.Regalias
{
    partial class frm_guar_edi_regalia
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
            btn_Guardar_Reg = new Button();
            btn_Cancelar_Reg = new Button();
            panel2 = new Panel();
            cb_Id_Titulo_Rega = new ComboBox();
            txt_Porcen_Reg = new TextBox();
            label5 = new Label();
            txt_Rango_Max_Reg = new TextBox();
            label4 = new Label();
            txt_Rango_Min_Rag = new TextBox();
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
            panel1.Size = new Size(578, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(182, 9);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Reg, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Reg, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 290);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(578, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Reg
            // 
            btn_Guardar_Reg.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Reg.Dock = DockStyle.Fill;
            btn_Guardar_Reg.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Reg.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Reg.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Reg.ForeColor = Color.White;
            btn_Guardar_Reg.Location = new Point(3, 3);
            btn_Guardar_Reg.Name = "btn_Guardar_Reg";
            btn_Guardar_Reg.Size = new Size(283, 62);
            btn_Guardar_Reg.TabIndex = 1;
            btn_Guardar_Reg.Text = "Guardar";
            btn_Guardar_Reg.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Reg
            // 
            btn_Cancelar_Reg.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Reg.Dock = DockStyle.Fill;
            btn_Cancelar_Reg.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Reg.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Reg.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Reg.ForeColor = Color.White;
            btn_Cancelar_Reg.Location = new Point(292, 3);
            btn_Cancelar_Reg.Name = "btn_Cancelar_Reg";
            btn_Cancelar_Reg.Size = new Size(283, 62);
            btn_Cancelar_Reg.TabIndex = 0;
            btn_Cancelar_Reg.Text = "Cancelar";
            btn_Cancelar_Reg.UseVisualStyleBackColor = false;
            btn_Cancelar_Reg.Click += btn_Cancelar_Autor_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(cb_Id_Titulo_Rega);
            panel2.Controls.Add(txt_Porcen_Reg);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Rango_Max_Reg);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Rango_Min_Rag);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(578, 239);
            panel2.TabIndex = 4;
            // 
            // cb_Id_Titulo_Rega
            // 
            cb_Id_Titulo_Rega.BackColor = SystemColors.Window;
            cb_Id_Titulo_Rega.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Id_Titulo_Rega.FormattingEnabled = true;
            cb_Id_Titulo_Rega.Location = new Point(128, 12);
            cb_Id_Titulo_Rega.Name = "cb_Id_Titulo_Rega";
            cb_Id_Titulo_Rega.Size = new Size(381, 39);
            cb_Id_Titulo_Rega.TabIndex = 23;
            // 
            // txt_Porcen_Reg
            // 
            txt_Porcen_Reg.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Porcen_Reg.Location = new Point(134, 182);
            txt_Porcen_Reg.Name = "txt_Porcen_Reg";
            txt_Porcen_Reg.Size = new Size(381, 39);
            txt_Porcen_Reg.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(122, 32);
            label5.TabIndex = 6;
            label5.Text = "% Regalía:";
            // 
            // txt_Rango_Max_Reg
            // 
            txt_Rango_Max_Reg.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Rango_Max_Reg.Location = new Point(189, 125);
            txt_Rango_Max_Reg.Name = "txt_Rango_Max_Reg";
            txt_Rango_Max_Reg.Size = new Size(381, 39);
            txt_Rango_Max_Reg.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(180, 32);
            label4.TabIndex = 4;
            label4.Text = "Rango Máximo:";
            // 
            // txt_Rango_Min_Rag
            // 
            txt_Rango_Min_Rag.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Rango_Min_Rag.Location = new Point(189, 69);
            txt_Rango_Min_Rag.Name = "txt_Rango_Min_Rag";
            txt_Rango_Min_Rag.Size = new Size(381, 39);
            txt_Rango_Min_Rag.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(177, 32);
            label3.TabIndex = 2;
            label3.Text = "Rango Mínimo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(107, 32);
            label2.TabIndex = 0;
            label2.Text = "Id Título:";
            // 
            // frm_guar_edi_regalia
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(578, 358);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_regalia";
            Text = "Regalías ";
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
        private Button btn_Guardar_Reg;
        private Button btn_Cancelar_Reg;
        private Panel panel2;
        private TextBox txt_Porcen_Reg;
        private Label label5;
        private TextBox txt_Rango_Max_Reg;
        private Label label4;
        private TextBox txt_Rango_Min_Rag;
        private Label label3;
        private Label label2;
        private ComboBox cb_Id_Titulo_Rega;
    }
}