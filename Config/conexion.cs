using System.Data.SqlClient;

namespace Semana3_Tr1_Instpubs.Config
{
    public class conexion
    {
        //server
        //uid => User Id
        //pwd => Password
        //database
        private readonly string cadena_conexion =
            "server =.;uid=sa;pwd=12345;database=pubs";
        public SqlConnection obtenerConexion()
        {
            SqlConnection sqlConnection = new SqlConnection(cadena_conexion);
            return sqlConnection;
        }

    }
}
