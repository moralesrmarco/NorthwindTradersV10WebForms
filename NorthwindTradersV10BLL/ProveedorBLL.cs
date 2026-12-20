using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;
using System.Threading;

namespace NorthwindTradersV10BLL
{
    public class ProveedorBLL : IProveedorBLL
    {
        private readonly IProveedorDAL _proveedorDAL;
        private readonly ComboDataHelper _comboDataHelper;
        public ProveedorBLL(IProveedorDAL proveedorDAL, ComboDataHelper comboDataHelper)
        {
            _proveedorDAL = proveedorDAL;
            _comboDataHelper = comboDataHelper;
        }
        public ProveedorPaginadoDto ObtenerProveedoresPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ProveedoresBuscarDto filtro)
        {
            return _proveedorDAL.ObtenerProveedoresPaginadosConBusqueda(
                pageIndex,
                pageSize,
                filtro);
        }
        public List<ComboItemDto> ObtenerProveedoresPaisesCbo()
        {
            return _comboDataHelper.LlenarCbo("SpProveedorObtenerPaisesCbo");
        }
        public Proveedor ObtenerProveedorPorId(int id)
        {
            return _proveedorDAL.ObtenerProveedorPorId(id);
        }
        public ResultadoOperacion Eliminar(Proveedor proveedor)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _proveedorDAL.Eliminar(proveedor);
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
    }
}
