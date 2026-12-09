using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10DAL.Helpers;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public class EmpleadoBLL : IEmpleadoBLL
    {
        private readonly IEmpleadoDAL _empleadoDAL;
        private readonly ComboDataHelper _comboDataHelper;
        public EmpleadoBLL(IEmpleadoDAL empleadoDAL, ComboDataHelper comboDataHelper)
        {
            _empleadoDAL = empleadoDAL;
            _comboDataHelper = comboDataHelper;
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
        public ResultadoOperacion Eliminar(Empleado empleado)
        {
            var resultado = new ResultadoOperacion();

            int numRegs = _empleadoDAL.Eliminar(empleado);

            resultado.Codigo = numRegs;

            if (numRegs > 0)
                resultado.Exito = true;
            else if (numRegs == -1)
                resultado.Mensaje = StringsCommons.Nfefe;
            else if (numRegs == -2)
                resultado.Mensaje = StringsCommons.Nfefm;
            else if (numRegs == -3)
                resultado.Mensaje = StringsCommons.Nferr;
            else
                resultado.Mensaje = StringsCommons.Nfemd;

            return resultado;
        }
        public ResultadoOperacion Insertar(Empleado empleado)
        {
            var resultado = new ResultadoOperacion();
            // N/A (-1) significa que no tiene jefe.
            // En la base de datos debe almacenarse como NULL.
            if (empleado?.ReportsTo == -1)
            {
                empleado.ReportsTo = null;
            }
            int numRegs = _empleadoDAL.Insertar(empleado);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else
                resultado.Mensaje = StringsCommons.Nfrs;
            return resultado;
        }
        public List<ComboItemDto> ObtenerEmpleadoEmpleadosCbo()
        {
            return _comboDataHelper.LlenarCbo("SpEmpleadoObtenerEmpleadosCbo");
        }
        public List<ComboItemDto> ObtenerEmpleadosPaisesCbo()
        {
            return _comboDataHelper.LlenarCbo("SpEmpleadoObtenerPaisesCbo");
        }
    }
}
