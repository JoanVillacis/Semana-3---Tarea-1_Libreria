using Semana3_Tr1_Instpubs.Views.Autores;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semana3_Tr1_Instpubs.Views.Titulos
{
    public partial class frm_lista_titulos : Form
    {
        public frm_lista_titulos()
        {
            InitializeComponent();
        }

        private void frm_lista_titulos_Load(object sender, EventArgs e)
        {

        }

        private void btn_Salir_Titulo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn_Crear_Titulo_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_titulo = new frm_guar_edi_titulo();
            frm_guar_edi_titulo.ShowDialog();
        }

        private void btn_Editar_Titulo_Click(object sender, EventArgs e)
        {
            var frm_guar_edi_titulo = new frm_guar_edi_titulo();
            frm_guar_edi_titulo.ShowDialog();
        }
    }
}
