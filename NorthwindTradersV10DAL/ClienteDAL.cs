using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL
{
    public class ClienteDAL : IClienteDAL
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ClienteDAL(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }
        public ClientePaginadoDto ObtenerClientesPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ClientesBuscarDto filtro)
        {
            ClientePaginadoDto resultado = new ClientePaginadoDto();
            using (SqlConnection cn = _connectionFactory.CreateConnection())
            {
                cn.Open();

                using (SqlCommand cmd = new SqlCommand(
                    "SpClientesBuscarConPaginacion", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@PageIndex", SqlDbType.Int).Value = pageIndex;
                    cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

                    cmd.Parameters.Add("@Id", SqlDbType.NVarChar, 5).Value =
                        (object)filtro.CustomerID ?? DBNull.Value;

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
                                resultado.Clientes.Add(new Cliente
                                {
                                    CustomerID = reader["CustomerID"].ToString(),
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
        public Cliente ObtenerClientePorId(string id)
        {
            Cliente cliente = null;
            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpClienteObtenerPorId", con))
            {
                con.Open();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        cliente = MapearCliente(reader);
                    }
                }
            }
            return cliente;
        }
        private Cliente MapearCliente(SqlDataReader reader)
        {
            var cliente = new Cliente()
            {
                CustomerID = reader.IsDBNull(reader.GetOrdinal("CustomerID")) ? null : reader["CustomerID"].ToString(),
                CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader["CompanyName"].ToString(),
                ContactName = reader.IsDBNull(reader.GetOrdinal("ContactName")) ? null : reader["ContactName"].ToString(),
                ContactTitle = reader.IsDBNull(reader.GetOrdinal("ContactTitle")) ? null : reader["ContactTitle"].ToString(),
                Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader["Address"].ToString(),
                City = reader.IsDBNull(reader.GetOrdinal("City")) ? null : reader["City"].ToString(),
                Region = reader.IsDBNull(reader.GetOrdinal("Region")) ? null : reader["Region"].ToString(),
                PostalCode = reader.IsDBNull(reader.GetOrdinal("PostalCode")) ? null : reader["PostalCode"].ToString(),
                Country = reader.IsDBNull(reader.GetOrdinal("Country")) ? null : reader["Country"].ToString(),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader["Phone"].ToString(),
                Fax = reader.IsDBNull(reader.GetOrdinal("Fax")) ? null : reader["Fax"].ToString(),
                RowVersion = reader.IsDBNull(reader.GetOrdinal("RowVersion")) ? null : (byte[])reader["RowVersion"]
            };
            return cliente;
        }
        public bool ExisteCliente(string customerID)
        {
            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpClienteExiste", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@CustomerID", customerID);

                var pExiste = new SqlParameter("@Existe", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };

                cmd.Parameters.Add(pExiste);

                con.Open();
                cmd.ExecuteNonQuery();

                return Convert.ToBoolean(pExiste.Value);
            }
        }
        public int Insertar(Cliente cliente)
        {
            int numRegs = 0;
            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpClienteInsertar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", cliente.CustomerID);
                cmd.Parameters.AddWithValue("@Compañia", cliente.CompanyName);
                cmd.Parameters.AddWithValue("@Contacto", cliente.ContactName);
                cmd.Parameters.AddWithValue("@Titulo", cliente.ContactTitle);
                cmd.Parameters.AddWithValue("@Domicilio", cliente.Address);
                cmd.Parameters.AddWithValue("@Ciudad", cliente.City);
                cmd.Parameters.AddWithValue("@Region", string.IsNullOrWhiteSpace(cliente.Region) ? (object)DBNull.Value : cliente.Region);
                cmd.Parameters.AddWithValue("@CodigoP", string.IsNullOrWhiteSpace(cliente.PostalCode) ? (object)DBNull.Value : cliente.PostalCode);
                cmd.Parameters.AddWithValue("@Pais", cliente.Country);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Phone);
                cmd.Parameters.AddWithValue("@Fax", string.IsNullOrWhiteSpace(cliente.Fax) ? (object)DBNull.Value : cliente.Fax);
                con.Open();
                numRegs = cmd.ExecuteNonQuery();
            }
            return numRegs;
        }
        public int Actualizar(Cliente cliente)
        {
            int numRegs = 0;
            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpClienteActualizar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", cliente.CustomerID);
                cmd.Parameters.AddWithValue("@Compañia", cliente.CompanyName);
                cmd.Parameters.AddWithValue("@Contacto", cliente.ContactName);
                cmd.Parameters.AddWithValue("@Titulo", cliente.ContactTitle);
                cmd.Parameters.AddWithValue("@Domicilio", cliente.Address);
                cmd.Parameters.AddWithValue("@Ciudad", cliente.City);
                cmd.Parameters.AddWithValue("@Region", string.IsNullOrWhiteSpace(cliente.Region) ? (object)DBNull.Value : cliente.Region);
                cmd.Parameters.AddWithValue("@CodigoP", string.IsNullOrWhiteSpace(cliente.PostalCode) ? (object)DBNull.Value : cliente.PostalCode);
                cmd.Parameters.AddWithValue("@Pais", cliente.Country);
                cmd.Parameters.AddWithValue("@Telefono", cliente.Phone);
                cmd.Parameters.AddWithValue("@Fax", string.IsNullOrWhiteSpace(cliente.Fax) ? (object)DBNull.Value : cliente.Fax);
                var rowVersion = cmd.Parameters.Add("@RowVersion", SqlDbType.Binary, 8);
                rowVersion.Value = cliente.RowVersion ?? (object)DBNull.Value;
                // Parámetro de retorno
                var returnParameter = cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;
                con.Open();
                cmd.ExecuteNonQuery();
                numRegs = (int)returnParameter.Value;
            }
            return numRegs;
        }
        public int Eliminar(Cliente cliente)
        {
            int numRegs = 0;
            using (var con = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand("SpClienteEliminar", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", cliente.CustomerID);
                cmd.Parameters.AddWithValue("@RowVersion", cliente.RowVersion);
                var returnParameter = cmd.Parameters.Add("@ReturnVal", SqlDbType.Int);
                returnParameter.Direction = ParameterDirection.ReturnValue;
                con.Open();
                cmd.ExecuteNonQuery();
                numRegs = Convert.ToInt32(returnParameter.Value);
            }
            return numRegs;
        }
        public List<Cliente> ObtenerClientesRpt()
        {
            List<Cliente> clientes = new List<Cliente>();
            using (SqlConnection conn = _connectionFactory.CreateConnection())
            {
                using (SqlCommand cmd = new SqlCommand("SpClienteObtener", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@top100", true);

                    conn.Open();

                    using (SqlDataReader rdr = cmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            Cliente cliente = new Cliente
                            {
                                CustomerID = rdr.IsDBNull(rdr.GetOrdinal("CustomerID"))
                                    ? null : rdr["CustomerID"].ToString(),

                                CompanyName = rdr.IsDBNull(rdr.GetOrdinal("CompanyName"))
                                    ? null : rdr["CompanyName"].ToString(),

                                ContactName = rdr.IsDBNull(rdr.GetOrdinal("ContactName"))
                                    ? null : rdr["ContactName"].ToString(),

                                ContactTitle = rdr.IsDBNull(rdr.GetOrdinal("ContactTitle"))
                                    ? null : rdr["ContactTitle"].ToString(),

                                Address = rdr.IsDBNull(rdr.GetOrdinal("Address"))
                                    ? null : rdr["Address"].ToString(),

                                City = rdr.IsDBNull(rdr.GetOrdinal("City"))
                                    ? null : rdr["City"].ToString(),

                                Region = rdr.IsDBNull(rdr.GetOrdinal("Region"))
                                    ? null : rdr["Region"].ToString(),

                                PostalCode = rdr.IsDBNull(rdr.GetOrdinal("PostalCode"))
                                    ? null : rdr["PostalCode"].ToString(),

                                Country = rdr.IsDBNull(rdr.GetOrdinal("Country"))
                                    ? null : rdr["Country"].ToString(),

                                Phone = rdr.IsDBNull(rdr.GetOrdinal("Phone"))
                                    ? null : rdr["Phone"].ToString(),

                                Fax = rdr.IsDBNull(rdr.GetOrdinal("Fax"))
                                    ? null : rdr["Fax"].ToString()
                            };

                            clientes.Add(cliente);
                        }
                    }
                }
            }
            return clientes;
        }
    }
}
