using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class Consultar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Productos;

        private IProductoBLL _productoBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _productoBLL = container.Resolve<IProductoBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProducto();
            }
        }

        private void CargarProducto()
        {
            int id;

            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                MostrarMensaje("El identificador del producto no es válido.");
                return;
            }

            Producto producto = _productoBLL.ObtenerProductoPorId(id);

            if (producto == null)
            {
                MostrarMensaje(
                    "<p><strong>Producto no encontrado</strong></p>" +
                    StringsCommons.Nefep);

                return;
            }

            txtProductID.Text = producto.ProductID.ToString();
            txtProductName.Text = producto.ProductName;
            txtCategoria.Text = producto.Categoria?.CategoryName;
            txtProveedor.Text = producto.Proveedor?.CompanyName;
            txtQuantityPerUnit.Text = producto.QuantityPerUnit;

            txtUnitPrice.Text = producto.UnitPrice?.ToString("N2") ?? string.Empty;

            txtUnitsInStock.Text =
                producto.UnitsInStock?.ToString("N0") ?? string.Empty;

            txtUnitsOnOrder.Text =
                producto.UnitsOnOrder?.ToString("N0") ?? string.Empty;

            txtReorderLevel.Text =
                producto.ReorderLevel?.ToString("N0") ?? string.Empty;

            if (producto.Discontinued)
            {
                lblEstatus.Text = "Descontinuado";
                lblEstatus.CssClass = "badge bg-danger";
            }
            else
            {
                lblEstatus.Text = "Activo";
                lblEstatus.CssClass = "badge bg-success";
            }
        }

        private void MostrarMensaje(string mensaje)
        {
            pnlMensaje.Visible = true;
            litMensaje.Text = mensaje;
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            string returnUrl = NavegacionHelper.ObtenerReturnUrl(
                Request,
                "~/Productos/GestionDeProductos.aspx");

            hlVolver.NavigateUrl = returnUrl;
        }
    }
}
