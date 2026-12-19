using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.Clientes
{
    public partial class RptDirectorioClientes : PaginaReporteBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Clientes; }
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
            IClienteBLL clienteBLL =
                ObtenerServicio<IClienteBLL>();

            // Obtener los clientes.
            var clientes = clienteBLL.ObtenerClientesRpt();

            // Generar el archivo.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath("~/Reportes/Clientes/RptClientes.rdlc"),
                "DataSet1",
                clientes,
                formato);

            // Enviar el archivo.
            EnviarArchivoReporte(
                archivo,
                formato,
                "DirectorioClientes");
        }
    }
}