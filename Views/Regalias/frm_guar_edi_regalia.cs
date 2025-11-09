using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semana3_Tr1_Instpubs.Views.Regalias
{
    public partial class frm_guar_edi_regalia : Form
    {
        public frm_guar_edi_regalia()
        {
            InitializeComponent();
        }

        private void btn_Salir_Regalia_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Cancelar_Autor_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
