using NorthwindTradersV10DAL;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public class ProveedoresProductosBLL : IProveedoresProductosBLL
    {
        private readonly IProveedoresProductosDAL _proveedoresProductosDAL;
        public ProveedoresProductosBLL(IProveedoresProductosDAL proveedoresProductosDAL)
        {
            _proveedoresProductosDAL = proveedoresProductosDAL;
        }
        public List<ProductosPorProveedorDto> ObtenerProductosPorProveedorId(int supplierID)
        {
            return _proveedoresProductosDAL.ObtenerProductosPorProveedorId(supplierID);
        }
    }
}
