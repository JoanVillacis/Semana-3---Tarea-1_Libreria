namespace Semana3_Tr1_Instpubs.Views.Descuentos
{
    partial class frm_guar_edi_descuento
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
            btn_Guardar_Desc = new Button();
            btn_Cancelar_Desc = new Button();
            panel2 = new Panel();
            cb_Id_Tienda = new ComboBox();
            txt_Porciento_Desc = new TextBox();
            label6 = new Label();
            txt_Cant_Max_Desc = new TextBox();
            label5 = new Label();
            txt_Cant_Min_Desc = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txt_Tip_Desc = new TextBox();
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
            panel1.Size = new Size(625, 51);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(232, 9);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Desc, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Desc, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 341);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(625, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Desc
            // 
            btn_Guardar_Desc.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Desc.Dock = DockStyle.Fill;
            btn_Guardar_Desc.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Desc.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Desc.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Desc.ForeColor = Color.White;
            btn_Guardar_Desc.Location = new Point(3, 3);
            btn_Guardar_Desc.Name = "btn_Guardar_Desc";
            btn_Guardar_Desc.Size = new Size(306, 62);
            btn_Guardar_Desc.TabIndex = 1;
            btn_Guardar_Desc.Text = "Guardar";
            btn_Guardar_Desc.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Desc
            // 
            btn_Cancelar_Desc.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Desc.Dock = DockStyle.Fill;
            btn_Cancelar_Desc.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Desc.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Desc.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Desc.ForeColor = Color.White;
            btn_Cancelar_Desc.Location = new Point(315, 3);
            btn_Cancelar_Desc.Name = "btn_Cancelar_Desc";
            btn_Cancelar_Desc.Size = new Size(307, 62);
            btn_Cancelar_Desc.TabIndex = 0;
            btn_Cancelar_Desc.Text = "Cancelar";
            btn_Cancelar_Desc.UseVisualStyleBackColor = false;
            btn_Cancelar_Desc.Click += btn_Cancelar_Desc_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(cb_Id_Tienda);
            panel2.Controls.Add(txt_Porciento_Desc);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Cant_Max_Desc);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Cant_Min_Desc);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Tip_Desc);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 51);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(625, 290);
            panel2.TabIndex = 4;
            // 
            // cb_Id_Tienda
            // 
            cb_Id_Tienda.BackColor = SystemColors.Window;
            cb_Id_Tienda.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Id_Tienda.FormattingEnabled = true;
            cb_Id_Tienda.Location = new Point(150, 69);
            cb_Id_Tienda.Name = "cb_Id_Tienda";
            cb_Id_Tienda.Size = new Size(381, 39);
            cb_Id_Tienda.TabIndex = 23;
            // 
            // txt_Porciento_Desc
            // 
            txt_Porciento_Desc.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Porciento_Desc.Location = new Point(178, 240);
            txt_Porciento_Desc.Name = "txt_Porciento_Desc";
            txt_Porciento_Desc.Size = new Size(381, 39);
            txt_Porciento_Desc.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 247);
            label6.Name = "label6";
            label6.Size = new Size(160, 32);
            label6.TabIndex = 8;
            label6.Text = "% Descuento:";
            // 
            // txt_Cant_Max_Desc
            // 
            txt_Cant_Max_Desc.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Cant_Max_Desc.Location = new Point(225, 182);
            txt_Cant_Max_Desc.Name = "txt_Cant_Max_Desc";
            txt_Cant_Max_Desc.Size = new Size(381, 39);
            txt_Cant_Max_Desc.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 189);
            label5.Name = "label5";
            label5.Size = new Size(205, 32);
            label5.TabIndex = 6;
            label5.Text = "Cantidad Máxima:";
            // 
            // txt_Cant_Min_Desc
            // 
            txt_Cant_Min_Desc.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Cant_Min_Desc.Location = new Point(225, 125);
            txt_Cant_Min_Desc.Name = "txt_Cant_Min_Desc";
            txt_Cant_Min_Desc.Size = new Size(381, 39);
            txt_Cant_Min_Desc.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 132);
            label4.Name = "label4";
            label4.Size = new Size(202, 32);
            label4.TabIndex = 4;
            label4.Text = "Cantidad Mínima:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 76);
            label3.Name = "label3";
            label3.Size = new Size(132, 32);
            label3.TabIndex = 2;
            label3.Text = "Tienda (Id):";
            // 
            // txt_Tip_Desc
            // 
            txt_Tip_Desc.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Tip_Desc.Location = new Point(236, 12);
            txt_Tip_Desc.Name = "txt_Tip_Desc";
            txt_Tip_Desc.Size = new Size(381, 39);
            txt_Tip_Desc.TabIndex = 1;
            txt_Tip_Desc.TextChanged += txt_Nombre_Autor_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 19);
            label2.Name = "label2";
            label2.Size = new Size(221, 32);
            label2.TabIndex = 0;
            label2.Text = "Tipo de Descuento:";
            // 
            // frm_guar_edi_descuento
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(625, 409);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_descuento";
            Text = "Descuentos";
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
        private Button btn_Guardar_Desc;
        private Button btn_Cancelar_Desc;
        private Panel panel2;
        private TextBox txt_Porciento_Desc;
        private Label label6;
        private TextBox txt_Cant_Max_Desc;
        private Label label5;
        private TextBox txt_Cant_Min_Desc;
        private Label label4;
        private Label label3;
        private TextBox txt_Tip_Desc;
        private Label label2;
        private ComboBox cb_Id_Tienda;
    }
}