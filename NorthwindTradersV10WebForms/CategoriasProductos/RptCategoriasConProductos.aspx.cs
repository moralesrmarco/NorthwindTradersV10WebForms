using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.CategoriasProductos
{
    public partial class RptCategoriasConProductos : PaginaReporteBase
    {
        protected override int[] PermisosPermitidos
        {
            get
            {
                return new[]
                {
                    Permisos.Categorias,
                    Permisos.Productos
                };
            }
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
            string formato;

            if (!TryObtenerFormatoReporte(out formato))
                return;

            // Resolver el servicio de categorías y productos.
            ICategoriasProductosBLL categoriasProductosBLL =
                ObtenerServicio<ICategoriasProductosBLL>();

            // Obtener las categorías con sus productos.
            var categoriasConProductos =
                categoriasProductosBLL.ObtenerCategoriasConProductosRpt();

            // Generar el archivo RDLC.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath(
                    "~/Reportes/CategoriasProductos/RptCategoriasConProductos.rdlc"),
                "DataSet1",
                categoriasConProductos,
                formato);

            // Enviar el reporte al navegador.
            EnviarArchivoReporte(
                archivo,
                formato,
                "CategoriasConProductos");
        }
    }
}