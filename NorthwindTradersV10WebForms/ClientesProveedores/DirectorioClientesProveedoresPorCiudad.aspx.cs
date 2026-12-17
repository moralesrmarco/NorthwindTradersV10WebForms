using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.ClientesProveedores
{
    public partial class DirectorioClientesProveedoresPorCiudad : PaginaBaseConPaginacion
    {
        private IClientesProveedoresBLL _clientesProveedoresBLL;
        protected override int[] PermisosPermitidos =>
            new[] { Permisos.Clientes, Permisos.Proveedores };

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);

            paginacionSuperior.PageChanged += Paginacion_PageChanged;
            paginacionInferior.PageChanged += Paginacion_PageChanged;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            var container = (IUnityContainer)Application["UnityContainer"];

            _clientesProveedoresBLL =
                container.Resolve<IClientesProveedoresBLL>();

            if (!IsPostBack)
            {
                CargarCiudadesPaises();

                paginacionSuperior.PageIndex = 1;
                paginacionInferior.PageIndex = 1;

                pnlInicial.Visible = true;
                pnlResultados.Visible = false;
                pnlMensaje.Visible = false;
            }
        }

        private void CargarCiudadesPaises()
        {
            var ciudadesPaises =
                _clientesProveedoresBLL.ObtenerCiudadesPaisesCbo();

            ddlCiudadPais.DataSource = ciudadesPaises;
            ddlCiudadPais.DataTextField = "Text";
            ddlCiudadPais.DataValueField = "Value";
            ddlCiudadPais.DataBind();
        }

        protected void btnAplicar_Click(object sender, EventArgs e)
        {
            paginacionSuperior.PageIndex = 1;
            paginacionInferior.PageIndex = 1;

            CargarDirectorio();
        }

        private void Paginacion_PageChanged(object sender, EventArgs e)
        {
            Paginacion paginacion = sender as Paginacion;

            if (paginacion == null)
                return;

            paginacionSuperior.PageIndex = paginacion.PageIndex;
            paginacionInferior.PageIndex = paginacion.PageIndex;

            CargarDirectorio();
        }

        private void CargarDirectorio()
        {
            pnlInicial.Visible = false;
            pnlMensaje.Visible = false;
            pnlResultados.Visible = false;

            // Validar ciudad y país.
            if (string.IsNullOrWhiteSpace(ddlCiudadPais.SelectedValue))
            {
                MostrarMensaje(
                    "Seleccione una ciudad y país para realizar la consulta.");

                return;
            }

            // Validar tipo de registros.
            if (!chkMostrarClientes.Checked &&
                !chkMostrarProveedores.Checked)
            {
                MostrarMensaje(
                    "Seleccione al menos un tipo de registro para realizar la consulta.");

                return;
            }

            string tipo;

            if (chkMostrarClientes.Checked &&
                chkMostrarProveedores.Checked)
            {
                tipo = "DirectorioClientesProveedores";
            }
            else if (chkMostrarClientes.Checked)
            {
                tipo = "DirectorioClientes";
            }
            else
            {
                tipo = "DirectorioProveedores";
            }

            ClientesProveedoresPaginadoDto resultado =
                _clientesProveedoresBLL.ObtenerClientesProveedoresPorCiudadPaginados(
                    tipo,
                    ddlCiudadPais.SelectedValue,
                    paginacionSuperior.PageIndex,
                    PageSize);

            paginacionSuperior.PageIndex = resultado.PageIndex;
            paginacionInferior.PageIndex = resultado.PageIndex;

            int totalPaginas = resultado.TotalRegistros == 0
                ? 1
                : (int)Math.Ceiling(
                    resultado.TotalRegistros / (double)PageSize);

            paginacionSuperior.TotalRegistros = resultado.TotalRegistros;
            paginacionInferior.TotalRegistros = resultado.TotalRegistros;

            paginacionSuperior.TotalPages = totalPaginas;
            paginacionInferior.TotalPages = totalPaginas;

            paginacionSuperior.ActualizarPaginacion();
            paginacionInferior.ActualizarPaginacion();

            rptClientesProveedores.DataSource =
                resultado.ClientesProveedores;

            rptClientesProveedores.DataBind();

            if (resultado.TotalRegistros == 0)
            {
                lblMensajeResultados.Text =
                    "No se encontraron registros para los criterios seleccionados.";
            }
            else
            {
                lblMensajeResultados.Text =
                    $"Total de registros: {resultado.TotalRegistros} | " +
                    $"Clientes: {resultado.TotalClientes} | " +
                    $"Proveedores: {resultado.TotalProveedores}";
            }

            pnlResultados.Visible = true;

            upDirectorio.Update();
        }

        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = mensaje;
            pnlMensaje.CssClass = "alert alert-warning";
            pnlMensaje.Visible = true;

            pnlResultados.Visible = false;

            upDirectorio.Update();
        }
    }
}
