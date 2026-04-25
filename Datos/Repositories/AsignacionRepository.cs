using Microsoft.Data.SqlClient;
using Datos.Conexion;
using System.Data;

namespace Datos.Repositories
{
    public class AsignacionRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();

        public DataTable ObtenerChoferesDisponibles()
        {
            using SqlConnection conn = conexion.ObtenerConexion();
            SqlDataAdapter da = new SqlDataAdapter(
                "sp_ChoferesDisponibles", conn);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public DataTable ObtenerAutobusesDisponibles()
        {
            using SqlConnection conn = conexion.ObtenerConexion();
            SqlDataAdapter da = new SqlDataAdapter(
                "sp_AutobusesDisponibles", conn);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public DataTable ObtenerRutasDisponibles()
        {
            using SqlConnection conn = conexion.ObtenerConexion();
            SqlDataAdapter da = new SqlDataAdapter(
                "sp_RutasDisponibles", conn);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public void Asignar(int choferId, int autobusId, int rutaId)
        {
            using SqlConnection conn = conexion.ObtenerConexion();

            SqlCommand cmd = new SqlCommand("sp_Asignar", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ChoferId", choferId);
            cmd.Parameters.AddWithValue("@AutobusId", autobusId);
            cmd.Parameters.AddWithValue("@RutaId", rutaId);

            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}