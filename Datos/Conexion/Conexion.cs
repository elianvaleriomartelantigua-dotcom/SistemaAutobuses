using Microsoft.Data.SqlClient;

namespace Datos.Conexion
{
    public class ConexionDB
    {
        private readonly string cadena =
            "Server=localhost;Database=ControlAutobuses;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}