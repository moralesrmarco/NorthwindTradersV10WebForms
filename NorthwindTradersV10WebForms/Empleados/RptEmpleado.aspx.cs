using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;
using System.Collections.Generic;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class RptEmpleado : PaginaReporteBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Empleados; }
        }

        protected override void GenerarReporte()
        {
            // Validar el identificador del empleado.
            if (!int.TryParse(Request.QueryString["id"], out int id) || id <= 0)
            {
                Response.StatusCode = 400;
                Response.StatusDescription =
                    "Identificador de empleado no válido.";

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Resolver la capa de negocio.
            IEmpleadoBLL empleadoBLL =
                ObtenerServicio<IEmpleadoBLL>();

            // Obtener los datos del empleado.
            EmpleadoRptDto empleado =
                empleadoBLL.ObtenerEmpleadoPorIdRptDto(id);

            if (empleado == null)
            {
                Response.StatusCode = 404;
                Response.StatusDescription = "Empleado no encontrado.";

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Convertir la fotografía WebP a PNG.
            empleado.Photo =
                ImagenHelper.ConvertirWebpAPng(empleado.Photo);

            // Preparar la colección para el RDLC.
            var empleados = new List<EmpleadoRptDto>
            {
                empleado
            };

            // Generar el PDF.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath("~/Reportes/Empleados/RptEmpleado.rdlc"),
                "DataSet1",
                empleados,
                "PDF");

            // Enviar el PDF.
            EnviarArchivoReporte(
                archivo,
                "PDF",
                "Empleado_" + id);
        }
    }
}
