using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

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
        public ResultadoOperacion Insertar(Proveedor proveedor)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _proveedorDAL.Insertar(proveedor);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else
                resultado.Mensaje = StringsCommons.Nfrs;
            return resultado;
        }
        public ResultadoOperacion Actualizar(Proveedor proveedor)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _proveedorDAL.Actualizar(proveedor);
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
        public List<Proveedor> ObtenerProveedoresRpt()
        {
            return _proveedorDAL.ObtenerProveedoresRpt();
        }
        public List<ComboItemDto> ObtenerProveedoresCbo()
        {
            return _comboDataHelper.LlenarCbo("SpProveedorObtenerCbo");
        }
        public List<ComboItemDto> ObtenerProveedoresSinSeleccioneCbo()
        {
            return _comboDataHelper.LlenarCbo(
                "SpProveedorObtenerCbo",
                false);
        }
        public List<ComboItemDto> ObtenerProveedoresConTodosCbo()
        {
            return _comboDataHelper.LlenarCbo(
                "SpProveedorObtenerCbo",
                true,
                "»--- Todos ---«");
        }
        public List<ComboItemDto> ObtenerProveedoresPaisesConTodosCbo()
        {
            return _comboDataHelper.LlenarCbo(
                "SpProveedorObtenerPaisesCbo",
                true,
                "»--- Todos ---«");
        }
    }
}
