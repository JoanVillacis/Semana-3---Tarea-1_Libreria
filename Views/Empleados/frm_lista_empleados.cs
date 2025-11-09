

namespace Semana3_Tr1_Instpubs.Views.Empleados
{
    public partial class frm_lista_empleados : Form
    {
        public frm_lista_empleados()
        {
            InitializeComponent();
        }

        private void btn_Salir_Empleado_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Empleado_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_empleado = new frm_guar_edi_empleado();
            frm_guar_edi_empleado.ShowDialog();
        }

        private void btn_Editar_Empleado_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_empleado = new frm_guar_edi_empleado();
            frm_guar_edi_empleado.ShowDialog();
        }
    }
}
