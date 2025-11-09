

namespace Semana3_Tr1_Instpubs.Views.Autores
{
    public partial class frm_lista_autores : Form
    {
        public frm_lista_autores()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Crear_Click(object sender, EventArgs e)
        {
            var frm_crear_autor = new frm_guar_edi_autor();
            frm_crear_autor.ShowDialog();
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Editar_Click(object sender, EventArgs e)
        {
            var frm_crear_autor = new frm_guar_edi_autor();
            frm_crear_autor.ShowDialog();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
