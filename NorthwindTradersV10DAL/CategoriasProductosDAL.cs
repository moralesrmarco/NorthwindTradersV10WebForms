using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class CategoriasProductosDAL : ICategoriasProductosDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public CategoriasProductosDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public List<Producto> ObtenerProductosPorCategoriaId(int categoriaId)
        {
            var productos = new List<Producto>();

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpProductosObtenerPorCategoriaId", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value = categoriaId;

                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        productos.Add(new Producto
                        {
                            ProductID = dr["ProductID"] != DBNull.Value
                                ? Convert.ToInt32(dr["ProductID"])
                                : 0,

                            ProductName = dr["ProductName"] != DBNull.Value
                                ? dr["ProductName"].ToString()
                                : null,

                            QuantityPerUnit = dr["QuantityPerUnit"] != DBNull.Value
                                ? dr["QuantityPerUnit"].ToString()
                                : null,

                            UnitPrice = dr["UnitPrice"] != DBNull.Value
                                ? Convert.ToDecimal(dr["UnitPrice"])
                                : (decimal?)null,

                            UnitsInStock = dr["UnitsInStock"] != DBNull.Value
                                ? Convert.ToInt16(dr["UnitsInStock"])
                                : (short?)null,

                            UnitsOnOrder = dr["UnitsOnOrder"] != DBNull.Value
                                ? Convert.ToInt16(dr["UnitsOnOrder"])
                                : (short?)null,

                            ReorderLevel = dr["ReorderLevel"] != DBNull.Value
                                ? Convert.ToInt16(dr["ReorderLevel"])
                                : (short?)null,

                            Discontinued = dr["Discontinued"] != DBNull.Value
                                ? Convert.ToBoolean(dr["Discontinued"])
                                : false,

                            Proveedor = new Proveedor
                            {
                                CompanyName = dr["CompanyName"] != DBNull.Value
                                    ? dr["CompanyName"].ToString()
                                    : null
                            }
                        });
                    }
                }
            }

            return productos;
        }
        public List<CategoriasConProductosDto> ObtenerCategoriasConProductosRpt()
        {
            var categoriasConProductos = new List<CategoriasConProductosDto>();

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(
                "SELECT * FROM VwCategoriasConProductos ORDER BY CategoryName, ProductName",
                conn))
            {
                cmd.CommandType = CommandType.Text;

                conn.Open();

                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        categoriasConProductos.Add(new CategoriasConProductosDto
                        {
                            CategoryName = dr["CategoryName"] != DBNull.Value
                                ? dr["CategoryName"].ToString()
                                : null,

                            CompanyName = dr["CompanyName"] != DBNull.Value
                                ? dr["CompanyName"].ToString()
                                : null,

                            ProductID = dr["ProductID"] != DBNull.Value
                                ? Convert.ToInt32(dr["ProductID"])
                                : (int?)null,

                            ProductName = dr["ProductName"] != DBNull.Value
                                ? dr["ProductName"].ToString()
                                : null,

                            QuantityPerUnit = dr["QuantityPerUnit"] != DBNull.Value
                                ? dr["QuantityPerUnit"].ToString()
                                : null,

                            UnitPrice = dr["UnitPrice"] != DBNull.Value
                                ? Convert.ToDecimal(dr["UnitPrice"])
                                : (decimal?)null,

                            UnitsInStock = dr["UnitsInStock"] != DBNull.Value
                                ? Convert.ToInt16(dr["UnitsInStock"])
                                : (short?)null,

                            UnitsOnOrder = dr["UnitsOnOrder"] != DBNull.Value
                                ? Convert.ToInt16(dr["UnitsOnOrder"])
                                : (short?)null,

                            ReorderLevel = dr["ReorderLevel"] != DBNull.Value
                                ? Convert.ToInt16(dr["ReorderLevel"])
                                : (short?)null,

                            Discontinued = dr["Discontinued"] != DBNull.Value
                                ? Convert.ToBoolean(dr["Discontinued"])
                                : false
                        });
                    }
                }
            }

            return categoriasConProductos;
        }
    }
}
