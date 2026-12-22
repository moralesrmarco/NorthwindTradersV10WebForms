using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface IProveedoresProductosBLL
    {
        List<ProductosPorProveedorDto> ObtenerProductosPorProveedorId(int supplierID);
        List<ProductosPorProveedorDto> ObtenerProductosPorProveedorRpt();
        List<ProductosPorProveedorConDetProvDto> ObtenerProductosPorProveedorConDetalleDelProveedorRpt();
    }
}
