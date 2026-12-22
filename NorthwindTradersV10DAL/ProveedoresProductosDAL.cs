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
        public List<ProductosPorProveedorDto> ObtenerProductosPorProveedorRpt()
        {
            var productosPorProveedor = new List<ProductosPorProveedorDto>();

            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpProductosPorProveedorObtener", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var productoPorProveedor = new ProductosPorProveedorDto
                        {
                            ProductID = reader["ProductID"] != DBNull.Value
                                ? Convert.ToInt32(reader["ProductID"])
                                : (int?)null,

                            ProductName = reader["ProductName"] != DBNull.Value
                                ? reader["ProductName"].ToString()
                                : "Sin producto",

                            CompanyName = reader["CompanyName"] != DBNull.Value
                                ? reader["CompanyName"].ToString()
                                : string.Empty,

                            QuantityPerUnit = reader["QuantityPerUnit"] != DBNull.Value
                                ? reader["QuantityPerUnit"].ToString()
                                : string.Empty,

                            UnitPrice = reader["UnitPrice"] != DBNull.Value
                                ? (decimal?)Convert.ToDecimal(reader["UnitPrice"])
                                : null,

                            UnitsInStock = reader["UnitsInStock"] != DBNull.Value
                                ? (short?)Convert.ToInt16(reader["UnitsInStock"])
                                : null,

                            UnitsOnOrder = reader["UnitsOnOrder"] != DBNull.Value
                                ? (short?)Convert.ToInt16(reader["UnitsOnOrder"])
                                : null,

                            ReorderLevel = reader["ReorderLevel"] != DBNull.Value
                                ? (short?)Convert.ToInt16(reader["ReorderLevel"])
                                : null,

                            Discontinued = reader["Discontinued"] != DBNull.Value
                                && Convert.ToBoolean(reader["Discontinued"]),

                            CategoryName = reader["CategoryName"] != DBNull.Value
                                ? reader["CategoryName"].ToString()
                                : "Sin categoría"
                        };

                        productosPorProveedor.Add(productoPorProveedor);
                    }
                }
            }

            return productosPorProveedor;
        }

        public List<ProductosPorProveedorConDetProvDto> ObtenerProductosPorProveedorConDetalleDelProveedorRpt()
        {
            var productosPorProveedor =
                new List<ProductosPorProveedorConDetProvDto>();

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(
                "SpProductosPorProveedorConDetProvObtener", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var productoPorProveedor =
                            new ProductosPorProveedorConDetProvDto
                            {
                                // Suppliers
                                SupplierID = reader["SupplierID"] != DBNull.Value
                                    ? Convert.ToInt32(reader["SupplierID"])
                                    : 0,

                                CompanyName = reader["CompanyName"] != DBNull.Value
                                    ? reader["CompanyName"].ToString()
                                    : string.Empty,

                                ContactName = reader["ContactName"] != DBNull.Value
                                    ? reader["ContactName"].ToString()
                                    : string.Empty,

                                ContactTitle = reader["ContactTitle"] != DBNull.Value
                                    ? reader["ContactTitle"].ToString()
                                    : string.Empty,

                                Address = reader["Address"] != DBNull.Value
                                    ? reader["Address"].ToString()
                                    : string.Empty,

                                City = reader["City"] != DBNull.Value
                                    ? reader["City"].ToString()
                                    : string.Empty,

                                Region = reader["Region"] != DBNull.Value
                                    ? reader["Region"].ToString()
                                    : string.Empty,

                                PostalCode = reader["PostalCode"] != DBNull.Value
                                    ? reader["PostalCode"].ToString()
                                    : string.Empty,

                                Country = reader["Country"] != DBNull.Value
                                    ? reader["Country"].ToString()
                                    : string.Empty,

                                Phone = reader["Phone"] != DBNull.Value
                                    ? reader["Phone"].ToString()
                                    : string.Empty,

                                Fax = reader["Fax"] != DBNull.Value
                                    ? reader["Fax"].ToString()
                                    : string.Empty,

                                // Products
                                ProductID = reader["ProductID"] != DBNull.Value
                                    ? (int?)Convert.ToInt32(reader["ProductID"])
                                    : null,

                                ProductName = reader["ProductName"] != DBNull.Value
                                    ? reader["ProductName"].ToString()
                                    : "Sin producto",

                                QuantityPerUnit = reader["QuantityPerUnit"] != DBNull.Value
                                    ? reader["QuantityPerUnit"].ToString()
                                    : string.Empty,

                                UnitPrice = reader["UnitPrice"] != DBNull.Value
                                    ? (decimal?)Convert.ToDecimal(reader["UnitPrice"])
                                    : null,

                                UnitsInStock = reader["UnitsInStock"] != DBNull.Value
                                    ? (short?)Convert.ToInt16(reader["UnitsInStock"])
                                    : null,

                                UnitsOnOrder = reader["UnitsOnOrder"] != DBNull.Value
                                    ? (short?)Convert.ToInt16(reader["UnitsOnOrder"])
                                    : null,

                                ReorderLevel = reader["ReorderLevel"] != DBNull.Value
                                    ? (short?)Convert.ToInt16(reader["ReorderLevel"])
                                    : null,

                                Discontinued = reader["Discontinued"] != DBNull.Value
                                    && Convert.ToBoolean(reader["Discontinued"]),

                                // Categories
                                CategoryName = reader["CategoryName"] != DBNull.Value
                                    ? reader["CategoryName"].ToString()
                                    : "Sin categoría"
                            };

                        productosPorProveedor.Add(productoPorProveedor);
                    }
                }
            }

            return productosPorProveedor;
        }
    }
}
