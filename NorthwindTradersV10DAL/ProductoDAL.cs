using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class ProductoDAL : IProductoDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        
        public ProductoDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public ProductoPaginadoDto ObtenerProductosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProductosBuscarDto filtro)
        {
            ProductoPaginadoDto resultado = new ProductoPaginadoDto();

            using (SqlConnection cn = _connectionFactory.CreateConnection())
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SpProductosBuscarConPaginacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@PageIndex", SqlDbType.Int).Value = pageIndex;
                    cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

                    cmd.Parameters.Add("@IdIni", SqlDbType.Int).Value =
                        (object)filtro.IdIni ?? DBNull.Value;

                    cmd.Parameters.Add("@IdFin", SqlDbType.Int).Value =
                        (object)filtro.IdFin ?? DBNull.Value;

                    cmd.Parameters.Add("@Producto", SqlDbType.NVarChar, 40).Value =
                        string.IsNullOrWhiteSpace(filtro.Producto)
                            ? (object)DBNull.Value
                            : filtro.Producto.Trim();

                    cmd.Parameters.Add("@Categoria", SqlDbType.Int).Value =
                        (object)filtro.Categoria ?? DBNull.Value;

                    cmd.Parameters.Add("@Proveedor", SqlDbType.Int).Value =
                        (object)filtro.Proveedor ?? DBNull.Value;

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

                        // Segundo resultset: productos de la página.
                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                resultado.Productos.Add(new Producto
                                {
                                    ProductID = Convert.ToInt32(reader["ProductID"]),

                                    ProductName = reader["ProductName"].ToString(),

                                    UnitPrice = reader["UnitPrice"] == DBNull.Value
                                        ? (decimal?)null
                                        : Convert.ToDecimal(reader["UnitPrice"]),

                                    UnitsInStock = reader["UnitsInStock"] == DBNull.Value
                                        ? (short?)null
                                        : Convert.ToInt16(reader["UnitsInStock"]),

                                    Discontinued =
                                        Convert.ToBoolean(reader["Discontinued"])
                                });
                            }
                        }
                    }
                }
            }

            return resultado;
        }
    }
}
