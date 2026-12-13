using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface IEmpleadoBLL
    {
        EmpleadoPaginadoDto ObtenerEmpleadosPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            int? idIni,
            int? idFin,
            string firstName,
            string lastName,
            string title,
            string address,
            string city,
            string region,
            string postalCode,
            string country,
            string phone);
        Empleado ObtenerEmpleadoPorId(int id);
        ResultadoOperacion Eliminar(Empleado empleado);
        ResultadoOperacion Insertar(Empleado empleado);
        List<ComboItemDto> ObtenerEmpleadoEmpleadosCbo();
        List<ComboItemDto> ObtenerEmpleadosPaisesCbo();
        ResultadoOperacion Actualizar(Empleado empleado);
        EmpleadoRptDto ObtenerEmpleadoPorIdRptDto(int id);
        List<Empleado> ObtenerTodosLosEmpleados();
    }
}
