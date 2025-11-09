
namespace Semana3_Tr1_Instpubs.Views.Regalias
{
    public partial class frm_lista_regalias : Form
    {
        public frm_lista_regalias()
        {
            InitializeComponent();
        }

        private void btn_Salir_Regalia_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Regalia_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_regalia = new frm_guar_edi_regalia();
            frm_guar_edi_regalia.ShowDialog();
        }

        private void btn_Editar_Regalia_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_regalia = new frm_guar_edi_regalia();
            frm_guar_edi_regalia.ShowDialog();
        }
    }
}
