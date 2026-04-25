using Microsoft.Data.SqlClient;
using Datos.Conexion;
using Entidades.Models;
using System.Data;

namespace Datos.Repositories
{
    public class ChoferRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();

        public void Insertar(Chofer chofer)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarChofer", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Nombre", chofer.Nombre);
                cmd.Parameters.AddWithValue("@Apellido", chofer.Apellido);
                cmd.Parameters.AddWithValue("@FechaNacimiento", chofer.FechaNacimiento);
                cmd.Parameters.AddWithValue("@Cedula", chofer.Cedula);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}