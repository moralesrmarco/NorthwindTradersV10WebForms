using System.Collections.Generic;

namespace NorthwindTradersV10Entities.DTOs
{
    public class ClientesProveedoresPaginadoDto
    {
        public int TotalRegistros { get; set; }

        public int TotalClientes { get; set; }

        public int TotalProveedores { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public List<ClienteProveedorDto> ClientesProveedores { get; set; }
            = new List<ClienteProveedorDto>();
    }
}
