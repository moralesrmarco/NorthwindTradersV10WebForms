using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface IClientesProveedoresDAL
    {
        ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPaginados(
            string tipo,
            int pageIndex,
            int pageSize);
        List<ComboItemDto> ObtenerCiudadesPaisesCbo();
        ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPorCiudadPaginados(
            string tipo,
            string ciudadPais,
            int pageIndex,
            int pageSize);
        List<ComboItemDto> ObtenerPaisesCbo();
        ClientesProveedoresPaginadoDto ObtenerClientesProveedoresPorPaisPaginados(
            string tipo,
            string pais,
            int pageIndex,
            int pageSize);
        List<ClienteProveedorDto> ObtenerClientesProveedoresRpt(string tipo);
        List<ClienteProveedorDto> ObtenerClientesProveedoresPorCiudadRpt(
            string tipo,
            string ciudadPais);
        List<ClienteProveedorDto> ObtenerClientesProveedoresPorPaisRpt(
           string tipo,
           string pais);
    }
}
