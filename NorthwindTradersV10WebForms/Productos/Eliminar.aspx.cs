using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class Eliminar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Productos;

        private IProductoBLL _productoBLL;

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }

        protected int? ProductIDActual
        {
            get { return ViewState["ProductIDActual"] as int?; }
            set { ViewState["ProductIDActual"] = value; }
        }

        protected byte[] RowVersionProducto
        {
            get { return ViewState["RowVersionProducto"] as byte[]; }
            set { ViewState["RowVersionProducto"] = value; }
        }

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
                hlVolver.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Productos/GestionDeProductos.aspx"));

                ReturnUrl = hlVolver.NavigateUrl;

                int id;

                if (!int.TryParse(Request.QueryString["id"], out id) ||
                    id <= 0)
                {
                    MostrarMensaje(
                        "El identificador del producto no es válido.");

                    BloquearEliminacion();
                    return;
                }

                Producto productoActual =
                    _productoBLL.ObtenerProductoPorId(id);

                if (productoActual == null)
                {
                    MostrarMensajeProducto();
                    BloquearEliminacion();
                    return;
                }

                if (productoActual.RowVersion == null ||
                    productoActual.RowVersion.Length != 8)
                {
                    MostrarMensaje(
                        "No fue posible recuperar la versión original del producto.");

                    BloquearEliminacion();
                    return;
                }

                ProductIDActual = productoActual.ProductID;
                RowVersionProducto = productoActual.RowVersion;

                CargarProducto(productoActual);
            }
        }

        private void CargarProducto(Producto producto)
        {
            txtProductID.Text = producto.ProductID.ToString();
            txtProductName.Text = producto.ProductName;
            txtCategoria.Text = producto.Categoria?.CategoryName;
            txtProveedor.Text = producto.Proveedor?.CompanyName;
            txtQuantityPerUnit.Text = producto.QuantityPerUnit;

            txtUnitPrice.Text =
                producto.UnitPrice?.ToString("N2") ?? string.Empty;

            txtUnitsInStock.Text =
                producto.UnitsInStock?.ToString("N0") ?? string.Empty;

            txtUnitsOnOrder.Text =
                producto.UnitsOnOrder?.ToString("N0") ?? string.Empty;

            txtReorderLevel.Text =
                producto.ReorderLevel?.ToString("N0") ?? string.Empty;

            lblProductID.Text = producto.ProductID.ToString();

            lblProductName.Text =
                Server.HtmlEncode(producto.ProductName);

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

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!ProductIDActual.HasValue ||
                ProductIDActual.Value <= 0)
            {
                MostrarMensaje(
                    "No fue posible recuperar el identificador original del producto.");

                BloquearEliminacion();
                return;
            }

            if (RowVersionProducto == null ||
                RowVersionProducto.Length != 8)
            {
                MostrarMensaje(
                    "No fue posible recuperar la versión original del producto.");

                BloquearEliminacion();
                return;
            }

            Producto producto = new Producto
            {
                ProductID = ProductIDActual.Value,
                RowVersion = RowVersionProducto
            };

            ResultadoOperacion resultado =
                _productoBLL.Eliminar(producto);

            if (resultado.Exito)
            {
                string script =
                    "window.location.href = '" +
                    HttpUtility.JavaScriptStringEncode(ReturnUrl) +
                    "';";

                ScriptManager.RegisterStartupScript(
                    upEliminarProducto,
                    upEliminarProducto.GetType(),
                    "Redireccionar",
                    script,
                    true);

                return;
            }

            MostrarMensaje(
                "<p>El producto con ID: <strong>" +
                Server.HtmlEncode(ProductIDActual.Value.ToString()) +
                "</strong> - Nombre de producto: <strong>" +
                Server.HtmlEncode(txtProductName.Text) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEliminacion();
        }

        private void MostrarMensajeProducto()
        {
            ProductIDActual = null;
            RowVersionProducto = null;

            MostrarMensaje(
                "<p><strong>Producto no encontrado</strong></p>" +
                StringsCommons.Nefep);
        }

        private void MostrarMensaje(string mensaje)
        {
            pnlMensaje.Visible = true;
            litMensaje.Text = mensaje;
        }

        private void BloquearEliminacion()
        {
            btnEliminar.Enabled = false;
            btnEliminar.CssClass =
                "btn btn-outline-danger btn-sm me-1 disabled";
        }
    }
}
