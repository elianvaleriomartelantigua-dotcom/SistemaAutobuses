using Microsoft.Data.SqlClient;
using Datos.Conexion;
using Entidades.Models;
using System.Data;

namespace Datos.Repositories
{
    public class RutaRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();

        public void Insertar(Ruta ruta)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarRuta", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@NombreRuta", ruta.NombreRuta);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}