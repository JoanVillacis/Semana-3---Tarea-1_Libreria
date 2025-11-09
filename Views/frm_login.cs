using Semana3_Tr1_Instpubs.Controller;
namespace Semana3_Tr1_Instpubs.Views
{
    
    using Semana3_Tr1_Instpubs.Views.Dasboard;
    public partial class frm_login : Form
    {
        int intentos = 0;
        Usuario_Controller controller = new Usuario_Controller();
        public frm_login()
        {
            InitializeComponent();
        }

        private void btn_Ingresar_Click(object sender, EventArgs e)
        {
            string _usuario = txt_Usuario_Login.Text.Trim();
            string _password = txt_Password_Login.Text.Trim();

            if (_usuario == "" || _password == "")
            {
                MessageBox.Show("Ingrese Usuario y Contraseña");
                return;
            }

            bool valido = controller.validar_login(_usuario, _password);

            if (valido)
            {
                MessageBox.Show("Bienvenido " + _usuario);

                var frm_dashboard = new frm_dashboard();
                frm_dashboard.Show();
                this.Hide();
            }
            else
            {
                intentos++;

                MessageBox.Show("Datos incorrectos. Intento " + intentos + " de 3");

                if (intentos >= 3)
                {
                    MessageBox.Show("Se superaron los 3 intentos. El sistema se cerrará.");
                    Application.Exit();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void frm_login_Load(object sender, EventArgs e)
        {

        }

        private void btn_Salir_Login_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
