using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.ClientesProveedores
{
    public partial class DirectorioClientesProveedoresPorPais
        : PaginaBaseConPaginacion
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
                CargarPaises();

                paginacionSuperior.PageIndex = 1;
                paginacionInferior.PageIndex = 1;

                pnlInicial.Visible = true;
                pnlResultados.Visible = false;
                pnlMensaje.Visible = false;
            }
        }

        private void CargarPaises()
        {
            ddlPais.DataSource = _clientesProveedoresBLL.ObtenerPaisesCbo();
            ddlPais.DataTextField = "Text";
            ddlPais.DataValueField = "Value";
            ddlPais.DataBind();
        }

        protected void btnAplicar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ddlPais.SelectedValue) ||
                (!chkMostrarClientes.Checked &&
                 !chkMostrarProveedores.Checked))
            {
                pnlMensaje.Visible = true;
                pnlInicial.Visible = false;
                pnlResultados.Visible = false;

                lblMensaje.Text =
                    "Seleccione un país y al menos un tipo de directorio.";

                return;
            }

            CargarDirectorio(1);
        }

        private void CargarDirectorio(int pageIndex)
        {
            string tipo;

            if (chkMostrarClientes.Checked &&
                chkMostrarProveedores.Checked)
            {
                tipo = "DirectorioClientesProveedoresPorPais";
            }
            else if (chkMostrarClientes.Checked)
            {
                tipo = "DirectorioClientesPorPais";
            }
            else
            {
                tipo = "DirectorioProveedoresPorPais";
            }

            var resultado =
                _clientesProveedoresBLL.ObtenerClientesProveedoresPorPaisPaginados(
                    tipo,
                    ddlPais.SelectedValue,
                    pageIndex,
                    PageSize);

            rptClientesProveedores.DataSource =
                resultado.ClientesProveedores;

            rptClientesProveedores.DataBind();

            int totalPaginas = (int)Math.Ceiling(
                (double)resultado.TotalRegistros / PageSize);

            paginacionSuperior.PageIndex = pageIndex;
            paginacionInferior.PageIndex = pageIndex;

            paginacionSuperior.TotalPages = totalPaginas;
            paginacionInferior.TotalPages = totalPaginas;

            paginacionSuperior.TotalRegistros =
                resultado.TotalRegistros;

            paginacionInferior.TotalRegistros =
                resultado.TotalRegistros;

            paginacionSuperior.ActualizarPaginacion();
            paginacionInferior.ActualizarPaginacion();

            lblMensajeResultados.Text =
                $"Total de registros: {resultado.TotalRegistros:N0} " +
                $"| Clientes: {resultado.TotalClientes:N0} " +
                $"| Proveedores: {resultado.TotalProveedores:N0}";

            pnlInicial.Visible = false;
            pnlResultados.Visible = true;
            pnlMensaje.Visible = false;
        }

        private void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            CargarDirectorio(pageIndex);
        }
    }
}
