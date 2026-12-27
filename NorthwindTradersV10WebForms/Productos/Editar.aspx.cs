using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Productos
{
    public partial class Editar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Productos;
        private IProductoBLL _productoBLL;
        private ICategoriaBLL _categoriaBLL;
        private IProveedorBLL _proveedorBLL;
        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }
        protected int ProductIDActual
        {
            get 
            { 
                return ViewState["ProductIDActual"] == null 
                    ? 0 
                    : (int)ViewState["ProductIDActual"]; 
            }
            set { ViewState["ProductIDActual"] = value; }
        }
        protected byte[] RowVersionProducto
        {
            get { return ViewState["RowVersionProducto"] as byte[]; }
            set { ViewState["RowVersionProducto"] = value; }
        }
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
                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Productos/GestionDeProductos.aspx"));
                ReturnUrl = lnkCancelar.NavigateUrl;
                string id = Request.QueryString["id"];
                int productId;
                if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out productId) || productId <= 0)
                {
                    MostrarError("El identificador del producto no es válido.");
                    BloquearEdicion();
                    return;
                }
                CargarCategorias();
                CargarProveedores();
                CargarProducto(productId);
            }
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
        private void CargarProducto(int productId)
        {
            Producto producto = _productoBLL.ObtenerProductoPorId(productId);
            if (producto == null)
            {
                MostrarError(
                    "<p><strong>Producto no encontrado</strong></p>" +
                    StringsCommons.Nefep);
                BloquearEdicion();
                return;
            }
            if (producto.RowVersion == null || producto.RowVersion.Length != 8)
            {
                MostrarError(
                    "No fue posible obtener la información de concurrencia del producto.");
                BloquearEdicion();
                return;
            }
            ProductIDActual = producto.ProductID;
            RowVersionProducto = producto.RowVersion;
            txtProductID.Text = producto.ProductID.ToString();
            txtProductName.Text = producto.ProductName;
            txtQuantityPerUnit.Text = producto.QuantityPerUnit;
            txtUnitPrice.Text = producto.UnitPrice?.ToString("N2") ?? string.Empty;
            txtUnitsInStock.Text = producto.UnitsInStock.ToString();
            txtUnitsOnOrder.Text = producto.UnitsOnOrder.ToString();
            txtReorderLevel.Text = producto.ReorderLevel.ToString();
            chkEstatus.Checked = producto.Discontinued;
            ddlCategoria.SelectedValue = producto.Categoria.CategoryID.ToString();
            ddlProveedor.SelectedValue = producto.Proveedor.SupplierID.ToString();
        }
        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Page.Validate("vgProducto");
            if (!Page.IsValid)
                return;
            LimpiarMensajeError();
            if (ProductIDActual <= 0 || RowVersionProducto == null || RowVersionProducto.Length != 8)
            {
                MostrarError("No fue posible recuperar el identificador original del producto. Recargue la página e intentelo nuevamente.");
                BloquearEdicion();
                return;
            }
            if (!ValidarProducto())
                return;

            Producto producto = ConstruirProducto();

            ResultadoOperacion resultado = _productoBLL.Actualizar(producto);

            if (resultado.Exito)
            {
                string urlRetorno = NavegacionHelper.ObtenerReturnUrl(
                    Request,
                    ResolveUrl("~/Productos/GestionDeProductos.aspx"));
                Response.Redirect(urlRetorno);
                return;
            }
            MostrarError(
                "<p>El producto con Id: <strong>" +
                producto.ProductID +
                "</strong> - Nombre de producto: <strong>" +
                producto.ProductName +
                "</strong>:</p>" +
                resultado.Mensaje);
            if (resultado.Codigo < 0)
                BloquearEdicion();
        }
        private bool ValidarProducto()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MostrarError("Ingrese el nombre del producto");
                return false;
            }
            if (txtProductName.Text.Length > 40)
            {
                MostrarError("El nombre del producto no puede exceder de 40 carácteres");
                return false;
            }
            int categoria;
            if (!int.TryParse(ddlCategoria.SelectedValue, out categoria))
            {
                MostrarError("Seleccione la categoría");
                return false;
            }
            int proveedor;
            if (!int.TryParse(ddlProveedor.SelectedValue, out proveedor))
            {
                MostrarError("Seleccione el proveedor");
                return false;
            }
            if (txtQuantityPerUnit.Text.Length > 20)
            {
                MostrarError("La cantidad por unidad no puede exceder de 20 carácteres");
                return false;
            }
            decimal precio;
            if (!decimal.TryParse(txtUnitPrice.Text, out precio) || precio < (decimal)0.01)
            {
                MostrarError("Ingrese un número valido en el precio, del 0.01 en adelante");
                return false;
            }
            if (precio != decimal.Round(precio, 2))
            {
                MostrarError("El precio debe tener como máximo dos decimales");
                return false;
            }
            short unidadesEnStock;
            if (!short.TryParse(txtUnitsInStock.Text, out unidadesEnStock) || unidadesEnStock <= 0)
            {
                MostrarError("Ingrese un número entero valido en las unidades en stock, del 1 al 32,767");
                return false;
            }
            if (!string.IsNullOrWhiteSpace(txtUnitsOnOrder.Text))
            {
                short unidadesEnOrden;
                if (!short.TryParse(txtUnitsOnOrder.Text, out unidadesEnOrden) || unidadesEnOrden < 0)
                {
                    MostrarError("Ingrese un número entero valido en las unidades en orden, del 0 al 32,767");
                    return false;
                }
            }
            if (!string.IsNullOrWhiteSpace(txtReorderLevel.Text))
            {
                short nivelDeReorden;
                if (!short.TryParse(txtReorderLevel.Text, out nivelDeReorden) || nivelDeReorden < 0)
                {
                    MostrarError("Ingrese un número entero valido en el nivel de reorden,  del 0 al 32,767");
                    return false;
                }
            }
            return true;
        }
        private Producto ConstruirProducto()
        {
            return new Producto
            {
                ProductID = ProductIDActual,
                ProductName = txtProductName.Text.Trim(),
                Proveedor = new Proveedor
                {
                    SupplierID = Convert.ToInt32(ddlProveedor.SelectedValue)
                },
                Categoria = new Categoria
                {
                    CategoryID = Convert.ToInt32(ddlCategoria.SelectedValue)
                },
                QuantityPerUnit = string.IsNullOrWhiteSpace(txtQuantityPerUnit.Text) ? null : txtQuantityPerUnit.Text.Trim(),
                UnitPrice = string.IsNullOrWhiteSpace(txtUnitPrice.Text) ? (decimal?)null : decimal.Parse(txtUnitPrice.Text),
                UnitsInStock = string.IsNullOrWhiteSpace(txtUnitsInStock.Text) ? (short?)null : short.Parse(txtUnitsInStock.Text),
                UnitsOnOrder = string.IsNullOrWhiteSpace(txtUnitsOnOrder.Text) ? (short?)null : short.Parse(txtUnitsOnOrder.Text),
                ReorderLevel = string.IsNullOrWhiteSpace(txtReorderLevel.Text) ? (short?)null : short.Parse(txtReorderLevel.Text),
                Discontinued = chkEstatus.Checked,
                RowVersion = RowVersionProducto
            };
        }
        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }

        private void LimpiarMensajeError()
        {
            lblMensajeError.Text = string.Empty;
            pnlMensajeError.Visible = false;
        }

        private void BloquearEdicion()
        {
            btnActualizar.Enabled = false;

            btnActualizar.CssClass =
                "btn btn-outline-success btn-sm me-1 disabled";

            txtProductID.Enabled = false;
            txtProductName.Enabled = false;
            ddlCategoria.Enabled = false;
            ddlProveedor.Enabled = false;
            txtQuantityPerUnit.Enabled = false;
            txtUnitPrice.Enabled = false;
            txtUnitsInStock.Enabled = false;
            txtUnitsOnOrder.Enabled = false;
            txtReorderLevel.Enabled = false;
            chkEstatus.Enabled = false;
        }

    }
}