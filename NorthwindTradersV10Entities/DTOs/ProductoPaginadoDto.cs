using System.Collections.Generic;

namespace NorthwindTradersV10Entities.DTOs
{
    public class ProductoPaginadoDto
    {
        public int TotalRegistros { get; set; }
        public int PageIndex { get; set; }
        public List<Producto> Productos { get; set; } = new List<Producto>();
    }
}
