using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semana3_Tr1_Instpubs.Views.Empleados
{
    public partial class frm_guar_edi_empleado : Form
    {
        public frm_guar_edi_empleado()
        {
            InitializeComponent();
        }

        private void btn_Cancelar_Empleado_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
