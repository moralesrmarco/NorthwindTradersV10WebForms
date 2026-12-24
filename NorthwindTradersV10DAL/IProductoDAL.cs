using NorthwindTradersV10Entities.DTOs;

namespace NorthwindTradersV10DAL
{
    public interface IProductoDAL
    {
        ProductoPaginadoDto ObtenerProductosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProductosBuscarDto filtro);
    }
}
