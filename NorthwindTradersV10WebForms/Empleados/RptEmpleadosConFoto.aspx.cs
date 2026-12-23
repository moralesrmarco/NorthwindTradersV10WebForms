using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class RptEmpleadosConFoto : PaginaReporteBase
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

            // Convertir las fotografías WebP a PNG.
            foreach (var empleado in empleados)
            {
                if (empleado.Photo != null &&
                    empleado.Photo.Length > 0)
                {
                    empleado.Photo =
                        ImagenHelper.ConvertirWebpAPng(empleado.Photo);
                }
            }

            // Generar el archivo.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath("~/Reportes/Empleados/RptEmpleadosConFoto.rdlc"),
                "DataSet1",
                empleados,
                formato);

            // Enviar el archivo.
            EnviarArchivoReporte(
                archivo,
                formato,
                "EmpleadosConFoto");
        }
    }
}