using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface ICategoriasProductosBLL
    {
        List<Producto> ObtenerProductosPorCategoriaId(int categoriaId);
        List<CategoriasConProductosDto> ObtenerCategoriasConProductosRpt();
    }
}
