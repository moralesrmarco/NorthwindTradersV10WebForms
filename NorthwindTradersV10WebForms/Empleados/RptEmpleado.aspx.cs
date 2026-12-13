using Microsoft.Reporting.WebForms;
using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Collections.Generic;
using Unity;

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
            if (!int.TryParse(Request.QueryString["id"], out int id) || id <= 0)
            {
                Response.StatusCode = 400;
                Response.StatusDescription = "Identificador de empleado no válido.";
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            // Recuperar el contenedor Unity.
            var container = Application["UnityContainer"] as IUnityContainer;

            if (container == null)
                throw new InvalidOperationException(
                    "No se encuentra configurado el contenedor de dependencias.");

            // Resolver la capa de negocio.
            var empleadoBLL = container.Resolve<IEmpleadoBLL>();

            // Obtener los datos del empleado para el reporte.
            EmpleadoRptDto empleado =
                empleadoBLL.ObtenerEmpleadoPorIdRptDto(id);

            if (empleado == null)
            {
                Response.StatusCode = 404;
                Response.StatusDescription = "Empleado no encontrado.";
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            empleado.Photo = ImagenHelper.ConvertirWebpAPng(empleado.Photo);

            // Obtener la ubicación física del archivo RDLC.
            string reportPath = Server.MapPath(
                "~/Reportes/Empleados/RptEmpleado.rdlc");

            // Configurar el reporte local.
            LocalReport localReport = new LocalReport();
            localReport.ReportPath = reportPath;

            // Asignar los datos al DataSet del RDLC.
            localReport.DataSources.Clear();
            localReport.DataSources.Add(
                new ReportDataSource(
                    "DataSet1",
                    new List<EmpleadoRptDto> { empleado }
                )
            );

            // Generar el PDF.
            string mimeType;
            string encoding;
            string fileNameExtension;
            string[] streams;
            Warning[] warnings;

            byte[] pdfBytes = localReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings
            );

            // Enviar el PDF al navegador.
            Response.Clear();
            Response.ContentType = "application/pdf";
            Response.AddHeader(
                "Content-Disposition",
                "inline; filename=Empleado_" + id + ".pdf"
            );

            Response.OutputStream.Write(
                pdfBytes,
                0,
                pdfBytes.Length
            );

            Response.Flush();

            Context.ApplicationInstance.CompleteRequest();
        }
        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}
