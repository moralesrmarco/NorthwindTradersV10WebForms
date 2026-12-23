using NorthwindTradersV10Entities;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface ICategoriasProductosBLL
    {
        List<Producto> ObtenerProductosPorCategoriaId(int categoriaId);
    }
}
