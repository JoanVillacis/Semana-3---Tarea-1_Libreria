namespace Semana3_Tr1_Instpubs.Views.Ventas
{
    partial class frm_guar_edi_venta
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
            btn_Guardar_Venta = new Button();
            btn_Cancelar_Venta = new Button();
            panel2 = new Panel();
            cb_Id_Tienda = new ComboBox();
            label7 = new Label();
            dtp_Fecha_Ord_Venta = new DateTimePicker();
            cb_Id_Titulo = new ComboBox();
            label6 = new Label();
            txt_Term_Pago_Venta = new TextBox();
            label5 = new Label();
            txt_Cantidad_Venta = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txt_Numero_Ord_Venta = new TextBox();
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
            panel1.Size = new Size(630, 39);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(227, 5);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Venta, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Venta, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 381);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(630, 68);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Venta
            // 
            btn_Guardar_Venta.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Venta.Dock = DockStyle.Fill;
            btn_Guardar_Venta.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Venta.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Venta.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Venta.ForeColor = Color.White;
            btn_Guardar_Venta.Location = new Point(3, 3);
            btn_Guardar_Venta.Name = "btn_Guardar_Venta";
            btn_Guardar_Venta.Size = new Size(309, 62);
            btn_Guardar_Venta.TabIndex = 1;
            btn_Guardar_Venta.Text = "Guardar";
            btn_Guardar_Venta.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Venta
            // 
            btn_Cancelar_Venta.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Venta.Dock = DockStyle.Fill;
            btn_Cancelar_Venta.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Venta.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Venta.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Venta.ForeColor = Color.White;
            btn_Cancelar_Venta.Location = new Point(318, 3);
            btn_Cancelar_Venta.Name = "btn_Cancelar_Venta";
            btn_Cancelar_Venta.Size = new Size(309, 62);
            btn_Cancelar_Venta.TabIndex = 0;
            btn_Cancelar_Venta.Text = "Cancelar";
            btn_Cancelar_Venta.UseVisualStyleBackColor = false;
            btn_Cancelar_Venta.Click += btn_Cancelar_Autor_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(cb_Id_Tienda);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(dtp_Fecha_Ord_Venta);
            panel2.Controls.Add(cb_Id_Titulo);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(txt_Term_Pago_Venta);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(txt_Cantidad_Venta);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(txt_Numero_Ord_Venta);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 39);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(630, 342);
            panel2.TabIndex = 4;
            // 
            // cb_Id_Tienda
            // 
            cb_Id_Tienda.BackColor = SystemColors.Window;
            cb_Id_Tienda.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Id_Tienda.FormattingEnabled = true;
            cb_Id_Tienda.Location = new Point(150, 12);
            cb_Id_Tienda.Name = "cb_Id_Tienda";
            cb_Id_Tienda.Size = new Size(381, 39);
            cb_Id_Tienda.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(3, 4, 94);
            label7.Location = new Point(12, 19);
            label7.Name = "label7";
            label7.Size = new Size(135, 32);
            label7.TabIndex = 24;
            label7.Text = "Tienda (ID):";
            // 
            // dtp_Fecha_Ord_Venta
            // 
            dtp_Fecha_Ord_Venta.CalendarForeColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Ord_Venta.CalendarTitleBackColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Ord_Venta.CalendarTitleForeColor = Color.FromArgb(3, 4, 94);
            dtp_Fecha_Ord_Venta.Location = new Point(189, 119);
            dtp_Fecha_Ord_Venta.Name = "dtp_Fecha_Ord_Venta";
            dtp_Fecha_Ord_Venta.Size = new Size(419, 39);
            dtp_Fecha_Ord_Venta.TabIndex = 23;
            // 
            // cb_Id_Titulo
            // 
            cb_Id_Titulo.BackColor = SystemColors.Window;
            cb_Id_Titulo.ForeColor = Color.FromArgb(3, 4, 94);
            cb_Id_Titulo.FormattingEnabled = true;
            cb_Id_Titulo.Location = new Point(142, 290);
            cb_Id_Titulo.Name = "cb_Id_Titulo";
            cb_Id_Titulo.Size = new Size(381, 39);
            cb_Id_Titulo.TabIndex = 22;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(3, 4, 94);
            label6.Location = new Point(12, 297);
            label6.Name = "label6";
            label6.Size = new Size(124, 32);
            label6.TabIndex = 8;
            label6.Text = "Título (ID):";
            // 
            // txt_Term_Pago_Venta
            // 
            txt_Term_Pago_Venta.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Term_Pago_Venta.Location = new Point(227, 232);
            txt_Term_Pago_Venta.Name = "txt_Term_Pago_Venta";
            txt_Term_Pago_Venta.Size = new Size(381, 39);
            txt_Term_Pago_Venta.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(3, 4, 94);
            label5.Location = new Point(12, 239);
            label5.Name = "label5";
            label5.Size = new Size(209, 32);
            label5.TabIndex = 6;
            label5.Text = "Términos de Pago:";
            // 
            // txt_Cantidad_Venta
            // 
            txt_Cantidad_Venta.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Cantidad_Venta.Location = new Point(139, 175);
            txt_Cantidad_Venta.Name = "txt_Cantidad_Venta";
            txt_Cantidad_Venta.Size = new Size(381, 39);
            txt_Cantidad_Venta.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(12, 182);
            label4.Name = "label4";
            label4.Size = new Size(121, 32);
            label4.TabIndex = 4;
            label4.Text = "Cantidad: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(3, 4, 94);
            label3.Location = new Point(12, 126);
            label3.Name = "label3";
            label3.Size = new Size(162, 32);
            label3.TabIndex = 2;
            label3.Text = " Fecha Orden:";
            // 
            // txt_Numero_Ord_Venta
            // 
            txt_Numero_Ord_Venta.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Numero_Ord_Venta.Location = new Point(199, 62);
            txt_Numero_Ord_Venta.Name = "txt_Numero_Ord_Venta";
            txt_Numero_Ord_Venta.Size = new Size(381, 39);
            txt_Numero_Ord_Venta.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(12, 69);
            label2.Name = "label2";
            label2.Size = new Size(181, 32);
            label2.TabIndex = 0;
            label2.Text = "Número Orden:";
            // 
            // frm_guar_edi_venta
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(630, 449);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_venta";
            Text = "Venta";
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
        private Button btn_Guardar_Venta;
        private Button btn_Cancelar_Venta;
        private Panel panel2;
        private Label label6;
        private TextBox txt_Term_Pago_Venta;
        private Label label5;
        private TextBox txt_Cantidad_Venta;
        private Label label4;
        private TextBox txt_Apellido_Autor;
        private Label label3;
        private TextBox txt_Numero_Ord_Venta;
        private Label label2;
        private ComboBox cb_Id_Titulo;
        private DateTimePicker dtp_Fecha_Ord_Venta;
        private ComboBox cb_Id_Tienda;
        private Label label7;
    }
}