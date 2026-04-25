using Microsoft.Data.SqlClient;
using Datos.Conexion;
using Entidades.Models;
using System.Data;

namespace Datos.Repositories
{
    public class LoginRepository
    {
        private readonly ConexionDB conexion = new ConexionDB();

        public Usuario ValidarLogin(string username, string password)
        {
            using (SqlConnection conn = conexion.ObtenerConexion())
            {
                SqlCommand cmd = new SqlCommand("sp_Login", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Usuario
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Username = reader["Username"].ToString(),
                        Rol = reader["Rol"].ToString()
                    };
                }

                return null;
            }
        }
    }
}