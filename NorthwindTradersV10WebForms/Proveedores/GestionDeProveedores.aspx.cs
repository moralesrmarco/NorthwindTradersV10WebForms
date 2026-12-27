using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Proveedores
{
    public partial class GestionDeProveedores : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Proveedores;

        private IProveedorBLL _proveedorBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _proveedorBLL = container.Resolve<IProveedorBLL>();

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
                    CargarProveedores(1);
                }
            }
        }

        private void CargarPaises()
        {
            ddlCountry.DataSource =
                _proveedorBLL.ObtenerProveedoresPaisesConTodosCbo();

            ddlCountry.DataTextField = "Text";
            ddlCountry.DataValueField = "Value";
            ddlCountry.DataBind();
        }

        protected void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            SincronizarPaginacion(pageIndex);

            CargarProveedores(pageIndex);
        }

        private void CargarProveedores(int pageIndex)
        {
            LimpiarMensajeBusqueda();

            ProveedoresBuscarDto filtro = new ProveedoresBuscarDto
            {
                IdIni = ObtenerId(txtIdIni.Text),
                IdFin = ObtenerId(txtIdFin.Text),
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

            ProveedorPaginadoDto resultado =
                _proveedorBLL.ObtenerProveedoresPaginadosConBusqueda(
                    pageIndex,
                    PageSize,
                    filtro);

            gvProveedores.DataSource = resultado.Proveedores;
            gvProveedores.DataBind();

            ActualizarPaginacion(
                resultado.PageIndex,
                resultado.TotalRegistros);
        }

        private int? ObtenerId(string valor)
        {
            int id;

            if (int.TryParse(valor, out id))
                return id;

            return null;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarProveedores(1);
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdIni.Text = string.Empty;
            txtIdFin.Text = string.Empty;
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

            CargarProveedores(1);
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

        protected void gvProveedores_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            string supplierID = Convert.ToString(e.CommandArgument);

            string returnUrl = ConstruirUrlRetorno();

            switch (e.CommandName)
            {
                case "Consultar":
                    Response.Redirect(
                        "~/Proveedores/Consultar.aspx?id="
                        + Server.UrlEncode(supplierID)
                        + "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;

                case "Editar":
                    Response.Redirect(
                        "~/Proveedores/Editar.aspx?id="
                        + Server.UrlEncode(supplierID)
                        + "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;

                case "Eliminar":
                    Response.Redirect(
                        "~/Proveedores/Eliminar.aspx?id="
                        + Server.UrlEncode(supplierID)
                        + "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;
            }
        }

        protected void btnNuevoProveedor_Click(object sender, EventArgs e)
        {
            string returnUrl = ConstruirUrlRetorno();

            Response.Redirect(
                "~/Proveedores/Insertar.aspx?returnUrl="
                + Server.UrlEncode(returnUrl));
        }

        private string ConstruirUrlRetorno()
        {
            var parametros = EstadoBusquedaHelper.ConstruirParametros(
                paginacionSuperior.PageIndex,
                hfPanelBusquedaAbierto.Value == "true",
                hfBusquedaRealizada.Value == "true");

            parametros["idIni"] = txtIdIni.Text;
            parametros["idFin"] = txtIdFin.Text;
            parametros["companyName"] = txtCompanyName.Text;
            parametros["contactName"] = txtContactName.Text;
            parametros["address"] = txtAddress.Text;
            parametros["city"] = txtCity.Text;
            parametros["region"] = txtRegion.Text;
            parametros["postalCode"] = txtPostalCode.Text;
            parametros["country"] = ddlCountry.SelectedValue;
            parametros["phone"] = txtPhone.Text;
            parametros["fax"] = txtFax.Text;

            return ResolveUrl("~/Proveedores/GestionDeProveedores.aspx")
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

            txtIdIni.Text =
                Request.QueryString["idIni"] ?? string.Empty;

            txtIdFin.Text =
                Request.QueryString["idFin"] ?? string.Empty;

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

            CargarProveedores(estado.Pagina);
        }
    }
}
