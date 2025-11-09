namespace Semana3_Tr1_Instpubs.Views.Editoriales
{
    partial class frm_guar_edi_editorial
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
            btn_Guardar_Editorial = new Button();
            btn_Cancelar_Editorial = new Button();
            panel2 = new Panel();
            txt_Pais_Editorial = new TextBox();
            label5 = new Label();
            txt_Estado_Editorial = new TextBox();
            label4 = new Label();
            txt_Ciudad_Editorial = new TextBox();
            label3 = new Label();
            txt_Nombre_Editorial = new TextBox();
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
            panel1.Size = new Size(535, 41);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(180, 5);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Editorial, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Editorial, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 275);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(535, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Editorial
            // 
            btn_Guardar_Editorial.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Editorial.Dock = DockStyle.Fill;
            btn_Guardar_Editorial.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Editorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Editorial.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Editorial.ForeColor = Color.White;
            btn_Guardar_Editorial.Location = new Point(3, 3);
            btn_Guardar_Editorial.Name = "btn_Guardar_Editorial";
            btn_Guardar_Editorial.Size = new Size(261, 62);
            btn_Guardar_Editorial.TabIndex = 1;
            btn_Guardar_Editorial.Text = "Guardar";
            btn_Guardar_Editorial.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Editorial
            // 
            btn_Cancelar_Editorial.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Editorial.Dock = DockStyle.Fill;
            btn_Cancelar_Editorial.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Editorial.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Editorial.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Editorial.ForeColor = Color.White;
            btn_Cancelar_Editorial.Location = new Point(270, 3);
            btn_Cancelar_Editorial.Name = "btn_Cancelar_Editorial";
            btn_Cancelar_Editorial.Size = new Size(262, 62);
            btn_Cancelar_Editorial.TabIndex = 0;
            btn_Cancelar_Editorial.Text = "Cancelar";
            btn_Cancelar_Editorial.UseVisualStyleBackColor = false;
            btn_Cancelar_Editorial.Click += btn_Cancelar_Autor_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(txt_Pais_Editorial);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Estado_Editorial);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(txt_Ciudad_Editorial);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Nombre_Editorial);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 41);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(535, 234);
            panel2.TabIndex = 4;
            // 
            // txt_Pais_Editorial
            // 
            txt_Pais_Editorial.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Pais_Editorial.Location = new Point(128, 182);
            txt_Pais_Editorial.Name = "txt_Pais_Editorial";
            txt_Pais_Editorial.Size = new Size(381, 39);
            txt_Pais_Editorial.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(59, 32);
            label5.TabIndex = 6;
            label5.Text = "País:";
            // 
            // txt_Estado_Editorial
            // 
            txt_Estado_Editorial.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Estado_Editorial.Location = new Point(128, 125);
            txt_Estado_Editorial.Name = "txt_Estado_Editorial";
            txt_Estado_Editorial.Size = new Size(381, 39);
            txt_Estado_Editorial.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(89, 32);
            label4.TabIndex = 4;
            label4.Text = "Estado:";
            // 
            // txt_Ciudad_Editorial
            // 
            txt_Ciudad_Editorial.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Ciudad_Editorial.Location = new Point(128, 69);
            txt_Ciudad_Editorial.Name = "txt_Ciudad_Editorial";
            txt_Ciudad_Editorial.Size = new Size(381, 39);
            txt_Ciudad_Editorial.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(94, 32);
            label3.TabIndex = 2;
            label3.Text = "Ciudad:";
            // 
            // txt_Nombre_Editorial
            // 
            txt_Nombre_Editorial.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Nombre_Editorial.Location = new Point(128, 12);
            txt_Nombre_Editorial.Name = "txt_Nombre_Editorial";
            txt_Nombre_Editorial.Size = new Size(381, 39);
            txt_Nombre_Editorial.TabIndex = 1;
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
            // frm_guar_edi_editorial
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(535, 343);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_editorial";
            Text = "Editorial";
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
        private Button btn_Guardar_Editorial;
        private Button btn_Cancelar_Editorial;
        private Panel panel2;
        private TextBox txt_Pais_Editorial;
        private Label label5;
        private TextBox txt_Estado_Editorial;
        private Label label4;
        private TextBox txt_Ciudad_Editorial;
        private Label label3;
        private TextBox txt_Nombre_Editorial;
        private Label label2;
    }
}