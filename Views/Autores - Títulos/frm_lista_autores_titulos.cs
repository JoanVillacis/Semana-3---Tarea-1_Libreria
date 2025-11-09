

using Semana3_Tr1_Instpubs.Views.Autores;
using Semana3_Tr1_Instpubs.Views.Autores___Títulos;

namespace Semana3_Tr1_Instpubs.Views.Autores___Libros
{
    public partial class frm_lista_autores_titulos : Form
    {
        public frm_lista_autores_titulos()
        {
            InitializeComponent();
        }

        private void btn_Salir_Autor_Titulo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Autor_Titulo_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_autor_titulo = new frm_guar_edi_autor_titulo();
            frm_guar_edi_autor_titulo.ShowDialog();
        }

        private void btn_Editar_Autor_Titulo_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_autor_titulo = new frm_guar_edi_autor_titulo();
            frm_guar_edi_autor_titulo.ShowDialog();
        }
    }
}
