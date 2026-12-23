using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface ICategoriasProductosDAL
    {
        List<Producto> ObtenerProductosPorCategoriaId(int categoriaId);
        List<CategoriasConProductosDto> ObtenerCategoriasConProductosRpt();
    }
}
