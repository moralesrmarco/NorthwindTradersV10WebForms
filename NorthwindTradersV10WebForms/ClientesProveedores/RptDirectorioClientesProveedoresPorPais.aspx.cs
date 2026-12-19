using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;

namespace NorthwindTradersV10WebForms.ClientesProveedores
{
    public partial class RptDirectorioClientesProveedoresPorPais
        : PaginaReporteBase
    {
        private IClientesProveedoresBLL _clientesProveedoresBLL;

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

        protected void Page_Load(object sender, EventArgs e)
        {
            _clientesProveedoresBLL =
                ObtenerServicio<IClientesProveedoresBLL>();

            if (!IsPostBack)
            {
                CargarPaises();

                chkMostrarClientes.Checked = true;
                chkMostrarProveedores.Checked = true;

                pnlResultados.Visible = false;
                pnlMensajeInicial.Visible = true;
                lblMensaje.Visible = false;
            }
        }

        private void CargarPaises()
        {
            var paises =
                _clientesProveedoresBLL.ObtenerPaisesCbo();

            cboPais.DataSource = paises;
            cboPais.DataTextField = "Text";
            cboPais.DataValueField = "Value";
            cboPais.DataBind();
        }
        private string ObtenerTipoReporte()
        {
            if (chkMostrarClientes.Checked &&
                chkMostrarProveedores.Checked)
            {
                return "DirectorioClientesProveedoresPorPais";
            }

            if (chkMostrarClientes.Checked)
            {
                return "DirectorioClientesPorPais";
            }

            if (chkMostrarProveedores.Checked)
            {
                return "DirectorioProveedoresPorPais";
            }

            return "DirectorioClientesProveedoresPorPais";
        }
        private string ObtenerTituloDirectorio()
        {
            if (chkMostrarClientes.Checked &&
                chkMostrarProveedores.Checked)
            {
                return "Reporte directorio de clientes y proveedores por país";
            }

            if (chkMostrarClientes.Checked)
            {
                return "Reporte directorio de clientes por país";
            }

            if (chkMostrarProveedores.Checked)
            {
                return "Reporte directorio de proveedores por país";
            }

            return "Reporte directorio de clientes y proveedores por país";
        }
        private string ObtenerTituloReporte()
        {
            string pais = cboPais.SelectedValue == "00000"
                ? "Todos los países"
                : $"País: {cboPais.SelectedValue}";

            return $"» {ObtenerTituloDirectorio()} [ {pais} ] «";
        }

        protected override void GenerarReporte()
        {
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            string pais = Request.QueryString["pais"];
            string tipo = Request.QueryString["tipo"];

            if (string.IsNullOrWhiteSpace(pais))
            {
                ResponderSolicitudInvalida(
                    "Debe seleccionar un país.");

                return;
            }

            if (tipo != "DirectorioClientesProveedoresPorPais" &&
                tipo != "DirectorioClientesPorPais" &&
                tipo != "DirectorioProveedoresPorPais")
            {
                ResponderSolicitudInvalida(
                    "El tipo de directorio solicitado no es válido.");

                return;
            }

            var datos = _clientesProveedoresBLL
                .ObtenerClientesProveedoresPorPaisRpt(
                    tipo,
                    pais);

            string rutaReporte = Server.MapPath(
                "~/Reportes/ClientesProveedores/RptClientesyProveedoresDirectorioxPais.rdlc");

            string paisReporte = pais == "00000"
                ? "Todos los países"
                : $"País: {pais}";

            string tituloDirectorio;

            switch (tipo)
            {
                case "DirectorioClientesPorPais":
                    tituloDirectorio =
                        "Reporte directorio de clientes por país";
                    break;

                case "DirectorioProveedoresPorPais":
                    tituloDirectorio =
                        "Reporte directorio de proveedores por país";
                    break;

                default:
                    tituloDirectorio =
                        "Reporte directorio de clientes y proveedores por país";
                    break;
            }

            string titulo =
                $"» {tituloDirectorio} [ {paisReporte} ] «";

            byte[] archivo = GeneradorReportesHelper.GenerarArchivo(
                rutaReporte,
                "DataSet1",
                datos,
                formato,
                new[]
                {
            new Microsoft.Reporting.WebForms.ReportParameter(
                "titulo",
                titulo)
                });

            EnviarArchivoReporte(
                archivo,
                formato,
                "DirectorioClientesProveedoresPorPais");
        }

        protected void btnAplicar_Click(object sender, EventArgs e)
        {
            lblMensaje.Visible = false;
            pnlResultados.Visible = false;
            pnlMensajeInicial.Visible = false;

            // Validar que se haya seleccionado un país.
            if (cboPais.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(cboPais.SelectedValue))
            {
                lblMensaje.Text =
                    "Seleccione un país para generar el reporte.";

                lblMensaje.Visible = true;
                pnlMensajeInicial.Visible = true;
                return;
            }

            // Validar que se haya seleccionado al menos un tipo de registro.
            if (!chkMostrarClientes.Checked &&
                !chkMostrarProveedores.Checked)
            {
                lblMensaje.Text =
                    "Seleccione clientes, proveedores o ambos.";

                lblMensaje.Visible = true;
                pnlMensajeInicial.Visible = true;
                return;
            }

            string pais = cboPais.SelectedValue;
            string tipo = ObtenerTipoReporte();

            // Actualizar el título según los filtros seleccionados.
            lblTituloDirectorio.Text = ObtenerTituloDirectorio();

            // Preparar los parámetros del reporte.
            string parametros =
                "?pais=" + Server.UrlEncode(pais) +
                "&tipo=" + Server.UrlEncode(tipo);

            string urlBase = ResolveUrl(
                "~/ClientesProveedores/RptDirectorioClientesProveedoresPorPais.aspx");

            // Visor PDF.
            visorReporte.Attributes["data-report-src"] =
                urlBase + parametros + "&formato=PDF";

            // Exportación Excel.
            lnkExcel.NavigateUrl =
                urlBase + parametros + "&formato=EXCEL";

            // Exportación Word.
            lnkWord.NavigateUrl =
                urlBase + parametros + "&formato=WORD";

            pnlResultados.Visible = true;
        }
    }
}
