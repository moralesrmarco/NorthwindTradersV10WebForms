using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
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
        public Producto ObtenerProductoPorId(int id)
        {
            Producto producto = null;

            using (SqlConnection cn = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProductoObtenerPorId", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value = id;

                cn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        producto = new Producto
                        {
                            ProductID = reader["ProductID"] != DBNull.Value
                                ? Convert.ToInt32(reader["ProductID"])
                                : 0,

                            ProductName = reader["ProductName"] != DBNull.Value
                                ? reader["ProductName"].ToString()
                                : null,

                            QuantityPerUnit = reader["QuantityPerUnit"] != DBNull.Value
                                ? reader["QuantityPerUnit"].ToString()
                                : null,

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

                            RowVersion = reader["RowVersion"] != DBNull.Value
                                ? (byte[])reader["RowVersion"]
                                : null,

                            Proveedor = new Proveedor
                            {
                                SupplierID = reader["SupplierID"] != DBNull.Value
                                    ? Convert.ToInt32(reader["SupplierID"])
                                    : 0,

                                CompanyName = reader["CompanyName"] != DBNull.Value
                                    ? reader["CompanyName"].ToString()
                                    : null
                            },

                            Categoria = new Categoria
                            {
                                CategoryID = reader["CategoryID"] != DBNull.Value
                                    ? Convert.ToInt32(reader["CategoryID"])
                                    : 0,

                                CategoryName = reader["CategoryName"] != DBNull.Value
                                    ? reader["CategoryName"].ToString()
                                    : null
                            }
                        };
                    }
                }
            }

            return producto;
        }
        public int Eliminar(Producto producto)
        {
            int numRegs = 0;

            using (SqlConnection cn = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProductoEliminar", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value =
                    producto.ProductID;

                cmd.Parameters.Add("@RowVersion", SqlDbType.Timestamp).Value =
                    (object)producto.RowVersion ?? DBNull.Value;

                SqlParameter returnParameter =
                    cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);

                returnParameter.Direction = ParameterDirection.ReturnValue;

                cn.Open();

                cmd.ExecuteNonQuery();

                numRegs = Convert.ToInt32(returnParameter.Value);
            }

            return numRegs;
        }
        public int Insertar(Producto producto)
        {
            int numRegs = 0;

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProductoInsertar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Direction =
                    ParameterDirection.Output;

                cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 40).Value =
                    (object)producto.ProductName ?? DBNull.Value;

                cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value =
                    (object)producto.Proveedor?.SupplierID ?? DBNull.Value;

                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value =
                    (object)producto.Categoria?.CategoryID ?? DBNull.Value;

                cmd.Parameters.Add("@QuantityPerUnit", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(producto.QuantityPerUnit)
                        ? (object)DBNull.Value
                        : producto.QuantityPerUnit;

                cmd.Parameters.Add("@UnitPrice", SqlDbType.Money).Value =
                    (object)producto.UnitPrice ?? DBNull.Value;

                cmd.Parameters.Add("@UnitsInStock", SqlDbType.SmallInt).Value =
                    (object)producto.UnitsInStock ?? DBNull.Value;

                cmd.Parameters.Add("@UnitsOnOrder", SqlDbType.SmallInt).Value =
                    (object)producto.UnitsOnOrder ?? DBNull.Value;

                cmd.Parameters.Add("@ReorderLevel", SqlDbType.SmallInt).Value =
                    (object)producto.ReorderLevel ?? DBNull.Value;

                cmd.Parameters.Add("@Discontinued", SqlDbType.Bit).Value =
                    producto.Discontinued;

                con.Open();

                numRegs = cmd.ExecuteNonQuery();
            }

            return numRegs;
        }
        public int Actualizar(Producto producto)
        {
            int numRegs = 0;

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProductoActualizar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@ProductID", SqlDbType.Int).Value =
                    producto.ProductID;

                cmd.Parameters.Add("@ProductName", SqlDbType.NVarChar, 40).Value =
                    (object)producto.ProductName ?? DBNull.Value;

                cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value =
                    (object)producto.Proveedor?.SupplierID ?? DBNull.Value;

                cmd.Parameters.Add("@CategoryID", SqlDbType.Int).Value =
                    (object)producto.Categoria?.CategoryID ?? DBNull.Value;

                cmd.Parameters.Add("@QuantityPerUnit", SqlDbType.NVarChar, 20).Value =
                    string.IsNullOrWhiteSpace(producto.QuantityPerUnit)
                        ? (object)DBNull.Value
                        : producto.QuantityPerUnit;

                cmd.Parameters.Add("@UnitPrice", SqlDbType.Money).Value =
                    (object)producto.UnitPrice ?? DBNull.Value;

                cmd.Parameters.Add("@UnitsInStock", SqlDbType.SmallInt).Value =
                    (object)producto.UnitsInStock ?? DBNull.Value;

                cmd.Parameters.Add("@UnitsOnOrder", SqlDbType.SmallInt).Value =
                    (object)producto.UnitsOnOrder ?? DBNull.Value;

                cmd.Parameters.Add("@ReorderLevel", SqlDbType.SmallInt).Value =
                    (object)producto.ReorderLevel ?? DBNull.Value;

                cmd.Parameters.Add("@Discontinued", SqlDbType.Bit).Value =
                    producto.Discontinued;

                cmd.Parameters.Add("@RowVersion", SqlDbType.Binary, 8).Value =
                    (object)producto.RowVersion ?? DBNull.Value;

                SqlParameter returnParameter =
                    cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);

                returnParameter.Direction = ParameterDirection.ReturnValue;

                con.Open();

                cmd.ExecuteNonQuery();

                numRegs = Convert.ToInt32(returnParameter.Value);
            }

            return numRegs;
        }
        public List<ProductoDto> ObtenerProductosRpt(ProductosBuscarDto criterios)
        {
            var productos = new List<ProductoDto>();

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProductoBuscarV4", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@IdIni", SqlDbType.Int).Value =
                    (object)criterios.IdIni ?? 0;

                cmd.Parameters.Add("@IdFin", SqlDbType.Int).Value =
                    (object)criterios.IdFin ?? 0;

                cmd.Parameters.Add("@Producto", SqlDbType.VarChar, 40).Value =
                    criterios.Producto ?? string.Empty;

                cmd.Parameters.Add("@Categoria", SqlDbType.Int).Value =
                    (object)criterios.Categoria ?? 0;

                cmd.Parameters.Add("@Proveedor", SqlDbType.Int).Value =
                    (object)criterios.Proveedor ?? 0;

                cmd.Parameters.Add("@OrdenadoPor", SqlDbType.VarChar, 255).Value =
                    criterios.OrdenadoPor ?? "ProductName";

                cmd.Parameters.Add("@AscDesc", SqlDbType.VarChar, 4).Value =
                    criterios.AscDesc ?? "ASC";

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var producto = new ProductoDto
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),

                            ProductName = reader["ProductName"] != DBNull.Value
                                ? reader["ProductName"].ToString()
                                : null,

                            QuantityPerUnit = reader["QuantityPerUnit"] != DBNull.Value
                                ? reader["QuantityPerUnit"].ToString()
                                : null,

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

                            CategoryID = reader["CategoryID"] != DBNull.Value
                                ? Convert.ToInt32(reader["CategoryID"])
                                : 0,

                            CategoryName = reader["CategoryName"] != DBNull.Value
                                ? reader["CategoryName"].ToString()
                                : null,

                            Description = reader["Description"] != DBNull.Value
                                ? reader["Description"].ToString()
                                : null,

                            SupplierID = reader["SupplierID"] != DBNull.Value
                                ? Convert.ToInt32(reader["SupplierID"])
                                : 0,

                            CompanyName = reader["CompanyName"] != DBNull.Value
                                ? reader["CompanyName"].ToString()
                                : null
                        };

                        productos.Add(producto);
                    }
                }
            }

            return productos;
        }
        public DataTable ObtenerProductosPorEncimaDelPrecioPromedio()
        {
            var dt = new DataTable();

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM VwProductosPorEncimaDelPrecioPromedio", con))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }

            return dt;
        }
    }
}
