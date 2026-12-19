
using NorthwindTradersV10DAL;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Threading;

namespace NorthwindTradersV10BLL
{
    public class ClientesProveedoresBLL : IClientesProveedoresBLL
    {
        private readonly IClientesProveedoresDAL _clientesProveedoresDAL;

        public ClientesProveedoresBLL(
            IClientesProveedoresDAL clientesProveedoresDAL)
        {
            _clientesProveedoresDAL = clientesProveedoresDAL;
        }

        public ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPaginados(
            string tipo,
            int pageIndex,
            int pageSize)
        {
            // Validar tipo de directorio.
            if (tipo != "DirectorioClientesProveedores" &&
                tipo != "DirectorioClientes" &&
                tipo != "DirectorioProveedores")
            {
                throw new ArgumentException(
                    "El tipo de directorio especificado no es válido.",
                    nameof(tipo));
            }

            // Normalizar parámetros de paginación.
            if (pageIndex < 1)
                pageIndex = 1;

            if (pageSize < 1)
                throw new ArgumentOutOfRangeException(
                    nameof(pageSize),
                    "El tamaño de página debe ser mayor que cero.");

            return _clientesProveedoresDAL
                .ObtenerClientesProveedoresPaginados(
                    tipo,
                    pageIndex,
                    pageSize);
        }
        public List<ComboItemDto> ObtenerCiudadesPaisesCbo()
        {
            var ciudadesPaises = _clientesProveedoresDAL.ObtenerCiudadesPaisesCbo();

            var ciudadesPaisesCbo = new List<ComboItemDto>
            {
                new ComboItemDto
                {
                    Text = "»--- Seleccione ---«",
                    Value = ""
                },
                new ComboItemDto
                {
                    Text = "»--- Todas las ciudades ---«",
                    Value = "00000"
                }
            };

            ciudadesPaisesCbo.AddRange(ciudadesPaises);

            return ciudadesPaisesCbo;
        }
        public ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPorCiudadPaginados(
            string tipo,
            string ciudadPais,
            int pageIndex,
            int pageSize)
        {
            return _clientesProveedoresDAL.ObtenerClientesProveedoresPorCiudadPaginados(
                tipo,
                ciudadPais,
                pageIndex,
                pageSize);
        }
        public List<ComboItemDto> ObtenerPaisesCbo()
        {
            var paises = _clientesProveedoresDAL.ObtenerPaisesCbo();

            var paisesCbo = new List<ComboItemDto>
            {
                new ComboItemDto
                {
                    Text = "»--- Seleccione ---«",
                    Value = ""
                },
                new ComboItemDto
                {
                    Text = "»--- Todos los países ---«",
                    Value = "00000"
                }
            };

            paisesCbo.AddRange(paises);

            return paisesCbo;
        }
        public ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPorPaisPaginados(
            string tipo,
            string pais,
            int pageIndex,
            int pageSize)
        {
            return _clientesProveedoresDAL.ObtenerClientesProveedoresPorPaisPaginados(
                tipo,
                pais,
                pageIndex,
                pageSize);
        }
        public List<ClienteProveedorDto> ObtenerClientesProveedoresRpt(string tipo)
        {
            return _clientesProveedoresDAL.ObtenerClientesProveedoresRpt(tipo);
        }
        public List<ClienteProveedorDto> ObtenerClientesProveedoresPorCiudadRpt(string tipo, string ciudadPais)
        {
            return _clientesProveedoresDAL.ObtenerClientesProveedoresPorCiudadRpt(tipo, ciudadPais);
        }
        public List<ClienteProveedorDto> ObtenerClientesProveedoresPorPaisRpt(string tipo, string pais)
        {
            return _clientesProveedoresDAL.ObtenerClientesProveedoresPorPaisRpt(tipo, pais);
        }
    }
}
