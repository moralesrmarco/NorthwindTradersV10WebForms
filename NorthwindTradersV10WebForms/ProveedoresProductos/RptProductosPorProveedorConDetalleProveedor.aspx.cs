using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.ProveedoresProductos
{
    public partial class RptProductosPorProveedorConDetalleProveedor
        : PaginaReporteBase
    {
        protected override int[] PermisosPermitidos =>
            new[]
            {
                Permisos.Proveedores,
                Permisos.Productos
            };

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
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            IProveedoresProductosBLL proveedoresProductosBLL =
                ObtenerServicio<IProveedoresProductosBLL>();

            var productos =
                proveedoresProductosBLL
                    .ObtenerProductosPorProveedorConDetalleDelProveedorRpt();

            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath(
                    "~/Reportes/ProveedoresProductos/RptProdPorProvConDetProv.rdlc"),
                "DataSet1",
                productos,
                formato);

            EnviarArchivoReporte(
                archivo,
                formato,
                "ProductosPorProveedorConDetalleProveedor");
        }
    }
}
