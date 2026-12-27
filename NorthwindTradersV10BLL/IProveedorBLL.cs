using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface IProveedorBLL
    {
        ProveedorPaginadoDto ObtenerProveedoresPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProveedoresBuscarDto filtro);
        List<ComboItemDto> ObtenerProveedoresPaisesCbo();
        Proveedor ObtenerProveedorPorId(int id);
        ResultadoOperacion Eliminar(Proveedor proveedor);
        ResultadoOperacion Insertar(Proveedor proveedor);
        ResultadoOperacion Actualizar(Proveedor proveedor);
        List<Proveedor> ObtenerProveedoresRpt();
        List<ComboItemDto> ObtenerProveedoresCbo();
        List<ComboItemDto> ObtenerProveedoresSinSeleccioneCbo();
        List<ComboItemDto> ObtenerProveedoresConTodosCbo();
        List<ComboItemDto> ObtenerProveedoresPaisesConTodosCbo();
    }
}
