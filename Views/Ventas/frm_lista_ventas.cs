
namespace Semana3_Tr1_Instpubs.Views.Ventas
{
    public partial class frm_lista_ventas : Form
    {
        public frm_lista_ventas()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_Salir_Autor_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Venta_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_venta = new frm_guar_edi_venta();
            frm_guar_edi_venta.ShowDialog();
        }

        private void btn_Editar_Venta_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_venta = new frm_guar_edi_venta();
            frm_guar_edi_venta.ShowDialog();
        }
    }
}
