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
    }
}
