using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class CategoriaDAL : ICategoriaDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public CategoriaDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public CategoriaPaginadoDto ObtenerCategoriasPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            CategoriasBuscarDto filtro)
        {
            CategoriaPaginadoDto resultado = new CategoriaPaginadoDto();

            using (SqlConnection cn = _connectionFactory.CreateConnection())
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SpCategoriasBuscarConPaginacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@PageIndex", SqlDbType.Int).Value = pageIndex;
                    cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

                    cmd.Parameters.Add("@IdIni", SqlDbType.Int).Value =
                        (object)filtro.IdIni ?? DBNull.Value;

                    cmd.Parameters.Add("@IdFin", SqlDbType.Int).Value =
                        (object)filtro.IdFin ?? DBNull.Value;

                    cmd.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 15).Value =
                        (object)filtro.CategoryName ?? DBNull.Value;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Primer resultset: total de registros y página actual.
                        if (reader.Read())
                        {
                            resultado.TotalRegistros =
                                Convert.ToInt32(reader["TotalRegistros"]);

                            resultado.PageIndex =
                                Convert.ToInt32(reader["PageIndex"]);
                        }

                        // Segundo resultset: categorías de la página.
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                resultado.Categorias.Add(new Categoria
                                {
                                    CategoryID =
                                        Convert.ToInt32(reader["CategoryID"]),

                                    CategoryName =
                                        reader["CategoryName"].ToString(),

                                    Description =
                                        reader["Description"] == DBNull.Value
                                            ? null
                                            : reader["Description"].ToString(),

                                    Picture = reader["Picture"] as byte[]
                                });
                            }
                        }
                    }
                }
            }

            return resultado;
        }

        public Categoria ObtenerCategoriaPorId(int id)
        {
            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpCategoriaObtenerPorIdV2", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;

                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Categoria
                        {
                            CategoryID = dr["CategoryID"] != DBNull.Value
                                ? Convert.ToInt32(dr["CategoryID"])
                                : 0,

                            CategoryName = dr["CategoryName"] != DBNull.Value
                                ? dr["CategoryName"].ToString()
                                : null,

                            Description = dr["Description"] != DBNull.Value
                                ? dr["Description"].ToString()
                                : null,

                            Picture = dr["Picture"] as byte[],

                            RowVersion = dr["RowVersion"] != DBNull.Value
                                ? (byte[])dr["RowVersion"]
                                : null
                        };
                    }
                }
            }

            return null;
        }

        public int Eliminar(Categoria categoria)
        {
            int numRegs = 0;

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpCategoriaEliminar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value =
                    categoria.CategoryID;

                var pRowVersion =
                    cmd.Parameters.Add("@RowVersion", SqlDbType.Binary, 8);

                pRowVersion.Value =
                    (object)categoria.RowVersion ?? DBNull.Value;

                var returnParameter =
                    cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);

                returnParameter.Direction = ParameterDirection.ReturnValue;

                conn.Open();

                cmd.ExecuteNonQuery();

                numRegs = Convert.ToInt32(returnParameter.Value);
            }

            return numRegs;
        }
        public int Insertar(Categoria categoria)
        {
            int numRegs = 0;
            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpCategoriaInsertar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryName", categoria.CategoryName);
                cmd.Parameters.AddWithValue("@Description", categoria.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Picture", categoria.Picture ?? (object)DBNull.Value);
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Direction =
                    ParameterDirection.Output;
                conn.Open();
                numRegs = cmd.ExecuteNonQuery();
            }
            return numRegs;
        }
        public int Actualizar(Categoria categoria)
        {
            int numRegs = 0;
            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpCategoriaActualizar", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryID", categoria.CategoryID);
                cmd.Parameters.AddWithValue("@CategoryName", categoria.CategoryName);
                cmd.Parameters.AddWithValue("@Description", categoria.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Picture", categoria.Picture ?? (object)DBNull.Value);
                var pRrowVersion = cmd.Parameters.Add("@RowVersion", SqlDbType.Binary, 8);
                pRrowVersion.Value = categoria.RowVersion ?? (object)DBNull.Value;
                // Parámetro de retorno
                var returnParameter = cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;
                conn.Open();
                cmd.ExecuteNonQuery();
                numRegs = (int)returnParameter.Value;
            }
            return numRegs;
        }
        public List<Categoria> ObtenerCategoriasRpt()
        {
            var categorias = new List<Categoria>();

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpCategoriaObtener", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@top100", SqlDbType.Bit).Value = true;

                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        categorias.Add(new Categoria
                        {
                            CategoryID = dr["CategoryID"] != DBNull.Value
                                ? Convert.ToInt32(dr["CategoryID"])
                                : 0,

                            CategoryName = dr["CategoryName"] != DBNull.Value
                                ? dr["CategoryName"].ToString()
                                : null,

                            Description = dr["Description"] != DBNull.Value
                                ? dr["Description"].ToString()
                                : null,

                            Picture = dr["Picture"] != DBNull.Value
                                ? (byte[])dr["Picture"]
                                : null
                        });
                    }
                }
            }

            return categorias;
        }
    }
}
