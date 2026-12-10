using NorthwindTradersV10DAL.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class PermisoDAL : IPermisoDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public PermisoDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public HashSet<int> ObtenerPermisosPorUsuarioId(int idUsuario)
        {
            HashSet<int> permisosIds = new HashSet<int>();
            using (var cn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpPermisosObtenerPorUsuarioId", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioId", idUsuario);
                cn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        permisosIds.Add(reader.GetInt32(reader.GetOrdinal("PermisoId")));
                    }
                }
            }
            return permisosIds;
        }
        public DataTable ObtenerPermisosConcedidos(int usuarioId)
        {
            DataTable dt = new DataTable();
            using (var cn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpPermisosObtenerConcedidos", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);
                var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        public DataTable ObtenerPermisosDeCatalogo()
        {
            DataTable dt = new DataTable();
            using (var cn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpPermisosObtenerDeCatalogo", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                var da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        public void InsertarPermiso(int idUsuario, int permisoId)
        {
            try
            {
                using (var cn = _connectionFactory.CreateConnection())
                using (var cmd = new SqlCommand("SpPermisoInsertar", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@UsuarioId", idUsuario);
                    cmd.Parameters.AddWithValue("@PermisoId", permisoId);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Ignorar error de clave duplicada (permiso ya asignado)
            }
        }

        public void EliminarPermiso(int idUsuario, int permisoId)
        {
            using (var cn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpPermisoEliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioId", idUsuario);
                cmd.Parameters.AddWithValue("@PermisoId", permisoId);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void InsertarPermisos(int idUsuario, IEnumerable<int> permisosIds)
        {
            using (var cn = _connectionFactory.CreateConnection())
            {
                cn.Open();
                using (var transaction = cn.BeginTransaction())
                {
                    using (var cmd = cn.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = "SpPermisoInsertar";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@UsuarioId", idUsuario);
                        var pPermiso = cmd.Parameters.Add("@PermisoId", SqlDbType.Int);
                        try
                        {
                            foreach (var pid in permisosIds)
                            {
                                pPermiso.Value = pid;
                                cmd.ExecuteNonQuery();
                            }
                            transaction.Commit();
                        }
                        catch
                        {
                            try { transaction.Rollback(); } catch { /* Se conserva la excepción original. */ }
                            throw;
                        }
                    }
                }
            }
        }

        public int EliminarPermisos(int idUsuario)
        {
            int numRegs = 0;
            using (var cn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpPermisosEliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UsuarioId", idUsuario);
                cn.Open();
                numRegs = cmd.ExecuteNonQuery();
            }
            return numRegs;
        }
    }
}
