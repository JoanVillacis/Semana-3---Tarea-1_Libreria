namespace Semana3_Tr1_Instpubs.Views.Informacion_Editorial
{
    partial class frm_guar_edi_info_edit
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
            btn_Guardar_Info_Edit = new Button();
            btn_Cancelar_Info_Edit = new Button();
            panel2 = new Panel();
            btn_cargar_imagen_Edit = new Button();
            pb_Info_Edi_Logo = new PictureBox();
            txt_Info_Edi_Info = new TextBox();
            label4 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pb_Info_Edi_Logo).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(612, 60);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(227, 15);
            label1.Margin = new Padding(5, 0, 5, 0);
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
            tableLayoutPanel1.Controls.Add(btn_Guardar_Info_Edit, 0, 0);
            tableLayoutPanel1.Controls.Add(btn_Cancelar_Info_Edit, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 357);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(612, 77);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Guardar_Info_Edit
            // 
            btn_Guardar_Info_Edit.BackColor = Color.FromArgb(0, 119, 182);
            btn_Guardar_Info_Edit.Dock = DockStyle.Fill;
            btn_Guardar_Info_Edit.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Guardar_Info_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Guardar_Info_Edit.FlatStyle = FlatStyle.Flat;
            btn_Guardar_Info_Edit.ForeColor = Color.White;
            btn_Guardar_Info_Edit.Location = new Point(5, 5);
            btn_Guardar_Info_Edit.Margin = new Padding(5);
            btn_Guardar_Info_Edit.Name = "btn_Guardar_Info_Edit";
            btn_Guardar_Info_Edit.Size = new Size(296, 67);
            btn_Guardar_Info_Edit.TabIndex = 1;
            btn_Guardar_Info_Edit.Text = "Guardar";
            btn_Guardar_Info_Edit.UseVisualStyleBackColor = false;
            // 
            // btn_Cancelar_Info_Edit
            // 
            btn_Cancelar_Info_Edit.BackColor = Color.FromArgb(0, 180, 216);
            btn_Cancelar_Info_Edit.Dock = DockStyle.Fill;
            btn_Cancelar_Info_Edit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Cancelar_Info_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Cancelar_Info_Edit.FlatStyle = FlatStyle.Flat;
            btn_Cancelar_Info_Edit.ForeColor = Color.White;
            btn_Cancelar_Info_Edit.Location = new Point(311, 5);
            btn_Cancelar_Info_Edit.Margin = new Padding(5);
            btn_Cancelar_Info_Edit.Name = "btn_Cancelar_Info_Edit";
            btn_Cancelar_Info_Edit.Size = new Size(296, 67);
            btn_Cancelar_Info_Edit.TabIndex = 0;
            btn_Cancelar_Info_Edit.Text = "Cancelar";
            btn_Cancelar_Info_Edit.UseVisualStyleBackColor = false;
            btn_Cancelar_Info_Edit.Click += btn_Cancelar_Autor_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(btn_cargar_imagen_Edit);
            panel2.Controls.Add(pb_Info_Edi_Logo);
            panel2.Controls.Add(txt_Info_Edi_Info);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 60);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(612, 297);
            panel2.TabIndex = 4;
            // 
            // btn_cargar_imagen_Edit
            // 
            btn_cargar_imagen_Edit.BackColor = Color.FromArgb(0, 180, 216);
            btn_cargar_imagen_Edit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_cargar_imagen_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_cargar_imagen_Edit.FlatStyle = FlatStyle.Flat;
            btn_cargar_imagen_Edit.ForeColor = Color.White;
            btn_cargar_imagen_Edit.Location = new Point(477, 93);
            btn_cargar_imagen_Edit.Margin = new Padding(5);
            btn_cargar_imagen_Edit.Name = "btn_cargar_imagen_Edit";
            btn_cargar_imagen_Edit.Size = new Size(121, 57);
            btn_cargar_imagen_Edit.TabIndex = 11;
            btn_cargar_imagen_Edit.Text = "Cargar";
            btn_cargar_imagen_Edit.UseVisualStyleBackColor = false;
            // 
            // pb_Info_Edi_Logo
            // 
            pb_Info_Edi_Logo.Location = new Point(207, 24);
            pb_Info_Edi_Logo.Margin = new Padding(5);
            pb_Info_Edi_Logo.Name = "pb_Info_Edi_Logo";
            pb_Info_Edi_Logo.Size = new Size(260, 199);
            pb_Info_Edi_Logo.TabIndex = 10;
            pb_Info_Edi_Logo.TabStop = false;
            // 
            // txt_Info_Edi_Info
            // 
            txt_Info_Edi_Info.ForeColor = Color.FromArgb(3, 4, 94);
            txt_Info_Edi_Info.Location = new Point(208, 233);
            txt_Info_Edi_Info.Margin = new Padding(5);
            txt_Info_Edi_Info.Name = "txt_Info_Edi_Info";
            txt_Info_Edi_Info.Size = new Size(374, 39);
            txt_Info_Edi_Info.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(3, 4, 94);
            label4.Location = new Point(20, 238);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(154, 32);
            label4.TabIndex = 4;
            label4.Text = "Información: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(3, 4, 94);
            label2.Location = new Point(20, 23);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(86, 32);
            label2.TabIndex = 0;
            label2.Text = "Logo:  ";
            label2.Click += label2_Click;
            // 
            // frm_guar_edi_info_edit
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(612, 434);
            Controls.Add(panel2);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            MaximizeBox = false;
            Name = "frm_guar_edi_info_edit";
            Text = "Información Editorial";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pb_Info_Edi_Logo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Guardar_Info_Edit;
        private Button btn_Cancelar_Info_Edit;
        private Panel panel2;
        private TextBox txt_Info_Edi_Info;
        private Label label4;
        private Label label2;
        private PictureBox pb_Info_Edi_Logo;
        private Button btn_cargar_imagen_Edit;
    }
}