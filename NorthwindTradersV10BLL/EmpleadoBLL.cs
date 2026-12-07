using NorthwindTradersV10DAL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Threading;

namespace NorthwindTradersV10BLL
{
    public class EmpleadoBLL : IEmpleadoBLL
    {
        private readonly IEmpleadoDAL _empleadoDAL;
        public EmpleadoBLL(IEmpleadoDAL empleadoDAL)
        {
            _empleadoDAL = empleadoDAL;
        }
        public EmpleadoPaginadoDto ObtenerEmpleadosPaginadosConBusqueda(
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
            string phone)
        {
            return _empleadoDAL.ObtenerEmpleadosPaginadosConBusqueda(
                pageIndex,
                pageSize,
                idIni,
                idFin,
                firstName,
                lastName,
                title,
                address,
                city,
                region,
                postalCode,
                country,
                phone);
        }
        public Empleado ObtenerEmpleadoPorId(int id)
        {
            return _empleadoDAL.ObtenerEmpleadoPorId(id);
        }

    }
}
