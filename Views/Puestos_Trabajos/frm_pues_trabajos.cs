
namespace Semana3_Tr1_Instpubs.Views.Puestos_Trabajos
{
    public partial class frm_pues_trabajos : Form
    {
        public frm_pues_trabajos()
        {
            InitializeComponent();
        }

        private void btn_Salir_Autor_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Pues_Trab_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_pues_trabajo = new frm_guar_edi_pues_trabajo();
            frm_guar_edi_pues_trabajo.ShowDialog();
        }

        private void btn_Editar_Pues_Trab_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_pues_trabajo = new frm_guar_edi_pues_trabajo();
            frm_guar_edi_pues_trabajo.ShowDialog();
        }
    }
}
