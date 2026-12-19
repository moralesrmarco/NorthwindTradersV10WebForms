using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;

namespace NorthwindTradersV10WebForms.ClientesProveedores
{
    public partial class RptDirectorioClientesProveedoresPorCiudad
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
                CargarCiudadesPaises();

                chkMostrarClientes.Checked = true;
                chkMostrarProveedores.Checked = true;

                pnlResultados.Visible = false;
                pnlMensajeInicial.Visible = true;
                lblMensaje.Visible = false;
            }
        }

        private void CargarCiudadesPaises()
        {
            var ciudadesPaises =
                _clientesProveedoresBLL.ObtenerCiudadesPaisesCbo();

            cboCiudadPais.DataSource = ciudadesPaises;
            cboCiudadPais.DataTextField = "Text";
            cboCiudadPais.DataValueField = "Value";
            cboCiudadPais.DataBind();
        }
        protected override void GenerarReporte()
        {
            if (!TryObtenerFormatoReporte(out string formato))
                return;

            string ciudadPais = Request.QueryString["ciudadPais"];
            string tipo = Request.QueryString["tipo"];

            if (string.IsNullOrWhiteSpace(ciudadPais))
            {
                ResponderSolicitudInvalida(
                    "Debe seleccionar una ciudad.");

                return;
            }

            if (tipo != "DirectorioClientesProveedoresPorCiudad" &&
                tipo != "DirectorioClientesPorCiudad" &&
                tipo != "DirectorioProveedoresPorCiudad")
            {
                ResponderSolicitudInvalida(
                    "El tipo de directorio solicitado no es válido.");

                return;
            }

            var datos = _clientesProveedoresBLL
                .ObtenerClientesProveedoresPorCiudadRpt(
                    tipo,
                    ciudadPais);

            string rutaReporte = Server.MapPath(
                "~/Reportes/ClientesProveedores/RptClientesyProveedoresDirectorioxCiudad.rdlc");

            string ciudad = ciudadPais == "00000"
                ? "Todas las ciudades"
                : $"Ciudad: {ciudadPais}";

            string tituloDirectorio;

            switch (tipo)
            {
                case "DirectorioClientesPorCiudad":
                    tituloDirectorio =
                        "Reporte directorio de clientes por ciudad";
                    break;

                case "DirectorioProveedoresPorCiudad":
                    tituloDirectorio =
                        "Reporte directorio de proveedores por ciudad";
                    break;

                default:
                    tituloDirectorio =
                        "Reporte directorio de clientes y proveedores por ciudad";
                    break;
            }

            string titulo = $"» {tituloDirectorio} [ {ciudad} ] «";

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
                "DirectorioClientesProveedoresPorCiudad");
        }
        private string ObtenerTipoReporte()
        {
            if (chkMostrarClientes.Checked &&
                chkMostrarProveedores.Checked)
            {
                return "DirectorioClientesProveedoresPorCiudad";
            }

            if (chkMostrarClientes.Checked)
            {
                return "DirectorioClientesPorCiudad";
            }

            if (chkMostrarProveedores.Checked)
            {
                return "DirectorioProveedoresPorCiudad";
            }

            return "DirectorioClientesProveedoresPorCiudad";
        }

        private string ObtenerTituloDirectorio()
        {
            if (chkMostrarClientes.Checked &&
                chkMostrarProveedores.Checked)
            {
                return "Reporte directorio de clientes y proveedores por ciudad";
            }

            if (chkMostrarClientes.Checked)
            {
                return "Reporte directorio de clientes por ciudad";
            }

            if (chkMostrarProveedores.Checked)
            {
                return "Reporte directorio de proveedores por ciudad";
            }

            return "Reporte directorio de clientes y proveedores por ciudad";
        }
        protected void btnAplicar_Click(object sender, EventArgs e)
        {
            lblMensaje.Visible = false;
            pnlResultados.Visible = false;
            pnlMensajeInicial.Visible = false;

            // Validar que se haya seleccionado una ciudad.
            if (cboCiudadPais.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(cboCiudadPais.SelectedValue))
            {
                lblMensaje.Text = "Seleccione una ciudad para generar el reporte.";
                lblMensaje.Visible = true;
                pnlMensajeInicial.Visible = true;
                return;
            }

            // Validar que se haya seleccionado al menos un tipo de registro.
            if (!chkMostrarClientes.Checked && !chkMostrarProveedores.Checked)
            {
                lblMensaje.Text = "Seleccione clientes, proveedores o ambos.";
                lblMensaje.Visible = true;
                pnlMensajeInicial.Visible = true;
                return;
            }

            string ciudadPais = cboCiudadPais.SelectedValue;
            string tipo = ObtenerTipoReporte();

            // Actualizar el título según los filtros seleccionados.
            lblTituloDirectorio.Text = ObtenerTituloDirectorio();

            // Preparar las URL del reporte.
            string parametros =
                "?ciudadPais=" + Server.UrlEncode(ciudadPais) +
                "&tipo=" + Server.UrlEncode(tipo);

            string urlBase = ResolveUrl(
                "~/ClientesProveedores/RptDirectorioClientesProveedoresPorCiudad.aspx");

            visorReporte.Attributes["data-report-src"] =
                urlBase + parametros + "&formato=PDF";

            lnkExcel.NavigateUrl =
                urlBase + parametros + "&formato=EXCEL";

            lnkWord.NavigateUrl =
                urlBase + parametros + "&formato=WORD";

            pnlResultados.Visible = true;
        }
    }
}