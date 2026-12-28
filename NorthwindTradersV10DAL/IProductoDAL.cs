using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;
using System.Data;

namespace NorthwindTradersV10DAL
{
    public interface IProductoDAL
    {
        ProductoPaginadoDto ObtenerProductosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProductosBuscarDto filtro);
        Producto ObtenerProductoPorId(int id);
        int Eliminar(Producto producto);
        int Insertar(Producto producto);
        int Actualizar(Producto producto);
        List<ProductoDto> ObtenerProductosRpt(ProductosBuscarDto criterios);
        DataTable ObtenerProductosPorEncimaDelPrecioPromedio();
    }
}
