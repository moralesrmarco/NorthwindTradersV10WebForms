using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class GestionDeProductos : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Productos;

        private IProductoBLL _productoBLL;
        private ICategoriaBLL _categoriaBLL;
        private IProveedorBLL _proveedorBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _productoBLL = container.Resolve<IProductoBLL>();
            _categoriaBLL = container.Resolve<ICategoriaBLL>();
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
                CargarCategorias();
                CargarProveedores();

                if (Request.QueryString["pagina"] != null)
                    RestaurarEstadoBusqueda();
                else
                    CargarProductos(1);
            }
        }

        private void CargarCategorias()
        {
            ddlCategoria.DataSource =
                _categoriaBLL.ObtenerCategoriasSinSeleccioneCbo();

            ddlCategoria.DataTextField = "Text";
            ddlCategoria.DataValueField = "Value";
            ddlCategoria.DataBind();
        }

        private void CargarProveedores()
        {
            ddlProveedor.DataSource =
                _proveedorBLL.ObtenerProveedoresSinSeleccioneCbo();

            ddlProveedor.DataTextField = "Text";
            ddlProveedor.DataValueField = "Value";
            ddlProveedor.DataBind();
        }

        protected void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            SincronizarPaginacion(pageIndex);
            CargarProductos(pageIndex);
        }

        private void CargarProductos(int pageIndex)
        {
            LimpiarMensajeBusqueda();

            ProductosBuscarDto filtro = new ProductosBuscarDto
            {
                IdIni = ObtenerId(txtIdIni.Text),
                IdFin = ObtenerId(txtIdFin.Text),
                Producto = txtProducto.Text.Trim(),
                Categoria = ObtenerId(ddlCategoria.SelectedValue),
                Proveedor = ObtenerId(ddlProveedor.SelectedValue)
            };

            ProductoPaginadoDto resultado =
                _productoBLL.ObtenerProductosPaginadosConBusqueda(
                    pageIndex,
                    PageSize,
                    filtro);

            gvProductos.DataSource = resultado.Productos;
            gvProductos.DataBind();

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
            hfPanelBusquedaAbierto.Value = "true";
            hfBusquedaRealizada.Value = "true";

            CargarProductos(1);
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdIni.Text = string.Empty;
            txtIdFin.Text = string.Empty;
            txtProducto.Text = string.Empty;

            if (ddlCategoria.Items.Count > 0)
                ddlCategoria.SelectedIndex = 0;

            if (ddlProveedor.Items.Count > 0)
                ddlProveedor.SelectedIndex = 0;

            hfPanelBusquedaAbierto.Value = "true";
            hfBusquedaRealizada.Value = "false";

            CargarProductos(1);
        }

        private void LimpiarMensajeBusqueda()
        {
            litMensajeBusqueda.Text = string.Empty;
            divMensajeBusqueda.Visible = false;
        }

        private void MostrarMensajeBusqueda(string mensaje)
        {
            litMensajeBusqueda.Text = Server.HtmlEncode(mensaje);
            divMensajeBusqueda.Visible = true;
        }

        protected void gvProductos_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            string productID = Convert.ToString(e.CommandArgument);
            string returnUrl = ConstruirUrlRetorno();

            switch (e.CommandName)
            {
                case "Consultar":
                    Response.Redirect(
                        "~/Productos/Consultar.aspx?id="
                        + Server.UrlEncode(productID)
                        + "&returnUrl="
                        + Server.UrlEncode(returnUrl));
                    break;

                case "Editar":
                    Response.Redirect(
                        "~/Productos/Editar.aspx?id="
                        + Server.UrlEncode(productID)
                        + "&returnUrl="
                        + Server.UrlEncode(returnUrl));
                    break;

                case "Eliminar":
                    Response.Redirect(
                        "~/Productos/Eliminar.aspx?id="
                        + Server.UrlEncode(productID)
                        + "&returnUrl="
                        + Server.UrlEncode(returnUrl));
                    break;
            }
        }

        protected void btnNuevoProducto_Click(object sender, EventArgs e)
        {
            string returnUrl = ConstruirUrlRetorno();

            Response.Redirect(
                "~/Productos/Insertar.aspx?returnUrl="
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
            parametros["producto"] = txtProducto.Text;
            parametros["categoria"] = ddlCategoria.SelectedValue;
            parametros["proveedor"] = ddlProveedor.SelectedValue;

            return ResolveUrl("~/Productos/GestionDeProductos.aspx")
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

            txtIdIni.Text = Request.QueryString["idIni"] ?? string.Empty;
            txtIdFin.Text = Request.QueryString["idFin"] ?? string.Empty;
            txtProducto.Text = Request.QueryString["producto"] ?? string.Empty;

            string categoria = Request.QueryString["categoria"];

            if (!string.IsNullOrWhiteSpace(categoria))
            {
                ListItem item =
                    ddlCategoria.Items.FindByValue(categoria);

                if (item != null)
                    ddlCategoria.SelectedValue = categoria;
            }

            string proveedor = Request.QueryString["proveedor"];

            if (!string.IsNullOrWhiteSpace(proveedor))
            {
                ListItem item =
                    ddlProveedor.Items.FindByValue(proveedor);

                if (item != null)
                    ddlProveedor.SelectedValue = proveedor;
            }

            CargarProductos(estado.Pagina);
        }
    }
}
