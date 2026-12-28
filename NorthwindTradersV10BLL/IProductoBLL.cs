using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;
using System.Data;

namespace NorthwindTradersV10BLL
{
    public interface IProductoBLL
    {
        ProductoPaginadoDto ObtenerProductosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProductosBuscarDto filtro);
        Producto ObtenerProductoPorId(int id);
        ResultadoOperacion Eliminar(Producto producto);
        ResultadoOperacion Insertar(Producto producto);
        ResultadoOperacion Actualizar(Producto producto);
        List<ProductoDto> ObtenerProductosRpt(ProductosBuscarDto criterios);
        DataTable ObtenerProductosPorEncimaDelPrecioPromedio();
    }
}
