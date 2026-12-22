using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface IProveedoresProductosDAL
    {
        List<ProductosPorProveedorDto> ObtenerProductosPorProveedorId(int supplierID);
        List<ProductosPorProveedorDto> ObtenerProductosPorProveedorRpt();
        List<ProductosPorProveedorConDetProvDto> ObtenerProductosPorProveedorConDetalleDelProveedorRpt();
    }
}
