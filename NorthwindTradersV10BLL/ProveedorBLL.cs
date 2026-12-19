using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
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

    }
}
