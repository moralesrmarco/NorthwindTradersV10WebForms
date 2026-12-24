using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities.DTOs;
using System.Threading;

namespace NorthwindTradersV10BLL
{
    public class ProductoBLL : IProductoBLL
    {
        private readonly IProductoDAL _productoDAL;
        public ProductoBLL(IProductoDAL productoDAL, ComboDataHelper comboDataHelper)
        {
            _productoDAL = productoDAL;
        }
        public ProductoPaginadoDto ObtenerProductosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProductosBuscarDto filtro)
        {
            return _productoDAL.ObtenerProductosPaginadosConBusqueda(
                pageIndex,
                pageSize,
                filtro);
        }

    }
}
