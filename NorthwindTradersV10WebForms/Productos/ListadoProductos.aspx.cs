using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Collections.Generic;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class ListadoProductos : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Productos;
        private IProductoBLL _productoBLL;
        private ICategoriaBLL _categoriaBLL;
        private IProveedorBLL _proveedorBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            var container = (IUnityContainer)Application["UnityContainer"];

            _productoBLL = container.Resolve<IProductoBLL>();
            _categoriaBLL = container.Resolve<ICategoriaBLL>();
            _proveedorBLL = container.Resolve<IProveedorBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCombos();

                ddlOrdenadoPor.SelectedValue = "ProductID";
                ddlAscDesc.SelectedValue = "DESC";

                hfPanelBusquedaAbierto.Value = "false";
                hfBusquedaRealizada.Value = "false";

                CargarProductos();
            }
        }

        private void CargarCombos()
        {
            // Categorías
            ddlCategoria.DataSource =
                _categoriaBLL.ObtenerCategoriasConTodasCbo();

            ddlCategoria.DataTextField = "Text";
            ddlCategoria.DataValueField = "Value";
            ddlCategoria.DataBind();

            // Proveedores
            ddlProveedor.DataSource =
                _proveedorBLL.ObtenerProveedoresConTodosCbo();

            ddlProveedor.DataTextField = "Text";
            ddlProveedor.DataValueField = "Value";
            ddlProveedor.DataBind();
        }

        private void CargarProductos()
        {
            ProductosBuscarDto criterios = ObtenerCriteriosBusqueda();

            List<ProductoDto> productos =
                _productoBLL.ObtenerProductosRpt(criterios);

            gvProductos.DataSource = productos;
            gvProductos.DataBind();

            lblTotalRegistros.Text =
                productos.Count == 1
                    ? "1 producto"
                    : productos.Count + " productos";
        }

        private ProductosBuscarDto ObtenerCriteriosBusqueda()
        {
            return new ProductosBuscarDto
            {
                IdIni = ObtenerId(txtIdIni.Text),
                IdFin = ObtenerId(txtIdFin.Text),

                Producto = txtProducto.Text.Trim(),

                Categoria = ObtenerId(ddlCategoria.SelectedValue) ?? 0,
                Proveedor = ObtenerId(ddlProveedor.SelectedValue) ?? 0,

                OrdenadoPor = ddlOrdenadoPor.SelectedValue,
                AscDesc = ddlAscDesc.SelectedValue
            };
        }

        private int? ObtenerId(string valor)
        {
            int id;

            if (int.TryParse(valor, out id) && id > 0)
                return id;

            return null;
        }

        private bool ValidarRangoIds()
        {
            string idInicial = txtIdIni.Text.Trim();
            string idFinal = txtIdFin.Text.Trim();

            // Si ambos están vacíos, no hay rango que validar.
            if (string.IsNullOrWhiteSpace(idInicial) &&
                string.IsNullOrWhiteSpace(idFinal))
            {
                return true;
            }

            // El procedimiento requiere ambos valores para aplicar el rango.
            if (string.IsNullOrWhiteSpace(idInicial) ||
                string.IsNullOrWhiteSpace(idFinal))
            {
                MostrarMensajeBusqueda(
                    "Debe proporcionar el ID inicial y el ID final."
                );

                return false;
            }

            int inicial;
            int final;

            if (!int.TryParse(idInicial, out inicial) ||
                !int.TryParse(idFinal, out final) ||
                inicial <= 0 ||
                final <= 0)
            {
                MostrarMensajeBusqueda(
                    "Los identificadores deben ser números enteros mayores que cero."
                );

                return false;
            }

            if (inicial > final)
            {
                MostrarMensajeBusqueda(
                    "El ID inicial no puede ser mayor que el ID final."
                );

                return false;
            }

            return true;
        }

        private void MostrarMensajeBusqueda(string mensaje)
        {
            litMensajeBusqueda.Text = mensaje;
            divMensajeBusqueda.Visible = true;
        }

        private void OcultarMensajeBusqueda()
        {
            litMensajeBusqueda.Text = string.Empty;
            divMensajeBusqueda.Visible = false;
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            hfPanelBusquedaAbierto.Value = "true";
            hfBusquedaRealizada.Value = "true";

            OcultarMensajeBusqueda();

            if (!ValidarRangoIds())
                return;

            CargarProductos();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdIni.Text = string.Empty;
            txtIdFin.Text = string.Empty;
            txtProducto.Text = string.Empty;

            ddlCategoria.SelectedIndex = 0;
            ddlProveedor.SelectedIndex = 0;

            ddlOrdenadoPor.SelectedValue = "ProductID";
            ddlAscDesc.SelectedValue = "DESC";

            hfPanelBusquedaAbierto.Value = "true";
            hfBusquedaRealizada.Value = "false";

            OcultarMensajeBusqueda();

            CargarProductos();
        }
    }
}