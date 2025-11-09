

using Semana3_Tr1_Instpubs.Views.Autores;

namespace Semana3_Tr1_Instpubs.Views.Editoriales
{
    public partial class frm_lista_editoriales : Form
    {
        public frm_lista_editoriales()
        {
            InitializeComponent();
        }

        private void btn_Salir_Editorial_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Editorial_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_editorial = new frm_guar_edi_editorial();
            frm_guar_edi_editorial.ShowDialog();
        }

        private void btn_Editar_Editorial_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_editorial = new frm_guar_edi_editorial();
            frm_guar_edi_editorial.ShowDialog();
        }
    }
}
