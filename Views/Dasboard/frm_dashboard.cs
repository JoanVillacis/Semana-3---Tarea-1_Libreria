

namespace Semana3_Tr1_Instpubs.Views.Dasboard
{
    using Semana3_Tr1_Instpubs.Views.Autores;
    using Semana3_Tr1_Instpubs.Views.Informacion_Editorial;
    using Semana3_Tr1_Instpubs.Views.Titulos;
    using Semana3_Tr1_Instpubs.Views.Editoriales;
    using Semana3_Tr1_Instpubs.Views.Autores___Libros;
    using Semana3_Tr1_Instpubs.Views.Ventas;
    using Semana3_Tr1_Instpubs.Views.Descuentos;
    using Semana3_Tr1_Instpubs.Views.Regalias;
    public partial class frm_dashboard : Form
    {
        public frm_dashboard()
        {
            InitializeComponent();
        }

        private void editorialesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_editoriales = new frm_lista_editoriales();
            frm_lista_editoriales.ShowDialog();
        }

        private void informaciónEditorialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_info_editorial = new frm_lista_info_editorial();
            frm_lista_info_editorial.ShowDialog();
        }

        private void títulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_titulos = new frm_lista_titulos();
            frm_lista_titulos.ShowDialog();
        }

        private void autoresToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var frm_lista_autores = new frm_lista_autores();
            frm_lista_autores.ShowDialog();
        }

        private void autorTítulosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_autores_titulos = new frm_lista_autores_titulos();
            frm_lista_autores_titulos.ShowDialog();
        }

        private void tiendasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_tiendas = new frm_lista_tiendas();
            frm_lista_tiendas.ShowDialog();
        }

        private void ventasToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var frm_lista_ventas = new frm_lista_ventas();
            frm_lista_ventas.ShowDialog();
        }

        private void descuentosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_descuentos = new frm_lista_descuentos();
            frm_lista_descuentos.ShowDialog();
        }

        private void regalíasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_regalias = new frm_lista_regalias();
            frm_lista_regalias.ShowDialog();
        }

        private void puestosDeTrbajoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_pues_trabajos = new Puestos_Trabajos.frm_pues_trabajos();
            frm_pues_trabajos.ShowDialog();
        }

        private void empleadosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var frm_lista_empleados = new Empleados.frm_lista_empleados();
            frm_lista_empleados.ShowDialog();
        }

        private void frm_dashboard_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}
