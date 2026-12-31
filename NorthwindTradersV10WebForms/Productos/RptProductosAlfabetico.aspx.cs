using Microsoft.Reporting.WebForms;
using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Collections.Generic;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class RptProductosAlfabetico : PaginaReporteBase
    {
        private IProductoBLL _productoBLL;

        protected override int PermisoRequerido
        {
            get { return Permisos.Productos; }
        }

        protected override bool EsSolicitudDeReporte
        {
            get
            {
                return !string.IsNullOrWhiteSpace(
                    Request.QueryString["formato"]);
            }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            var container =
                (IUnityContainer)Application["UnityContainer"];

            _productoBLL = container.Resolve<IProductoBLL>();
        }

        protected override void GenerarReporte()
        {
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            ProductosBuscarDto criterios = new ProductosBuscarDto
            {
                IdIni = null,
                IdFin = null,
                Producto = string.Empty,
                Categoria = 0,
                Proveedor = 0,
                OrdenadoPor = "ProductName",
                AscDesc = "ASC"
            };

            List<ProductoDto> productos =
                _productoBLL.ObtenerProductosRpt(criterios);

            string titulo =
                "» Reporte de productos en orden alfabético «";

            string subtitulo =
                "Ordenado por: [ Producto ] [ Ascendente ]";

            ReportParameter[] parametros =
            {
                new ReportParameter("titulo", titulo),
                new ReportParameter("subtitulo", subtitulo)
            };

            byte[] archivo =
                GeneradorReportesHelper.GenerarArchivo(
                    Server.MapPath(
                        "~/Reportes/Productos/RptProductos.rdlc"),
                    "DataSet1",
                    productos,
                    formato,
                    parametros);

            EnviarArchivoReporte(
                archivo,
                formato,
                "ProductosAlfabetico");
        }
    }
}