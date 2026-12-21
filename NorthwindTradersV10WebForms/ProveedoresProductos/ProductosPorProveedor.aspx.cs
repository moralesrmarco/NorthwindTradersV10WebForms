using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.ProveedoresProductos
{
    public partial class ProductosPorProveedor : PaginaBase
    {
        private IProveedorBLL _proveedorBLL;
        private IProveedoresProductosBLL _proveedoresProductosBLL;

        protected override int[] PermisosPermitidos =>
            new[] { Permisos.Proveedores, Permisos.Productos };

        protected void Page_Init(object sender, EventArgs e)
        {
            var container = (IUnityContainer)Application["UnityContainer"];

            _proveedorBLL = container.Resolve<IProveedorBLL>();
            _proveedoresProductosBLL =
                container.Resolve<IProveedoresProductosBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarReturnUrl();
                CargarProductosPorProveedor();
            }
        }

        private void CargarReturnUrl()
        {
            lnkRegresar.NavigateUrl =
                NavegacionHelper.ObtenerReturnUrl(
                    Request,
                    "~/ProveedoresProductos/BuscarProveedoresProductos.aspx");
        }

        private void CargarProductosPorProveedor()
        {
            if (!int.TryParse(Request.QueryString["id"], out int supplierID)
                || supplierID <= 0)
            {
                MostrarError("El identificador del proveedor no es válido.");
                return;
            }

            var proveedor = _proveedorBLL.ObtenerProveedorPorId(supplierID);

            if (proveedor == null)
            {
                MostrarError("No se encontró el proveedor solicitado.");
                return;
            }

            // Información del proveedor
            txtSupplierID.Text = proveedor.SupplierID.ToString();
            txtCompanyName.Text = proveedor.CompanyName;
            txtContactName.Text = proveedor.ContactName;

            // Productos del proveedor
            var productos =
                _proveedoresProductosBLL.ObtenerProductosPorProveedorId(
                    supplierID);

            rptProductos.DataSource = productos;
            rptProductos.DataBind();

            pnlSinProductos.Visible = productos.Count == 0;
        }

        private void MostrarError(string mensaje)
        {
            pnlMensajeError.Visible = true;
            lblMensajeError.Text = mensaje;

            pnlInformacionProveedor.Visible = false;
        }
    }
}
