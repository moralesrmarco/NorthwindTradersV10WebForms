using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Categorias
{
    public partial class GestionDeCategorias : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Categorias;

        private ICategoriaBLL _categoriaBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _categoriaBLL = container.Resolve<ICategoriaBLL>();

            ConfigurarPaginacion(
                paginacionSuperior,
                paginacionInferior,
                Paginacion_PageChanged);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["pagina"] != null)
                {
                    RestaurarEstadoBusqueda();
                }
                else
                {
                    CargarCategorias(1);
                }
            }
        }

        protected void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            SincronizarPaginacion(pageIndex);

            CargarCategorias(pageIndex);
        }

        private void CargarCategorias(int pageIndex)
        {
            LimpiarMensajeBusqueda();

            int? idIni = null;
            int? idFin = null;
            int valor;

            if (!string.IsNullOrWhiteSpace(txtIdIni.Text))
            {
                if (!int.TryParse(txtIdIni.Text.Trim(), out valor))
                {
                    MostrarMensajeBusqueda(
                        "El ID inicial debe ser un número entero válido.");
                    return;
                }

                idIni = valor;
            }

            if (!string.IsNullOrWhiteSpace(txtIdFin.Text))
            {
                if (!int.TryParse(txtIdFin.Text.Trim(), out valor))
                {
                    MostrarMensajeBusqueda(
                        "El ID final debe ser un número entero válido.");
                    return;
                }

                idFin = valor;
            }

            // Validar que ambos IDs estén proporcionados.
            if (idIni.HasValue != idFin.HasValue)
            {
                MostrarMensajeBusqueda(
                    "Debe proporcionar tanto el ID inicial como el ID final.");
                return;
            }

            // Validar que ambos IDs sean mayores que cero.
            if ((idIni.HasValue && idIni.Value <= 0) ||
                (idFin.HasValue && idFin.Value <= 0))
            {
                MostrarMensajeBusqueda(
                    "Los IDs deben ser números enteros mayores que cero.");
                return;
            }

            // Validar que el ID inicial no sea mayor que el final.
            if (idIni.HasValue && idIni.Value > idFin.Value)
            {
                MostrarMensajeBusqueda(
                    "El ID inicial no puede ser mayor que el ID final.");
                return;
            }

            CategoriasBuscarDto filtro = new CategoriasBuscarDto
            {
                IdIni = idIni,
                IdFin = idFin,
                CategoryName = txtCategoryName.Text.Trim()
            };

            var resultado =
                _categoriaBLL.ObtenerCategoriasPaginadosConBusqueda(
                    pageIndex,
                    PageSize,
                    filtro);

            gvCategorias.DataSource = resultado.Categorias;
            gvCategorias.DataBind();

            ActualizarPaginacion(
                resultado.PageIndex,
                resultado.TotalRegistros);
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarCategorias(1);
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdIni.Text = string.Empty;
            txtIdFin.Text = string.Empty;
            txtCategoryName.Text = string.Empty;

            CargarCategorias(1);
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

        protected void gvCategorias_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            int categoriaId = Convert.ToInt32(e.CommandArgument);

            string returnUrl = ConstruirUrlRetorno();

            switch (e.CommandName)
            {
                case "Consultar":

                    Response.Redirect("~/Categorias/Consultar.aspx?id="
                        + categoriaId
                        + "&returnUrl="
                        + Server.UrlEncode(returnUrl));
                    break;

                case "Editar":

                    Response.Redirect("~/Categorias/Editar.aspx?id="
                        + categoriaId
                        + "&returnUrl="
                        + Server.UrlEncode(returnUrl));
                    break;

                case "Eliminar":

                    Response.Redirect("~/Categorias/Eliminar.aspx?id="
                        + categoriaId
                        + "&returnUrl="
                        + Server.UrlEncode(returnUrl));
                    break;
            }
        }

        protected void btnNuevaCategoria_Click(object sender, EventArgs e)
        {
            string returnUrl = ConstruirUrlRetorno();

            Response.Redirect("~/Categorias/Insertar.aspx?returnUrl="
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
            parametros["categoryName"] = txtCategoryName.Text;

            return ResolveUrl("~/Categorias/GestionDeCategorias.aspx")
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

            txtCategoryName.Text =
                Request.QueryString["categoryName"] ?? string.Empty;

            CargarCategorias(estado.Pagina);
        }
    }
}
