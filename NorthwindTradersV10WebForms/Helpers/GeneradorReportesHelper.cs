using Microsoft.Reporting.WebForms;
using System;
using System.IO;

namespace NorthwindTradersV10WebForms.Helpers
{
    public static class GeneradorReportesHelper
    {
        public static byte[] GenerarArchivo(
            string rutaReporte,
            string nombreDataSet,
            object datos,
            string formato,
            ReportParameter[] parametros = null)
        {
            // Validar la ruta del reporte.
            if (string.IsNullOrWhiteSpace(rutaReporte))
            {
                throw new ArgumentException(
                    "La ruta del reporte es obligatoria.");
            }

            if (!File.Exists(rutaReporte))
            {
                throw new FileNotFoundException(
                    "No se encontró el archivo RDLC.",
                    rutaReporte);
            }

            // Validar el DataSet.
            if (string.IsNullOrWhiteSpace(nombreDataSet))
            {
                throw new ArgumentException(
                    "El nombre del DataSet es obligatorio.");
            }

            // Validar los datos.
            if (datos == null)
            {
                throw new ArgumentNullException(nameof(datos));
            }

            // Validar el formato.
            if (string.IsNullOrWhiteSpace(formato))
            {
                throw new ArgumentException(
                    "El formato es obligatorio.");
            }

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

            // Configurar y generar el reporte.
            using (LocalReport reporte = new LocalReport())
            {
                reporte.ReportPath = rutaReporte;

                reporte.DataSources.Clear();

                reporte.DataSources.Add(
                    new ReportDataSource(nombreDataSet, datos));

                // Establecer parámetros cuando se proporcionen.
                if (parametros != null && parametros.Length > 0)
                {
                    reporte.SetParameters(parametros);
                }

                return reporte.Render(formato);
            }
        }
    }
}