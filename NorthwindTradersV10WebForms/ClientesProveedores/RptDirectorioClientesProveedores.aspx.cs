using System;
using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;

namespace NorthwindTradersV10WebForms.ClientesProveedores
{
    public partial class RptDirectorioClientesProveedores : PaginaReporteBase
    {
        protected override int[] PermisosPermitidos =>
            new[]
            {
                Permisos.Clientes,
                Permisos.Proveedores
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
            // Validar el formato solicitado.
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            // Obtener el tipo de directorio solicitado.
            string tipo = Request.QueryString["tipo"];

            // Validar el tipo de consulta.
            if (tipo != "DirectorioClientesProveedores" &&
                tipo != "DirectorioClientes" &&
                tipo != "DirectorioProveedores")
            {
                throw new System.Web.HttpException(
                    400, "El tipo de directorio solicitado no es válido.");
            }

            IClientesProveedoresBLL clientesProveedoresBLL =
                ObtenerServicio<IClientesProveedoresBLL>();

            var clientesProveedores =
                clientesProveedoresBLL.ObtenerClientesProveedoresRpt(tipo);

            // Generar el archivo.
            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                Server.MapPath(
                    "~/Reportes/ClientesProveedores/RptClientesyProveedoresDirectorio.rdlc"),
                "DataSet1",
                clientesProveedores,
                formato);

            // Enviar el archivo.
            EnviarArchivoReporte(
                archivo,
                formato,
                "DirectorioClientesProveedores");
        }

        protected void btnAplicar_Click(object sender, EventArgs e)
        {
            bool mostrarClientes = chkMostrarClientes.Checked;
            bool mostrarProveedores = chkMostrarProveedores.Checked;

            // Validar que se seleccione al menos una opción.
            if (!mostrarClientes && !mostrarProveedores)
            {
                pnlResultados.Visible = false;
                pnlMensajeInicial.Visible = true;

                pnlMensajeInicial.Controls.Clear();

                pnlMensajeInicial.Controls.Add(
                    new System.Web.UI.LiteralControl(
                        "<div class='alert alert-warning mb-0'>" +
                        "Seleccione clientes y/o proveedores." +
                        "</div>"));

                return;
            }

            // Determinar el tipo de directorio.
            string tipo;

            if (mostrarClientes && mostrarProveedores)
                tipo = "DirectorioClientesProveedores";
            else if (mostrarClientes)
                tipo = "DirectorioClientes";
            else
                tipo = "DirectorioProveedores";

            // Construir la URL base del reporte.
            string urlBase = ResolveUrl(
                "~/ClientesProveedores/RptDirectorioClientesProveedores.aspx")
                + "?tipo=" + Uri.EscapeDataString(tipo)
                + "&formato=";

            // Configurar enlaces de exportación.
            lnkExcel.NavigateUrl = urlBase + "EXCEL";
            lnkWord.NavigateUrl = urlBase + "WORD";

            // Configurar visor PDF.
            string urlPdf = urlBase + "PDF";

            visorReporte.Attributes["src"] = urlPdf;

            // Mostrar resultados.
            pnlResultados.Visible = true;
            pnlMensajeInicial.Visible = false;
        }
    }
}
