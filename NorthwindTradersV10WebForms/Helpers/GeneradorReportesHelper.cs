using Microsoft.Reporting.WebForms;
using System;

namespace NorthwindTradersV10WebForms.Helpers
{
    public static class GeneradorReportesHelper
    {
        public static byte[] GenerarArchivo(
            string rutaReporte,
            string nombreDataSet,
            object datos,
            string formato)
        {
            if (string.IsNullOrWhiteSpace(rutaReporte))
                throw new ArgumentException(
                    "La ruta del reporte es obligatoria.");

            if (string.IsNullOrWhiteSpace(nombreDataSet))
                throw new ArgumentException(
                    "El nombre del DataSet es obligatorio.");

            if (datos == null)
                throw new ArgumentNullException(nameof(datos));

            if (string.IsNullOrWhiteSpace(formato))
                throw new ArgumentException(
                    "El formato es obligatorio.");

            formato = formato.Trim().ToUpperInvariant();

            switch (formato)
            {
                case "PDF":
                    break;

                case "EXCEL":
                    formato = "EXCELOPENXML";
                    break;

                case "WORD":
                    formato = "WORDOPENXML";
                    break;

                default:
                    throw new ArgumentException(
                        "Formato de reporte no válido.");
            }

            LocalReport reporte = new LocalReport();

            reporte.ReportPath = rutaReporte;

            reporte.DataSources.Clear();

            reporte.DataSources.Add(
                new ReportDataSource(nombreDataSet, datos));

            return reporte.Render(formato);
        }
    }
}
