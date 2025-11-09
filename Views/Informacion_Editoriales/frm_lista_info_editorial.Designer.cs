namespace Semana3_Tr1_Instpubs.Views.Informacion_Editorial
{
    partial class frm_lista_info_editorial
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
            panel2 = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btn_Salir_Info_Edit = new Button();
            btn_Eliminar_Info_Edit = new Button();
            btn_Editar_Info_Edit = new Button();
            btn_Crear_Info_Edit = new Button();
            dgv_Lista_Info_Edi = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Info_Edi).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(0);
            panel1.Name = "panel1";
            panel1.Size = new Size(515, 48);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(0, 119, 182);
            label1.Location = new Point(113, 9);
            label1.Name = "label1";
            label1.Size = new Size(294, 32);
            label1.TabIndex = 1;
            label1.Text = "INFORMACIÓN EDITORIAL";
            // 
            // panel2
            // 
            panel2.Controls.Add(tableLayoutPanel1);
            panel2.Controls.Add(dgv_Lista_Info_Edi);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 48);
            panel2.Margin = new Padding(0);
            panel2.Name = "panel2";
            panel2.Size = new Size(515, 514);
            panel2.TabIndex = 1;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btn_Salir_Info_Edit, 3, 0);
            tableLayoutPanel1.Controls.Add(btn_Eliminar_Info_Edit, 2, 0);
            tableLayoutPanel1.Controls.Add(btn_Editar_Info_Edit, 1, 0);
            tableLayoutPanel1.Controls.Add(btn_Crear_Info_Edit, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Bottom;
            tableLayoutPanel1.Location = new Point(0, 435);
            tableLayoutPanel1.Margin = new Padding(5, 4, 5, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(515, 79);
            tableLayoutPanel1.TabIndex = 3;
            // 
            // btn_Salir_Info_Edit
            // 
            btn_Salir_Info_Edit.BackColor = Color.FromArgb(0, 119, 182);
            btn_Salir_Info_Edit.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Salir_Info_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Salir_Info_Edit.FlatStyle = FlatStyle.Flat;
            btn_Salir_Info_Edit.ForeColor = Color.White;
            btn_Salir_Info_Edit.Location = new Point(387, 3);
            btn_Salir_Info_Edit.Name = "btn_Salir_Info_Edit";
            btn_Salir_Info_Edit.Size = new Size(125, 64);
            btn_Salir_Info_Edit.TabIndex = 4;
            btn_Salir_Info_Edit.Text = "Salir";
            btn_Salir_Info_Edit.UseVisualStyleBackColor = false;
            btn_Salir_Info_Edit.Click += btn_Salir_Click;
            // 
            // btn_Eliminar_Info_Edit
            // 
            btn_Eliminar_Info_Edit.BackColor = Color.FromArgb(0, 180, 216);
            btn_Eliminar_Info_Edit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Eliminar_Info_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Eliminar_Info_Edit.FlatStyle = FlatStyle.Flat;
            btn_Eliminar_Info_Edit.ForeColor = Color.White;
            btn_Eliminar_Info_Edit.Location = new Point(259, 3);
            btn_Eliminar_Info_Edit.Name = "btn_Eliminar_Info_Edit";
            btn_Eliminar_Info_Edit.Size = new Size(122, 64);
            btn_Eliminar_Info_Edit.TabIndex = 3;
            btn_Eliminar_Info_Edit.Text = "Eliminar";
            btn_Eliminar_Info_Edit.UseVisualStyleBackColor = false;
            // 
            // btn_Editar_Info_Edit
            // 
            btn_Editar_Info_Edit.BackColor = Color.FromArgb(0, 180, 216);
            btn_Editar_Info_Edit.FlatAppearance.BorderColor = Color.FromArgb(0, 119, 182);
            btn_Editar_Info_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Editar_Info_Edit.FlatStyle = FlatStyle.Flat;
            btn_Editar_Info_Edit.ForeColor = Color.White;
            btn_Editar_Info_Edit.Location = new Point(131, 3);
            btn_Editar_Info_Edit.Name = "btn_Editar_Info_Edit";
            btn_Editar_Info_Edit.Size = new Size(122, 64);
            btn_Editar_Info_Edit.TabIndex = 2;
            btn_Editar_Info_Edit.Text = "Editar";
            btn_Editar_Info_Edit.UseVisualStyleBackColor = false;
            btn_Editar_Info_Edit.Click += btn_Editar_Info_Edit_Click;
            // 
            // btn_Crear_Info_Edit
            // 
            btn_Crear_Info_Edit.BackColor = Color.FromArgb(0, 119, 182);
            btn_Crear_Info_Edit.FlatAppearance.BorderColor = Color.FromArgb(3, 4, 94);
            btn_Crear_Info_Edit.FlatAppearance.MouseOverBackColor = Color.FromArgb(144, 224, 239);
            btn_Crear_Info_Edit.FlatStyle = FlatStyle.Flat;
            btn_Crear_Info_Edit.ForeColor = Color.White;
            btn_Crear_Info_Edit.Location = new Point(3, 3);
            btn_Crear_Info_Edit.Name = "btn_Crear_Info_Edit";
            btn_Crear_Info_Edit.Size = new Size(122, 64);
            btn_Crear_Info_Edit.TabIndex = 1;
            btn_Crear_Info_Edit.Text = "Crear";
            btn_Crear_Info_Edit.UseVisualStyleBackColor = false;
            btn_Crear_Info_Edit.Click += btn_Crear_Info_Edit_Click;
            // 
            // dgv_Lista_Info_Edi
            // 
            dgv_Lista_Info_Edi.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv_Lista_Info_Edi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(0, 119, 182);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv_Lista_Info_Edi.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv_Lista_Info_Edi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 14F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(0, 180, 216);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgv_Lista_Info_Edi.DefaultCellStyle = dataGridViewCellStyle2;
            dgv_Lista_Info_Edi.EnableHeadersVisualStyles = false;
            dgv_Lista_Info_Edi.GridColor = Color.FromArgb(202, 240, 248);
            dgv_Lista_Info_Edi.Location = new Point(5, 4);
            dgv_Lista_Info_Edi.Margin = new Padding(5, 4, 5, 4);
            dgv_Lista_Info_Edi.Name = "dgv_Lista_Info_Edi";
            dgv_Lista_Info_Edi.RowHeadersVisible = false;
            dgv_Lista_Info_Edi.RowHeadersWidth = 51;
            dgv_Lista_Info_Edi.Size = new Size(507, 430);
            dgv_Lista_Info_Edi.TabIndex = 1;
            // 
            // frm_lista_info_editorial
            // 
            AutoScaleDimensions = new SizeF(13F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(202, 240, 248);
            ClientSize = new Size(515, 562);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Segoe UI", 14F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(0);
            MaximizeBox = false;
            Name = "frm_lista_info_editorial";
            Text = "Menú";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_Lista_Info_Edi).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private DataGridView dgv_Lista_Info_Edi;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btn_Salir_Info_Edit;
        private Button btn_Eliminar_Info_Edit;
        private Button btn_Editar_Info_Edit;
        private Button btn_Crear_Info_Edit;
    }
}