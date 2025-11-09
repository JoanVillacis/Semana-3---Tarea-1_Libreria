using Semana3_Tr1_Instpubs.Config;
using System.Data.SqlClient;
using Semana3_Tr1_Instpubs.Models;

namespace Semana3_Tr1_Instpubs.Controller
{
    public class Usuario_Controller
    {
        conexion cn = new conexion();
        public bool validar_login(string usuario, string password)
        {
            using (SqlConnection con = cn.obtenerConexion())
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM usuarios WHERE usuario=@u AND clave=@p",
                    con);

                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@p", password);

                int count = (int)cmd.ExecuteScalar();

                return count == 1;   // true si existe
            }
        }
    }
}
