using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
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

    }
}
