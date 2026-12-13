using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Threading;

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
            if (id <= 0)
            {
                return null;
            }
            return _empleadoDAL.ObtenerEmpleadoPorId(id);
        }
        public ResultadoOperacion Eliminar(Empleado empleado)
        {
            var resultado = new ResultadoOperacion();

            if (empleado == null || empleado.EmployeeID <= 0)
            {
                resultado.Mensaje = "No se proporcionó un empleado válido para realizar la eliminación.";
                return resultado;
            }

            if (!RowVersionValida(empleado.RowVersion))
            {
                resultado.Mensaje = "La información de control de cambios del empleado no es válida.";
                return resultado;
            }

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

            if (empleado == null)
            {
                resultado.Mensaje = "No se proporcionó un empleado válido para realizar la inserción.";
                return resultado;
            }

            NormalizarDatosTexto(empleado);

            string mensajeValidacion = ValidarDatosTexto(empleado);

            if (!string.IsNullOrEmpty(mensajeValidacion))
            {
                resultado.Mensaje = mensajeValidacion;
                return resultado;
            }

            if (!JefeInmediatoValido(empleado))
            {
                resultado.Mensaje = "El identificador del jefe inmediato no es válido.";
                return resultado;
            }

            if (!FechasEmpleadoValidas(empleado))
            {
                resultado.Mensaje = "Verifique las fechas: la contratación no puede ser anterior al nacimiento ni posterior a la fecha actual, y el nacimiento no puede ser futuro.";
                return resultado;
            }

            // N/A (-1) significa que no tiene jefe.
            // En la base de datos debe almacenarse como NULL.
            if (empleado.ReportsTo == -1)
            {
                empleado.ReportsTo = null;
            }

            // Verificar que el jefe inmediato exista.
            if (empleado.ReportsTo.HasValue)
            {
                var jefe = _empleadoDAL.ObtenerEmpleadoPorId(empleado.ReportsTo.Value);

                if (jefe == null)
                {
                    resultado.Mensaje = "El jefe inmediato seleccionado no existe.";
                    return resultado;
                }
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
        public ResultadoOperacion Actualizar(Empleado empleado)
        {
            var resultado = new ResultadoOperacion();

            if (empleado == null || empleado.EmployeeID <= 0)
            {
                resultado.Mensaje = "No se proporcionó un empleado válido para realizar la actualización.";
                return resultado;
            }

            NormalizarDatosTexto(empleado);

            string mensajeValidacion = ValidarDatosTexto(empleado);

            if (!string.IsNullOrEmpty(mensajeValidacion))
            {
                resultado.Mensaje = mensajeValidacion;
                return resultado;
            }

            if (!JefeInmediatoValido(empleado))
            {
                resultado.Mensaje = "El identificador del jefe inmediato no es válido.";
                return resultado;
            }

            if (!FechasEmpleadoValidas(empleado))
            {
                resultado.Mensaje = "Verifique las fechas: la contratación no puede ser anterior al nacimiento ni posterior a la fecha actual, y el nacimiento no puede ser futuro.";
                return resultado;
            }

            // N/A (-1) significa que no tiene jefe.
            // En la base de datos debe almacenarse como NULL.
            if (empleado.ReportsTo == -1)
            {
                empleado.ReportsTo = null;
            }

            // No permitir que el empleado sea su propio jefe.
            if (empleado.ReportsTo.HasValue &&
                empleado.ReportsTo.Value == empleado.EmployeeID)
            {
                resultado.Mensaje = "Un empleado no puede asignarse a sí mismo como jefe inmediato.";
                return resultado;
            }

            // Verificar que el jefe inmediato exista y regla de negocio: evitar ciclos en la jerarquía de jefes inmediatos.
            if (empleado.ReportsTo.HasValue)
            {
                var jefe = _empleadoDAL.ObtenerEmpleadoPorId(empleado.ReportsTo.Value);

                if (jefe == null)
                {
                    resultado.Mensaje = "El jefe inmediato seleccionado no existe.";
                    return resultado;
                }

                if (GeneraCicloJefatura(empleado.EmployeeID, jefe))
                {
                    resultado.Mensaje = "La asignación del jefe inmediato generaría un ciclo en la jerarquía de empleados.";
                    return resultado;
                }
            }

            if (!RowVersionValida(empleado.RowVersion))
            {
                resultado.Mensaje = "La información de control de cambios del empleado no es válida.";
                return resultado;
            }

            // Proteger las fotografías de los empleados con ID del 1 al 9.
            if (empleado.EmployeeID >= 1 && empleado.EmployeeID <= 9)
            {
                var empleadoActual = _empleadoDAL.ObtenerEmpleadoPorId(empleado.EmployeeID);

                if (empleadoActual == null)
                {
                    resultado.Mensaje = "El empleado que se intenta actualizar no existe.";
                    return resultado;
                }

                empleado.Photo = empleadoActual.Photo;
            }

            int numRegs = _empleadoDAL.Actualizar(empleado);

            resultado.Codigo = numRegs;

            if (numRegs > 0)
                resultado.Exito = true;
            else if (numRegs == -1)
                resultado.Mensaje = StringsCommons.Nfmfe;
            else if (numRegs == -2)
                resultado.Mensaje = StringsCommons.Nfmfm;
            else
                resultado.Mensaje = StringsCommons.Nfmmd;

            return resultado;
        }
        private bool GeneraCicloJefatura(int empleadoId, Empleado jefe)
        {
            var empleadosVisitados = new HashSet<int>();
            Empleado jefeActual = jefe;

            while (jefeActual != null)
            {
                // El empleado aparece en su propia cadena de jefes.
                if (jefeActual.EmployeeID == empleadoId)
                    return true;

                // Evitar recorridos infinitos si ya existe un ciclo.
                if (!empleadosVisitados.Add(jefeActual.EmployeeID))
                    return true;

                if (!jefeActual.ReportsTo.HasValue)
                    return false;

                jefeActual = _empleadoDAL.ObtenerEmpleadoPorId(
                    jefeActual.ReportsTo.Value);
            }

            return false;
        }
        private bool FechasEmpleadoValidas(Empleado empleado)
        {
            if (!empleado.BirthDate.HasValue ||
                !empleado.HireDate.HasValue)
            {
                return false;
            }

            DateTime hoy = DateTime.Today;

            return empleado.HireDate.Value.Date >= empleado.BirthDate.Value.Date &&
                   empleado.BirthDate.Value.Date <= hoy &&
                   empleado.HireDate.Value.Date <= hoy;
        }
        private bool JefeInmediatoValido(Empleado empleado)
        {
            return !empleado.ReportsTo.HasValue ||
                   empleado.ReportsTo.Value == -1 ||
                   empleado.ReportsTo.Value > 0;
        }
        private string ValidarDatosTexto(Empleado empleado)
        {
            if (string.IsNullOrWhiteSpace(empleado.FirstName))
                return "El nombre del empleado es obligatorio.";

            if (empleado.FirstName.Length > 10)
                return "El nombre no puede exceder los 10 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.LastName))
                return "El apellido del empleado es obligatorio.";

            if (empleado.LastName.Length > 20)
                return "El apellido no puede exceder los 20 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.Title))
                return "El título del empleado es obligatorio.";

            if (empleado.Title.Length > 30)
                return "El título no puede exceder los 30 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.TitleOfCourtesy))
                return "El titulo de cortesía del empleado es obligatorio.";

            if (empleado.TitleOfCourtesy.Length > 25)
                return "El titulo de cortesía no puede exceder los 25 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.Address))
                return "El domicilio es obligatorio.";

            if (empleado.Address.Length > 60)
                return "El domicilio no puede exceder los 60 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.City))
                return "La ciudad es obligatoria.";

            if (empleado.City.Length > 15)
                return "La ciudad no puede exceder los 15 caracteres.";

            if (empleado.Region?.Length > 15)
                return "La región no puede exceder los 15 caracteres.";

            if (empleado.PostalCode?.Length > 10)
                return "El código postal no puede exceder los 10 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.Country))
                return "El país es obligatorio.";

            if (empleado.Country.Length > 15)
                return "El país no puede exceder los 15 caracteres.";

            if (string.IsNullOrWhiteSpace(empleado.HomePhone))
                return "El teléfono es obligatorio.";

            if (empleado.HomePhone.Length > 24)
                return "El teléfono no puede exceder los 24 caracteres.";

            if (empleado.Extension?.Length > 4)
                return "La extensión no puede exceder los 4 caracteres.";

            return string.Empty;
        }
        private void NormalizarDatosTexto(Empleado empleado)
        {
            empleado.FirstName = empleado.FirstName?.Trim();
            empleado.LastName = empleado.LastName?.Trim();
            empleado.Title = empleado.Title?.Trim();
            empleado.TitleOfCourtesy = empleado.TitleOfCourtesy?.Trim();
            empleado.Address = empleado.Address?.Trim();
            empleado.City = empleado.City?.Trim();
            empleado.Region = empleado.Region?.Trim();
            empleado.PostalCode = empleado.PostalCode?.Trim();
            empleado.Country = empleado.Country?.Trim();
            empleado.HomePhone = empleado.HomePhone?.Trim();
            empleado.Extension = empleado.Extension?.Trim();
        }
        private bool RowVersionValida(byte[] rowVersion)
        {
            return rowVersion != null && rowVersion.Length == 8;
        }
        public EmpleadoRptDto ObtenerEmpleadoPorIdRptDto(int id)
        {
            if (id <= 0)
                return null;
            return _empleadoDAL.ObtenerEmpleadoPorIdRptDto(id);
        }
        public List<Empleado> ObtenerTodosLosEmpleados()
        {
            return _empleadoDAL.ObtenerTodosLosEmpleados();
        }

    }
}
