using System;
using System.Data;
using System.Data.SqlClient;
using NorthwindTradersV10DAL.Infrastructure;

namespace NorthwindTradersV10DAL
{
    public class UsuarioDAL : IUsuarioDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public UsuarioDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public int ValidarUsuario(
            string usuario,
            string password,
            out string nombreUsuarioAutenticado)
        {
            nombreUsuarioAutenticado = string.Empty;
            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand("SpUsuarioValidarLogin", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Usuario", SqlDbType.VarChar, 20).Value = usuario;
                command.Parameters.Add("@Password", SqlDbType.VarChar, 64).Value = password;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return 0;
                    nombreUsuarioAutenticado = string.Format(
                        "{0} {1} {2}",
                        reader["Nombres"],
                        reader["Paterno"],
                        reader["Materno"]).Trim();
                    return Convert.ToInt32(reader["Id"]);
                }
            }
        }
        public byte ValidarContraseñaActual(
            string usuario,
            string contrasenaActual)
        {
            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand("SpUsuarioValidarContrasenaActual", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Usuario", SqlDbType.VarChar, 20).Value = usuario;
                command.Parameters.Add("@Password", SqlDbType.VarChar, 64).Value = contrasenaActual;

                connection.Open();

                return Convert.ToByte(command.ExecuteScalar());
            }
        }
        public byte ActualizarContraseña(
            string usuario,
            string nuevaContrasena)
        {
            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand("SpUsuarioActualizarContrasena", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.Add("@Usuario", SqlDbType.VarChar, 20).Value = usuario;
                command.Parameters.Add("@Password", SqlDbType.VarChar, 64).Value = nuevaContrasena;

                connection.Open();

                return Convert.ToByte(command.ExecuteNonQuery());
            }
        }
    }
}