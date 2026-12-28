using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;
using System.Data;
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
        public Producto ObtenerProductoPorId(int id)
        {
            return _productoDAL.ObtenerProductoPorId(id);
        }
        public ResultadoOperacion Eliminar(Producto producto)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _productoDAL.Eliminar(producto);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else if (numRegs == -1)
                resultado.Mensaje = StringsCommons.Nfefe;
            else if (numRegs == -2)
                resultado.Mensaje = StringsCommons.Nfefm;
            else if (numRegs == -3)
                resultado.Mensaje = StringsCommons.Nferr;
            else
                resultado.Mensaje = StringsCommons.Nfemd;
            return resultado;
        }
        public ResultadoOperacion Insertar(Producto producto)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _productoDAL.Insertar(producto);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else
                resultado.Mensaje = StringsCommons.Nfrs;
            return resultado;
        }
        public ResultadoOperacion Actualizar(Producto producto)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _productoDAL.Actualizar(producto);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else if (numRegs == -1)
                resultado.Mensaje = StringsCommons.Nfmfe;
            else if (numRegs == -2)
                resultado.Mensaje = StringsCommons.Nfmfm;
            else
                resultado.Mensaje = StringsCommons.Nfmmd;
            return resultado;
        }
        public List<ProductoDto> ObtenerProductosRpt(ProductosBuscarDto criterios)
        {
            return _productoDAL.ObtenerProductosRpt(criterios);
        }
        public DataTable ObtenerProductosPorEncimaDelPrecioPromedio()
        {
            return _productoDAL.ObtenerProductosPorEncimaDelPrecioPromedio();
        }
    }
}
