using NorthwindTradersV10Entities;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface ICategoriasProductosDAL
    {
        List<Producto> ObtenerProductosPorCategoriaId(int categoriaId);
    }
}
