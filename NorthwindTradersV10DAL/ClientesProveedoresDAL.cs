using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class ClientesProveedoresDAL : IClientesProveedoresDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public ClientesProveedoresDAL(
            IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPaginados(
            string tipo,
            int pageIndex,
            int pageSize)
        {
            ClientesProveedoresPaginadoDto resultado =
                new ClientesProveedoresPaginadoDto
                {
                    PageIndex = pageIndex,
                    PageSize = pageSize
                };

            using (var connection = _connectionFactory.CreateConnection())
            using (var command = new SqlCommand(
                "SpClientesProveedoresPaginadosV10",
                (SqlConnection)connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@Tipo", SqlDbType.VarChar, 50)
                    .Value = tipo;

                command.Parameters.Add("@PageIndex", SqlDbType.Int)
                    .Value = pageIndex;

                command.Parameters.Add("@RowsPerPage", SqlDbType.Int)
                    .Value = pageSize;

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);

                    // Primer conjunto: totales.
                    if (ds.Tables.Count > 0 &&
                        ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables[0].Rows[0];

                        resultado.TotalClientes =
                            row.Field<int>("TotalClientes");

                        resultado.TotalProveedores =
                            row.Field<int>("TotalProveedores");

                        resultado.TotalRegistros =
                            row.Field<int>("TotalRegistros");

                        resultado.PageIndex =
                            row.Field<int>("PageIndex");
                    }

                    // Segundo conjunto: registros paginados.
                    if (ds.Tables.Count > 1)
                    {
                        foreach (DataRow row in ds.Tables[1].Rows)
                        {
                            resultado.ClientesProveedores.Add(
                                new ClienteProveedorDto
                                {
                                    CompanyName =
                                        row["CompanyName"] as string ?? string.Empty,

                                    Contact =
                                        row["Contact"] as string ?? string.Empty,

                                    Relation =
                                        row["Relation"] as string ?? string.Empty,

                                    Address =
                                        row["Address"] as string ?? string.Empty,

                                    City =
                                        row["City"] as string ?? string.Empty,

                                    Region =
                                        row["Region"] as string ?? string.Empty,

                                    PostalCode =
                                        row["PostalCode"] as string ?? string.Empty,

                                    Country =
                                        row["Country"] as string ?? string.Empty,

                                    Phone =
                                        row["Phone"] as string ?? string.Empty,

                                    Fax =
                                        row["Fax"] as string ?? string.Empty
                                });
                        }
                    }
                }
            }

            return resultado;
        }
        public List<ComboItemDto> ObtenerCiudadesPaisesCbo()
        {
            var lista = new List<ComboItemDto>();

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(
                "SpClientesProveedoresCiudadPaisVwCliProvCbo",
                connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string ciudadPais = reader["CiudadPais"].ToString();

                        lista.Add(new ComboItemDto
                        {
                            Value = ciudadPais,
                            Text = ciudadPais
                        });
                    }
                }
            }

            return lista;
        }
        public ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPorCiudadPaginados(
            string tipo,
            string ciudadPais,
            int pageIndex,
            int pageSize)
        {
            var resultado = new ClientesProveedoresPaginadoDto
            {
                PageIndex = pageIndex,
                PageSize = pageSize,
                ClientesProveedores = new List<ClienteProveedorDto>()
            };

            using (SqlConnection connection = _connectionFactory.CreateConnection())
            using (SqlCommand command = new SqlCommand(
                "SpClientesProveedoresPorCiudadPaginadosV10",
                connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@Tipo", SqlDbType.VarChar, 50).Value = tipo;
                command.Parameters.Add("@CiudadPais", SqlDbType.VarChar, 35).Value = ciudadPais;
                command.Parameters.Add("@PageIndex", SqlDbType.Int).Value = pageIndex;
                command.Parameters.Add("@RowsPerPage", SqlDbType.Int).Value = pageSize;

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    var dataSet = new DataSet();

                    adapter.Fill(dataSet);

                    // Primer conjunto: totales.
                    if (dataSet.Tables.Count > 0 &&
                        dataSet.Tables[0].Rows.Count > 0)
                    {
                        DataRow filaTotales = dataSet.Tables[0].Rows[0];

                        resultado.TotalClientes =
                            Convert.ToInt32(filaTotales["TotalClientes"]);

                        resultado.TotalProveedores =
                            Convert.ToInt32(filaTotales["TotalProveedores"]);

                        resultado.TotalRegistros =
                            Convert.ToInt32(filaTotales["TotalRegistros"]);
                    }

                    // Segundo conjunto: registros paginados.
                    if (dataSet.Tables.Count > 1)
                    {
                        foreach (DataRow fila in dataSet.Tables[1].Rows)
                        {
                            resultado.ClientesProveedores.Add(
                                new ClienteProveedorDto
                                {
                                    CompanyName = fila["CompanyName"].ToString(),
                                    Contact = fila["Contact"].ToString(),
                                    Relation = fila["Relation"].ToString(),
                                    Address = fila["Address"].ToString(),
                                    City = fila["City"].ToString(),
                                    Region = fila["Region"].ToString(),
                                    PostalCode = fila["PostalCode"].ToString(),
                                    Country = fila["Country"].ToString(),
                                    Phone = fila["Phone"].ToString(),
                                    Fax = fila["Fax"].ToString()
                                });
                        }
                    }
                }
            }

            return resultado;
        }
        public List<ComboItemDto> ObtenerPaisesCbo()
        {
            var paises = new List<ComboItemDto>();

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(
                "SpClientesProveedoresPaisVwCliProvCbo", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        string pais = rdr["Pais"]?.ToString() ?? string.Empty;

                        paises.Add(new ComboItemDto
                        {
                            Text = pais,
                            Value = pais
                        });
                    }
                }
            }

            return paises;
        }
        public ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPorPaisPaginados(
            string tipo,
            string pais,
            int pageIndex,
            int pageSize)
        {
            var resultado = new ClientesProveedoresPaginadoDto
            {
                TotalRegistros = 0,
                TotalClientes = 0,
                TotalProveedores = 0,
                PageIndex = pageIndex,
                PageSize = pageSize,
                ClientesProveedores = new List<ClienteProveedorDto>()
            };

            using (var conn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(
                "SpClientesProveedoresPorPaisPaginadosV10", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Tipo", tipo);
                cmd.Parameters.AddWithValue("@Pais", pais);
                cmd.Parameters.AddWithValue("@PageIndex", pageIndex);
                cmd.Parameters.AddWithValue("@RowsPerPage", pageSize);

                using (var dap = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    dap.Fill(ds);

                    if (ds.Tables.Count > 0 &&
                        ds.Tables[0].Rows.Count > 0)
                    {
                        DataRow row = ds.Tables[0].Rows[0];

                        resultado.TotalClientes =
                            row["TotalClientes"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(row["TotalClientes"]);

                        resultado.TotalProveedores =
                            row["TotalProveedores"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(row["TotalProveedores"]);

                        resultado.TotalRegistros =
                            row["TotalRegistros"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(row["TotalRegistros"]);
                    }

                    if (ds.Tables.Count > 1)
                    {
                        foreach (DataRow row in ds.Tables[1].Rows)
                        {
                            resultado.ClientesProveedores.Add(
                                new ClienteProveedorDto
                                {
                                    CompanyName = row["CompanyName"]?.ToString()
                                        ?? string.Empty,

                                    Contact = row["Contact"]?.ToString()
                                        ?? string.Empty,

                                    Relation = row["Relation"]?.ToString()
                                        ?? string.Empty,

                                    Address = row["Address"]?.ToString()
                                        ?? string.Empty,

                                    City = row["City"]?.ToString()
                                        ?? string.Empty,

                                    Region = row["Region"] as string,

                                    PostalCode = row["PostalCode"] as string,

                                    Country = row["Country"]?.ToString()
                                        ?? string.Empty,

                                    Phone = row["Phone"] as string,

                                    Fax = row["Fax"] as string
                                });
                        }
                    }
                }
            }

            return resultado;
        }
        public List<ClienteProveedorDto> ObtenerClientesProveedoresRpt(string tipo)
        {
            List<ClienteProveedorDto> clientesProveedores = new List<ClienteProveedorDto>();

            using (SqlConnection conn = _connectionFactory.CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SpClientesProveedores", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Tipo", tipo);

                    conn.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            ClienteProveedorDto clienteProveedor = new ClienteProveedorDto
                            {
                                CompanyName = rdr.IsDBNull(rdr.GetOrdinal("CompanyName"))
                                    ? string.Empty : rdr["CompanyName"].ToString(),

                                Contact = rdr.IsDBNull(rdr.GetOrdinal("Contact"))
                                    ? string.Empty : rdr["Contact"].ToString(),

                                Relation = rdr.IsDBNull(rdr.GetOrdinal("Relation"))
                                    ? string.Empty : rdr["Relation"].ToString(),

                                Address = rdr.IsDBNull(rdr.GetOrdinal("Address"))
                                    ? string.Empty : rdr["Address"].ToString(),

                                City = rdr.IsDBNull(rdr.GetOrdinal("City"))
                                    ? string.Empty : rdr["City"].ToString(),

                                Region = rdr.IsDBNull(rdr.GetOrdinal("Region"))
                                    ? string.Empty : rdr["Region"].ToString(),

                                PostalCode = rdr.IsDBNull(rdr.GetOrdinal("PostalCode"))
                                    ? string.Empty : rdr["PostalCode"].ToString(),

                                Country = rdr.IsDBNull(rdr.GetOrdinal("Country"))
                                    ? string.Empty : rdr["Country"].ToString(),

                                Phone = rdr.IsDBNull(rdr.GetOrdinal("Phone"))
                                    ? string.Empty : rdr["Phone"].ToString(),

                                Fax = rdr.IsDBNull(rdr.GetOrdinal("Fax"))
                                    ? string.Empty : rdr["Fax"].ToString()
                            };

                            clientesProveedores.Add(clienteProveedor);
                        }
                    }
                }
            }

            return clientesProveedores;
        }
        public List<ClienteProveedorDto> ObtenerClientesProveedoresPorCiudadRpt(
            string tipo,
            string ciudadPais)
        {
            List<ClienteProveedorDto> clientesProveedores =
                new List<ClienteProveedorDto>();

            using (SqlConnection conn = _connectionFactory.CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SpClientesProveedoresPorCiudad", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Tipo", tipo);

                    cmd.Parameters.Add(
                        "@CiudadPais",
                        SqlDbType.VarChar,
                        35).Value = (object)ciudadPais ?? DBNull.Value;

                    conn.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            ClienteProveedorDto clienteProveedor =
                                new ClienteProveedorDto
                                {
                                    CompanyName = rdr.IsDBNull(
                                        rdr.GetOrdinal("CompanyName"))
                                        ? string.Empty
                                        : rdr["CompanyName"].ToString(),

                                    Contact = rdr.IsDBNull(
                                        rdr.GetOrdinal("Contact"))
                                        ? string.Empty
                                        : rdr["Contact"].ToString(),

                                    Relation = rdr.IsDBNull(
                                        rdr.GetOrdinal("Relation"))
                                        ? string.Empty
                                        : rdr["Relation"].ToString(),

                                    Address = rdr.IsDBNull(
                                        rdr.GetOrdinal("Address"))
                                        ? string.Empty
                                        : rdr["Address"].ToString(),

                                    City = rdr.IsDBNull(
                                        rdr.GetOrdinal("City"))
                                        ? string.Empty
                                        : rdr["City"].ToString(),

                                    Region = rdr.IsDBNull(
                                        rdr.GetOrdinal("Region"))
                                        ? string.Empty
                                        : rdr["Region"].ToString(),

                                    PostalCode = rdr.IsDBNull(
                                        rdr.GetOrdinal("PostalCode"))
                                        ? string.Empty
                                        : rdr["PostalCode"].ToString(),

                                    Country = rdr.IsDBNull(
                                        rdr.GetOrdinal("Country"))
                                        ? string.Empty
                                        : rdr["Country"].ToString(),

                                    Phone = rdr.IsDBNull(
                                        rdr.GetOrdinal("Phone"))
                                        ? string.Empty
                                        : rdr["Phone"].ToString(),

                                    Fax = rdr.IsDBNull(
                                        rdr.GetOrdinal("Fax"))
                                        ? string.Empty
                                        : rdr["Fax"].ToString()
                                };

                            clientesProveedores.Add(clienteProveedor);
                        }
                    }
                }
            }

            return clientesProveedores;
        }

        public List<ClienteProveedorDto> ObtenerClientesProveedoresPorPaisRpt(
            string tipo,
            string pais)
        {
            List<ClienteProveedorDto> clientesProveedores =
                new List<ClienteProveedorDto>();

            using (SqlConnection conn = _connectionFactory.CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand(
                    "SpClientesProveedoresPorPais", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Tipo", tipo);

                    cmd.Parameters.Add(
                        "@Pais",
                        SqlDbType.VarChar,
                        35).Value = (object)pais ?? DBNull.Value;

                    conn.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            ClienteProveedorDto clienteProveedor =
                                new ClienteProveedorDto
                                {
                                    CompanyName = rdr.IsDBNull(rdr.GetOrdinal("CompanyName"))
                                        ? string.Empty : rdr["CompanyName"].ToString(),

                                    Contact = rdr.IsDBNull(rdr.GetOrdinal("Contact"))
                                        ? string.Empty : rdr["Contact"].ToString(),

                                    Relation = rdr.IsDBNull(rdr.GetOrdinal("Relation"))
                                        ? string.Empty : rdr["Relation"].ToString(),

                                    Address = rdr.IsDBNull(rdr.GetOrdinal("Address"))
                                        ? string.Empty : rdr["Address"].ToString(),

                                    City = rdr.IsDBNull(rdr.GetOrdinal("City"))
                                        ? string.Empty : rdr["City"].ToString(),

                                    Region = rdr.IsDBNull(rdr.GetOrdinal("Region"))
                                        ? string.Empty : rdr["Region"].ToString(),

                                    PostalCode = rdr.IsDBNull(rdr.GetOrdinal("PostalCode"))
                                        ? string.Empty : rdr["PostalCode"].ToString(),

                                    Country = rdr.IsDBNull(rdr.GetOrdinal("Country"))
                                        ? string.Empty : rdr["Country"].ToString(),

                                    Phone = rdr.IsDBNull(rdr.GetOrdinal("Phone"))
                                        ? string.Empty : rdr["Phone"].ToString(),

                                    Fax = rdr.IsDBNull(rdr.GetOrdinal("Fax"))
                                        ? string.Empty : rdr["Fax"].ToString()
                                };

                            clientesProveedores.Add(clienteProveedor);
                        }
                    }
                }
            }

            return clientesProveedores;
        }

    }
}
