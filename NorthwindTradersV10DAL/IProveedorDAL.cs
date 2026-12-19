using NorthwindTradersV10Entities.DTOs;

namespace NorthwindTradersV10DAL
{
    public interface IProveedorDAL
    {
        ProveedorPaginadoDto ObtenerProveedoresPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProveedoresBuscarDto filtro);
    }
}
