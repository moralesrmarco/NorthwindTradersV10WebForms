using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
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
        protected override void GenerarReporte()
        {
            // Validar el formato solicitado.
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            // Resolver la capa de negocio.
            IEmpleadoBLL empleadoBLL =
                ObtenerServicio<IEmpleadoBLL>();

            // Obtener los empleados.
            var empleados = empleadoBLL.ObtenerTodosLosEmpleados();

            // Generar el archivo.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath("~/Reportes/Empleados/RptEmpleados.rdlc"),
                "DataSet1",
                empleados,
                formato);

            // Enviar el archivo.
            EnviarArchivoReporte(
                archivo,
                formato,
                "Empleados");
        }
    }
}