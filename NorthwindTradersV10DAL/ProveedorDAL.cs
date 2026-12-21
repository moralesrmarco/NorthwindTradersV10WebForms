using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class ProveedorDAL : IProveedorDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ProveedorDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public ProveedorPaginadoDto ObtenerProveedoresPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProveedoresBuscarDto filtro)
        {
            ProveedorPaginadoDto resultado = new ProveedorPaginadoDto();

            using (SqlConnection cn = _connectionFactory.CreateConnection())
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SpProveedoresBuscarConPaginacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@PageIndex", SqlDbType.Int).Value = pageIndex;
                    cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

                    cmd.Parameters.Add("@IdIni", SqlDbType.Int).Value =
                        (object)filtro.IdIni ?? DBNull.Value;

                    cmd.Parameters.Add("@IdFin", SqlDbType.Int).Value =
                        (object)filtro.IdFin ?? DBNull.Value;

                    cmd.Parameters.Add("@Compañia", SqlDbType.NVarChar, 40).Value =
                        (object)filtro.CompanyName ?? DBNull.Value;

                    cmd.Parameters.Add("@Contacto", SqlDbType.NVarChar, 30).Value =
                        (object)filtro.ContactName ?? DBNull.Value;

                    cmd.Parameters.Add("@Domicilio", SqlDbType.NVarChar, 60).Value =
                        (object)filtro.Address ?? DBNull.Value;

                    cmd.Parameters.Add("@Ciudad", SqlDbType.NVarChar, 15).Value =
                        (object)filtro.City ?? DBNull.Value;

                    cmd.Parameters.Add("@Region", SqlDbType.NVarChar, 15).Value =
                        (object)filtro.Region ?? DBNull.Value;

                    cmd.Parameters.Add("@CodigoP", SqlDbType.NVarChar, 10).Value =
                        (object)filtro.PostalCode ?? DBNull.Value;

                    cmd.Parameters.Add("@Pais", SqlDbType.NVarChar, 15).Value =
                        (object)filtro.Country ?? DBNull.Value;

                    cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 24).Value =
                        (object)filtro.Phone ?? DBNull.Value;

                    cmd.Parameters.Add("@Fax", SqlDbType.NVarChar, 24).Value =
                        (object)filtro.Fax ?? DBNull.Value;

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            resultado.TotalRegistros =
                                Convert.ToInt32(reader["TotalRegistros"]);

                            resultado.PageIndex =
                                Convert.ToInt32(reader["PageIndex"]);
                        }

                        if (reader.NextResult())
                        {
                            while (reader.Read())
                            {
                                resultado.Proveedores.Add(new Proveedor
                                {
                                    SupplierID = Convert.ToInt32(reader["SupplierID"]),
                                    CompanyName = reader["CompanyName"].ToString(),
                                    Country = reader["Country"].ToString()
                                });
                            }
                        }
                    }
                }
            }

            return resultado;
        }
        public Proveedor ObtenerProveedorPorId(int id)
        {
            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProveedorObtenerPorId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapearProveedor(reader);
                    }
                }
            }

            return null;
        }
        private Proveedor MapearProveedor(SqlDataReader reader)
        {
            return new Proveedor
            {
                SupplierID = reader.GetInt32(reader.GetOrdinal("SupplierID")),

                CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName"))
                    ? null : reader["CompanyName"].ToString(),

                ContactName = reader.IsDBNull(reader.GetOrdinal("ContactName"))
                    ? null : reader["ContactName"].ToString(),

                ContactTitle = reader.IsDBNull(reader.GetOrdinal("ContactTitle"))
                    ? null : reader["ContactTitle"].ToString(),

                Address = reader.IsDBNull(reader.GetOrdinal("Address"))
                    ? null : reader["Address"].ToString(),

                City = reader.IsDBNull(reader.GetOrdinal("City"))
                    ? null : reader["City"].ToString(),

                Region = reader.IsDBNull(reader.GetOrdinal("Region"))
                    ? null : reader["Region"].ToString(),

                PostalCode = reader.IsDBNull(reader.GetOrdinal("PostalCode"))
                    ? null : reader["PostalCode"].ToString(),

                Country = reader.IsDBNull(reader.GetOrdinal("Country"))
                    ? null : reader["Country"].ToString(),

                Phone = reader.IsDBNull(reader.GetOrdinal("Phone"))
                    ? null : reader["Phone"].ToString(),

                Fax = reader.IsDBNull(reader.GetOrdinal("Fax"))
                    ? null : reader["Fax"].ToString(),

                RowVersion = reader.IsDBNull(reader.GetOrdinal("RowVersion"))
                    ? null : (byte[])reader["RowVersion"]
            };
        }
        public int Eliminar(Proveedor proveedor)
        {
            int numRegs = 0;

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProveedorEliminar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SupplierID", SqlDbType.Int).Value =
                    proveedor.SupplierID;

                cmd.Parameters.Add("@RowVersion", SqlDbType.Timestamp).Value =
                    (object)proveedor.RowVersion ?? DBNull.Value;

                SqlParameter returnParameter =
                    cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);

                returnParameter.Direction = ParameterDirection.ReturnValue;

                con.Open();

                cmd.ExecuteNonQuery();

                numRegs = Convert.ToInt32(returnParameter.Value);
            }

            return numRegs;
        }

        public int Insertar(Proveedor proveedor)
        {
            int numRegs = 0;

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProveedorInsertar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value =
                    proveedor.SupplierID;

                cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 40).Value =
                    proveedor.CompanyName;

                cmd.Parameters.Add("@ContactName", SqlDbType.NVarChar, 30).Value =
                    proveedor.ContactName;

                cmd.Parameters.Add("@ContactTitle", SqlDbType.NVarChar, 30).Value =
                    proveedor.ContactTitle;

                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 60).Value =
                    proveedor.Address;

                cmd.Parameters.Add("@City", SqlDbType.NVarChar, 15).Value =
                    proveedor.City;

                cmd.Parameters.Add("@Region", SqlDbType.NVarChar, 15).Value =
                    string.IsNullOrWhiteSpace(proveedor.Region)
                        ? (object)DBNull.Value
                        : proveedor.Region;

                cmd.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value =
                    string.IsNullOrWhiteSpace(proveedor.PostalCode)
                        ? (object)DBNull.Value
                        : proveedor.PostalCode;

                cmd.Parameters.Add("@Country", SqlDbType.NVarChar, 15).Value =
                    proveedor.Country;

                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 24).Value =
                    proveedor.Phone;

                cmd.Parameters.Add("@Fax", SqlDbType.NVarChar, 24).Value =
                    string.IsNullOrWhiteSpace(proveedor.Fax)
                        ? (object)DBNull.Value
                        : proveedor.Fax;

                con.Open();

                numRegs = cmd.ExecuteNonQuery();
            }

            return numRegs;
        }

        public int Actualizar(Proveedor proveedor)
        {
            int numRegs = 0;

            using (SqlConnection con = _connectionFactory.CreateConnection())
            using (SqlCommand cmd = new SqlCommand("SpProveedorActualizar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@SupplierId", SqlDbType.Int).Value =
                    proveedor.SupplierID;

                cmd.Parameters.Add("@CompanyName", SqlDbType.NVarChar, 40).Value =
                    proveedor.CompanyName;

                cmd.Parameters.Add("@ContactName", SqlDbType.NVarChar, 30).Value =
                    proveedor.ContactName;

                cmd.Parameters.Add("@ContactTitle", SqlDbType.NVarChar, 30).Value =
                    proveedor.ContactTitle;

                cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 60).Value =
                    proveedor.Address;

                cmd.Parameters.Add("@City", SqlDbType.NVarChar, 15).Value =
                    proveedor.City;

                cmd.Parameters.Add("@Region", SqlDbType.NVarChar, 15).Value =
                    string.IsNullOrWhiteSpace(proveedor.Region)
                        ? (object)DBNull.Value
                        : proveedor.Region;

                cmd.Parameters.Add("@PostalCode", SqlDbType.NVarChar, 10).Value =
                    string.IsNullOrWhiteSpace(proveedor.PostalCode)
                        ? (object)DBNull.Value
                        : proveedor.PostalCode;

                cmd.Parameters.Add("@Country", SqlDbType.NVarChar, 15).Value =
                    proveedor.Country;

                cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 24).Value =
                    proveedor.Phone;

                cmd.Parameters.Add("@Fax", SqlDbType.NVarChar, 24).Value =
                    string.IsNullOrWhiteSpace(proveedor.Fax)
                        ? (object)DBNull.Value
                        : proveedor.Fax;

                cmd.Parameters.Add("@RowVersion", SqlDbType.Binary, 8).Value =
                    (object)proveedor.RowVersion ?? DBNull.Value;

                SqlParameter returnParameter =
                    cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);

                returnParameter.Direction = ParameterDirection.ReturnValue;

                con.Open();

                cmd.ExecuteNonQuery();

                numRegs = Convert.ToInt32(returnParameter.Value);
            }

            return numRegs;
        }
        public List<Proveedor> ObtenerProveedoresRpt()
        {
            var proveedores = new List<Proveedor>();

            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpProveedorObtener", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@top100", SqlDbType.Bit).Value = true;

                con.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var proveedor = new Proveedor
                        {
                            SupplierID = Convert.ToInt32(reader["SupplierID"]),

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
                                : string.Empty
                        };

                        proveedores.Add(proveedor);
                    }
                }
            }

            return proveedores;
        }
    }
}
