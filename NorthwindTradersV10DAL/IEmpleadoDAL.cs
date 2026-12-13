using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface IEmpleadoDAL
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
        int Eliminar(Empleado empleado);
        int Insertar(Empleado empleado);
        int Actualizar(Empleado empleado);
        EmpleadoRptDto ObtenerEmpleadoPorIdRptDto(int id);
        List<Empleado> ObtenerTodosLosEmpleados();

    }
}
