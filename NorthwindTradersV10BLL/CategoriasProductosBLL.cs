using NorthwindTradersV10DAL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public class CategoriasProductosBLL : ICategoriasProductosBLL
    {
        private readonly ICategoriasProductosDAL _categoriasProductosDAL;

        public CategoriasProductosBLL(ICategoriasProductosDAL categoriasProductosDAL)
        {
            _categoriasProductosDAL = categoriasProductosDAL;
        }
        public List<Producto> ObtenerProductosPorCategoriaId(int categoriaId)
        {
            return _categoriasProductosDAL.ObtenerProductosPorCategoriaId(categoriaId);
        }
        public List<CategoriasConProductosDto> ObtenerCategoriasConProductosRpt()
        {
            return _categoriasProductosDAL.ObtenerCategoriasConProductosRpt();
        }

    }
}
