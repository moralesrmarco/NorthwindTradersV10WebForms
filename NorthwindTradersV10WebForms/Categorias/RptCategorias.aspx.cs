using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.Categorias
{
    public partial class RptCategorias : PaginaReporteBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Categorias; }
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

            // Obtener el servicio de categorías.
            ICategoriaBLL categoriaBLL =
                ObtenerServicio<ICategoriaBLL>();

            // Obtener categorías con sus imágenes preparadas
            // para que puedan visualizarse correctamente en RDLC.
            var categorias = categoriaBLL.ObtenerCategoriasRpt();

            // Generar el archivo del reporte.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath(
                    "~/Reportes/Categorias/RptCategorias.rdlc"),
                "DataSet1",
                categorias,
                formato);

            // Enviar el reporte al navegador.
            EnviarArchivoReporte(
                archivo,
                formato,
                "Categorias");
        }
    }
}