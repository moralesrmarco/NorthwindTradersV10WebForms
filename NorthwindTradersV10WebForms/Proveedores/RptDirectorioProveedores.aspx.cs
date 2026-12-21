using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.Proveedores
{
    public partial class RptDirectorioProveedores : PaginaReporteBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Proveedores; }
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
            IProveedorBLL proveedorBLL =
                ObtenerServicio<IProveedorBLL>();

            // Obtener los proveedores.
            var proveedores = proveedorBLL.ObtenerProveedoresRpt();

            // Generar el archivo.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath("~/Reportes/Proveedores/RptProveedores.rdlc"),
                "DataSet1",
                proveedores,
                formato);

            // Enviar el archivo.
            EnviarArchivoReporte(
                archivo,
                formato,
                "DirectorioProveedores");
        }
    }
}
