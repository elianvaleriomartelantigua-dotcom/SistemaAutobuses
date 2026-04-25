using Microsoft.Data.SqlClient;
using Datos.Conexion;
using Entidades.Models;
using System.Data;

namespace Datos.Repositories
{
    public class AutobusRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();

        public void Insertar(Autobus autobus)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarAutobus", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Marca", autobus.Marca);
                cmd.Parameters.AddWithValue("@Modelo", autobus.Modelo);
                cmd.Parameters.AddWithValue("@Placa", autobus.Placa);
                cmd.Parameters.AddWithValue("@Color", autobus.Color);
                cmd.Parameters.AddWithValue("@Año", autobus.Año);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}