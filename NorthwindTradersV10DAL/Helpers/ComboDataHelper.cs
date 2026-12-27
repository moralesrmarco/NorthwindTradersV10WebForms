using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NorthwindTradersV10DAL.Helpers
{
    public class ComboDataHelper
    {
        private readonly IDbConnectionFactory _connectionFactory;
        public ComboDataHelper(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<ComboItemDto> LlenarCbo(
            string storedProcedure,
            params SqlParameter[] parameters)
        {
            return LlenarCbo(storedProcedure, true, "»--- Seleccione ---«", parameters);
        }

        public List<ComboItemDto> LlenarCbo(
            string storedProcedure,
            bool agregarSeleccione,
            params SqlParameter[] parameters)
        {
            return LlenarCbo(
                storedProcedure,
                agregarSeleccione,
                "»--- Seleccione ---«",
                parameters);
        }

        public List<ComboItemDto> LlenarCbo(
            string storedProcedure,
            bool agregarOpcionInicial,
            string textoOpcionInicial,
            params SqlParameter[] parameters)
        {
            var items = new List<ComboItemDto>();
            var dtTemp = new DataTable();

            using (var cn = _connectionFactory.CreateConnection())
            using (var cmd = new SqlCommand(storedProcedure, cn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                da.Fill(dtTemp);
            }

            if (agregarOpcionInicial)
            {
                items.Add(new ComboItemDto
                {
                    Value = String.Empty,
                    Text = textoOpcionInicial
                });
            }

            if (storedProcedure == "SpEmpleadoObtenerEmpleadosCbo")
            {
                items.Add(new ComboItemDto
                {
                    Value = "-1",
                    Text = "N/A"
                });
            }

            foreach (DataRow row in dtTemp.Rows)
            {
                items.Add(new ComboItemDto
                {
                    Value = row[0]?.ToString() ?? string.Empty,
                    Text = row[1]?.ToString() ?? string.Empty
                });
            }

            return items;
        }

        //public List<ComboItemDto> LlenarCbo(
        //    string storedProcedure,
        //    params SqlParameter[] parameters)
        //{
        //    return LlenarCbo(storedProcedure, true, parameters);
        //}
        //public List<ComboItemDto> LlenarCbo(
        //    string storedProcedure,
        //    bool agregarSeleccione,
        //    params SqlParameter[] parameters)
        //{
        //    var items = new List<ComboItemDto>();
        //    var dtTemp = new DataTable();

        //    using (var cn = _connectionFactory.CreateConnection())
        //    using (var cmd = new SqlCommand(storedProcedure, cn))
        //    using (var da = new SqlDataAdapter(cmd))
        //    {
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        if (parameters != null && parameters.Length > 0)
        //            cmd.Parameters.AddRange(parameters);

        //        da.Fill(dtTemp);
        //    }

        //    if (agregarSeleccione)
        //    {
        //        items.Add(new ComboItemDto
        //        {
        //            Value = String.Empty,
        //            Text = "»--- Seleccione ---«"
        //        });
        //    }

        //    if (storedProcedure == "SpEmpleadoObtenerEmpleadosCbo")
        //    {
        //        items.Add(new ComboItemDto
        //        {
        //            Value = "-1",
        //            Text = "N/A"
        //        });
        //    }

        //    foreach (DataRow row in dtTemp.Rows)
        //    {
        //        items.Add(new ComboItemDto
        //        {
        //            Value = row[0]?.ToString() ?? string.Empty,
        //            Text = row[1]?.ToString() ?? string.Empty
        //        });
        //    }

        //    return items;
        //}
    }
}
