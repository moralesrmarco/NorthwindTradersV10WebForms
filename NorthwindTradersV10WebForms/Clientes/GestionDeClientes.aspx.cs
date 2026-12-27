using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Clientes
{
    public partial class GestionDeClientes : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Clientes;

        private IClienteBLL _clienteBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _clienteBLL = container.Resolve<IClienteBLL>();

            ConfigurarPaginacion(
                paginacionSuperior,
                paginacionInferior,
                Paginacion_PageChanged);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarPaises();

                if (Request.QueryString["pagina"] != null)
                {
                    RestaurarEstadoBusqueda();
                }
                else
                {
                    CargarClientes(1);
                }
            }
        }

        private void CargarPaises()
        {
            ddlCountry.DataSource = _clienteBLL.ObtenerClientesPaisesConTodosCbo();
            ddlCountry.DataTextField = "Text";
            ddlCountry.DataValueField = "Value";
            ddlCountry.DataBind();
        }

        protected void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            SincronizarPaginacion(pageIndex);

            CargarClientes(pageIndex);
        }

        private void CargarClientes(int pageIndex)
        {
            LimpiarMensajeBusqueda();

            ClientesBuscarDto filtro = new ClientesBuscarDto
            {
                CustomerID = txtCustomerID.Text.Trim(),
                CompanyName = txtCompanyName.Text.Trim(),
                ContactName = txtContactName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                City = txtCity.Text.Trim(),
                Region = txtRegion.Text.Trim(),
                PostalCode = txtPostalCode.Text.Trim(),
                Country = ddlCountry.SelectedValue,
                Phone = txtPhone.Text.Trim(),
                Fax = txtFax.Text.Trim()
            };

            ClientePaginadoDto resultado =
                _clienteBLL.ObtenerClientesPaginadosConBusqueda(
                    pageIndex,
                    PageSize,
                    filtro);

            gvClientes.DataSource = resultado.Clientes;
            gvClientes.DataBind();

            ActualizarPaginacion(
                resultado.PageIndex,
                resultado.TotalRegistros);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarClientes(1);
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCustomerID.Text = string.Empty;
            txtCompanyName.Text = string.Empty;
            txtContactName.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtRegion.Text = string.Empty;
            txtPostalCode.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtFax.Text = string.Empty;

            if (ddlCountry.Items.Count > 0)
                ddlCountry.SelectedIndex = 0;

            CargarClientes(1);
        }

        private void MostrarMensajeBusqueda(string mensaje)
        {
            litMensajeBusqueda.Text = Server.HtmlEncode(mensaje);
            divMensajeBusqueda.Visible = true;
        }

        private void LimpiarMensajeBusqueda()
        {
            litMensajeBusqueda.Text = string.Empty;
            divMensajeBusqueda.Visible = false;
        }

        protected void gvClientes_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            string customerID = Convert.ToString(e.CommandArgument);

            string returnUrl = ConstruirUrlRetorno();

            switch (e.CommandName)
            {
                case "Consultar":
                    Response.Redirect(
                        "~/Clientes/Consultar.aspx?id="
                        + Server.UrlEncode(customerID)
                        + "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;

                case "Editar":
                    Response.Redirect(
                        "~/Clientes/Editar.aspx?id="
                        + Server.UrlEncode(customerID)
                        + "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;

                case "Eliminar":
                    Response.Redirect(
                        "~/Clientes/Eliminar.aspx?id="
                        + Server.UrlEncode(customerID)
                        + "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;
            }
        }

        protected void btnNuevoCliente_Click(object sender, EventArgs e)
        {
            string returnUrl = ConstruirUrlRetorno();

            Response.Redirect(
                "~/Clientes/Insertar.aspx?returnUrl="
                + Server.UrlEncode(returnUrl));
        }

        private string ConstruirUrlRetorno()
        {
            var parametros = EstadoBusquedaHelper.ConstruirParametros(
                paginacionSuperior.PageIndex,
                hfPanelBusquedaAbierto.Value == "true",
                hfBusquedaRealizada.Value == "true");

            parametros["customerID"] = txtCustomerID.Text;
            parametros["companyName"] = txtCompanyName.Text;
            parametros["contactName"] = txtContactName.Text;
            parametros["address"] = txtAddress.Text;
            parametros["city"] = txtCity.Text;
            parametros["region"] = txtRegion.Text;
            parametros["postalCode"] = txtPostalCode.Text;
            parametros["country"] = ddlCountry.SelectedValue;
            parametros["phone"] = txtPhone.Text;
            parametros["fax"] = txtFax.Text;

            return ResolveUrl("~/Clientes/GestionDeClientes.aspx")
                + "?" + parametros.ToString();
        }

        private void RestaurarEstadoBusqueda()
        {
            EstadoBusqueda estado =
                EstadoBusquedaHelper.ObtenerEstado(Request.QueryString);

            hfPanelBusquedaAbierto.Value =
                estado.PanelAbierto.ToString().ToLowerInvariant();

            hfBusquedaRealizada.Value =
                estado.BusquedaRealizada.ToString().ToLowerInvariant();

            txtCustomerID.Text =
                Request.QueryString["customerID"] ?? string.Empty;

            txtCompanyName.Text =
                Request.QueryString["companyName"] ?? string.Empty;

            txtContactName.Text =
                Request.QueryString["contactName"] ?? string.Empty;

            txtAddress.Text =
                Request.QueryString["address"] ?? string.Empty;

            txtCity.Text =
                Request.QueryString["city"] ?? string.Empty;

            txtRegion.Text =
                Request.QueryString["region"] ?? string.Empty;

            txtPostalCode.Text =
                Request.QueryString["postalCode"] ?? string.Empty;

            txtPhone.Text =
                Request.QueryString["phone"] ?? string.Empty;

            txtFax.Text =
                Request.QueryString["fax"] ?? string.Empty;

            string country = Request.QueryString["country"];

            if (!string.IsNullOrWhiteSpace(country))
            {
                ListItem item = ddlCountry.Items.FindByValue(country);

                if (item != null)
                    ddlCountry.SelectedValue = country;
            }

            CargarClientes(estado.Pagina);
        }
    }
}
