using Semana3_Tr1_Instpubs.Views.Informacion_Editorial;

namespace Semana3_Tr1_Instpubs.Views.Informacion_Editorial
{
    public partial class frm_lista_info_editorial : Form
    {
        public frm_lista_info_editorial()
        {
            InitializeComponent();
        }

        private void btn_Salir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Info_Edit_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_info_edit = new frm_guar_edi_info_edit();
            frm_guar_edi_info_edit.ShowDialog();
        }

        private void btn_Editar_Info_Edit_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_info_edit = new frm_guar_edi_info_edit();
            frm_guar_edi_info_edit.ShowDialog();
        }
    }
}
