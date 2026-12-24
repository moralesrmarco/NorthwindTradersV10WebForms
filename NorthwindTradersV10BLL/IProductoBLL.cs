using NorthwindTradersV10Entities.DTOs;

namespace NorthwindTradersV10BLL
{
    public interface IProductoBLL
    {
        ProductoPaginadoDto ObtenerProductosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProductosBuscarDto filtro);
    }
}
