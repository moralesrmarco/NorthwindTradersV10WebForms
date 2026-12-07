using System.Collections.Generic;

namespace NorthwindTradersV10Entities.DTOs
{
    public class EmpleadoPaginadoDto
    {
        public int TotalRegistros { get; set; }
        public int PageIndex { get; set; }
        public List<Empleado> Empleados { get; set; } = new List<Empleado>();

    }
}
