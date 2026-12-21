using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface IProveedorDAL
    {
        ProveedorPaginadoDto ObtenerProveedoresPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProveedoresBuscarDto filtro);
        Proveedor ObtenerProveedorPorId(int id);
        int Eliminar(Proveedor proveedor);
        int Insertar(Proveedor proveedor);
        int Actualizar(Proveedor proveedor);
        List<Proveedor> ObtenerProveedoresRpt();
    }
}
