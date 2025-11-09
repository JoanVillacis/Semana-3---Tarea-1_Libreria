
namespace Semana3_Tr1_Instpubs.Views.Ventas
{
    public partial class frm_lista_tiendas : Form
    {
        public frm_lista_tiendas()
        {
            InitializeComponent();
        }

        private void btn_Salir_Tienda_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Tienda_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_tienda = new frm_guar_edi_tienda();
            frm_guar_edi_tienda.ShowDialog();
        }

        private void btn_Editar_Tienda_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_tienda = new frm_guar_edi_tienda();
            frm_guar_edi_tienda.ShowDialog();
        }
    }
}
