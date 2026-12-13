using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using Microsoft.Reporting.WebForms;
using NorthwindTradersV10BLL;
using System;
using System.IO;
using System.Web;
using Unity;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class RptEmpleados : PaginaReporteBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Empleados; }
        }

        protected override bool EsSolicitudDeReporte
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Request.QueryString["formato"]);
            }
        }
        private bool _esRespuestaArchivo;

        protected override void GenerarReporte()
        {
            string formato = Request.QueryString["formato"]
                .Trim()
                .ToUpperInvariant();

            string contentType;
            string nombreArchivo;
            string disposicion;

            switch (formato)
            {
                case "PDF":
                    contentType = "application/pdf";
                    nombreArchivo = "Empleados.pdf";
                    disposicion = "inline";
                    break;

                case "EXCEL":
                    formato = "EXCELOPENXML";
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    nombreArchivo = "Empleados.xlsx";
                    disposicion = "attachment";
                    break;

                case "WORD":
                    formato = "WORDOPENXML";
                    contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    nombreArchivo = "Empleados.docx";
                    disposicion = "attachment";
                    break;

                default:
                    ResponderFormatoInvalido();
                    return;
            }

            var container = (IUnityContainer)
                Application["UnityContainer"];

            IEmpleadoBLL empleadoBLL =
                container.Resolve<IEmpleadoBLL>();

            var empleados = empleadoBLL.ObtenerTodosLosEmpleados();

            LocalReport reporte = new LocalReport();

            reporte.ReportPath = Server.MapPath(
                "~/Reportes/Empleados/RptEmpleados.rdlc");

            reporte.DataSources.Clear();

            reporte.DataSources.Add(
                new ReportDataSource("DataSet1", empleados));

            byte[] bytes = reporte.Render(formato);

            EnviarArchivo(bytes, contentType, nombreArchivo, disposicion);
        }
        protected override void Render(System.Web.UI.HtmlTextWriter writer)
        {
            if (_esRespuestaArchivo)
                return;

            base.Render(writer);
        }

        private void EnviarArchivo(
            byte[] bytes,
            string contentType,
            string nombreArchivo,
            string disposicion)
        {
            _esRespuestaArchivo = true;

            Response.Clear();
            Response.BufferOutput = true;
            Response.ContentType = contentType;

            Response.AddHeader(
                "Content-Disposition",
                $"{disposicion}; filename=\"{nombreArchivo}\"");

            Response.OutputStream.Write(bytes, 0, bytes.Length);

            Context.ApplicationInstance.CompleteRequest();
        }

        private void ResponderFormatoInvalido()
        {
            _esRespuestaArchivo = true;

            Response.Clear();
            Response.StatusCode = 400;
            Response.StatusDescription = "Formato de reporte no válido";

            Context.ApplicationInstance.CompleteRequest();
        }

    }
}