
namespace Semana3_Tr1_Instpubs.Views.Descuentos
{
    public partial class frm_lista_descuentos : Form
    {
        public frm_lista_descuentos()
        {
            InitializeComponent();
        }

        private void btn_Salir_Descuento_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Descuento_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_descuento = new frm_guar_edi_descuento();
            frm_guar_edi_descuento.ShowDialog();
        }

        private void btn_Editar_Descuento_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_descuento = new frm_guar_edi_descuento();
            frm_guar_edi_descuento.ShowDialog();
        }
    }
}
