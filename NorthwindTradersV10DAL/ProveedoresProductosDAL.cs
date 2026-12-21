using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class ProveedoresProductosDAL : IProveedoresProductosDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ProveedoresProductosDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<ProductosPorProveedorDto> ObtenerProductosPorProveedorId(int supplierID)
        {
            var productosPorProveedor = new List<ProductosPorProveedorDto>();

            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpProductosObtenerPorProveedorId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value = supplierID;

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var producto = new ProductosPorProveedorDto
                        {
                            ProductID = reader["ProductID"] != DBNull.Value
                                ? Convert.ToInt32(reader["ProductID"])
                                : (int?)null,

                            ProductName = reader["ProductName"] != DBNull.Value
                                ? reader["ProductName"].ToString()
                                : string.Empty,

                            QuantityPerUnit = reader["QuantityPerUnit"] != DBNull.Value
                                ? reader["QuantityPerUnit"].ToString()
                                : string.Empty,

                            UnitPrice = reader["UnitPrice"] != DBNull.Value
                                ? Convert.ToDecimal(reader["UnitPrice"])
                                : (decimal?)null,

                            UnitsInStock = reader["UnitsInStock"] != DBNull.Value
                                ? Convert.ToInt16(reader["UnitsInStock"])
                                : (short?)null,

                            UnitsOnOrder = reader["UnitsOnOrder"] != DBNull.Value
                                ? Convert.ToInt16(reader["UnitsOnOrder"])
                                : (short?)null,

                            ReorderLevel = reader["ReorderLevel"] != DBNull.Value
                                ? Convert.ToInt16(reader["ReorderLevel"])
                                : (short?)null,

                            Discontinued = reader["Discontinued"] != DBNull.Value
                                && Convert.ToBoolean(reader["Discontinued"]),

                            CategoryName = reader["CategoryName"] != DBNull.Value
                                ? reader["CategoryName"].ToString()
                                : string.Empty
                        };

                        productosPorProveedor.Add(producto);
                    }
                }
            }

            return productosPorProveedor;
        }

    }
}
