using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class Insertar : PaginaBase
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
                CargarCategorias();
                CargarProveedores();
            }
            string returnUrl = Request.QueryString["returnUrl"];
            lnkCancelar.NavigateUrl =
                NavegacionHelper.ObtenerReturnUrl(
                    Request,
                    ResolveUrl("~/Productos/GestionDeProductos.aspx"));
        }
        private void CargarCategorias()
        {
            ddlCategoria.DataSource = _categoriaBLL.ObtenerCategoriasCbo();
            ddlCategoria.DataValueField = "Value";
            ddlCategoria.DataTextField = "Text";
            ddlCategoria.DataBind();
        }
        private void CargarProveedores()
        {
            ddlProveedor.DataSource = _proveedorBLL.ObtenerProveedoresCbo();
            ddlProveedor.DataValueField = "Value";
            ddlProveedor.DataTextField = "Text";
            ddlProveedor.DataBind();
        }
        protected void btnInsertar_Click(object sender, EventArgs e)
        {
            pnlMensajeError.Visible = false;
            Page.Validate("vgProducto");
            if (!Page.IsValid)
                return;
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MostrarError("Ingrese el nombre del producto");
                return;
            }
            if (txtProductName.Text.Length > 40)
            {
                MostrarError("El nombre del producto no puede exceder de 40 carácteres");
                return;
            }
            int categoria;
            if (!int.TryParse(ddlCategoria.SelectedValue, out categoria))
            {
                MostrarError("Seleccione la categoría");
                return;
            }
            int proveedor;
            if (!int.TryParse(ddlProveedor.SelectedValue, out proveedor))
            {
                MostrarError("Seleccione el proveedor");
                return;
            }
            if (txtQuantityPerUnit.Text.Length > 20)
            {
                MostrarError("La cantidad por unidad no puede exceder de 20 carácteres");
                return;
            }
            decimal precio;
            if (!decimal.TryParse(txtUnitPrice.Text, out precio) || precio < (decimal)0.01)
            {
                MostrarError("Ingrese un número valido en el precio, del 0.01 en adelante");
                return;
            }
            if (precio != decimal.Round(precio, 2))
            {
                MostrarError("El precio debe tener como máximo dos decimales");
                return;
            }
            short unidadesEnStock;
            if (!short.TryParse(txtUnitsInStock.Text, out unidadesEnStock) || unidadesEnStock <= 0)
            {
                MostrarError("Ingrese un número entero valido en las unidades en stock, del 1 al 32,767");
                return;
            }
            if (!string.IsNullOrWhiteSpace(txtUnitsOnOrder.Text))
            {
                short unidadesEnOrden;
                if (!short.TryParse(txtUnitsOnOrder.Text, out unidadesEnOrden) || unidadesEnOrden < 0)
                {
                    MostrarError("Ingrese un número entero valido en las unidades en orden, del 0 al 32,767");
                    return;
                }
            }
            if (!string.IsNullOrWhiteSpace(txtReorderLevel.Text))
            {
                short nivelDeReorden;
                if (!short.TryParse(txtReorderLevel.Text, out nivelDeReorden) || nivelDeReorden < 0)
                {
                    MostrarError("Ingrese un número entero valido en el nivel de reorden,  del 0 al 32,767");
                    return;
                }
            }
            var producto = new Producto
            {
                ProductName = txtProductName.Text.Trim(),
                Proveedor = new Proveedor()
                {
                    SupplierID = Convert.ToInt32(ddlProveedor.SelectedValue)
                },
                Categoria = new Categoria()
                {
                    CategoryID = Convert.ToInt32(ddlCategoria.SelectedValue)
                },
                QuantityPerUnit = txtQuantityPerUnit.Text.Trim(),
                UnitPrice = string.IsNullOrWhiteSpace(txtUnitPrice.Text) ? (decimal?)null : decimal.Parse(txtUnitPrice.Text),
                UnitsInStock = string.IsNullOrWhiteSpace(txtUnitsInStock.Text) ? (short?)null : short.Parse(txtUnitsInStock.Text),
                UnitsOnOrder = string.IsNullOrWhiteSpace(txtUnitsOnOrder.Text) ? (short?)null : short.Parse(txtUnitsOnOrder.Text),
                ReorderLevel = string.IsNullOrWhiteSpace(txtReorderLevel.Text) ? (short?)null : short.Parse(txtReorderLevel.Text),
                Discontinued = chkEstatus.Checked
            };
            var resultado = _productoBLL.Insertar(producto);
            if (!resultado.Exito)
            {
                MostrarError(resultado.Mensaje);
                BloquearInsercion();
                return;
            }
            string urlRetorno = NavegacionHelper.ObtenerReturnUrl(
                Request,
                ResolveUrl("~/Productos/GestionDeProductos.aspx"));
            Response.Redirect(urlRetorno);
        }
        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }
        private void BloquearInsercion()
        {
            btnInsertar.Enabled = false;
            btnInsertar.CssClass = "btn btn-outline-success btn-sm me-1 disabled";
        }
    }
}