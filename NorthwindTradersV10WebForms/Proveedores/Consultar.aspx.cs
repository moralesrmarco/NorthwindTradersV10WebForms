using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Proveedores
{
    public partial class Consultar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Proveedores;

        private IProveedorBLL _proveedorBLL;

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _proveedorBLL = container.Resolve<IProveedorBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarProveedor();
            }
        }

        private void CargarProveedor()
        {
            int id;

            if (!int.TryParse(Request.QueryString["id"], out id) || id <= 0)
            {
                MostrarMensaje("El identificador del proveedor no es válido.");
                return;
            }

            Proveedor proveedor = _proveedorBLL.ObtenerProveedorPorId(id);

            if (proveedor == null)
            {
                MostrarMensaje("<p><strong>Proveedor no encontrado</strong></p>" + StringsCommons.Nefep);
                return;
            }

            txtSupplierID.Text = proveedor.SupplierID.ToString();
            txtCompanyName.Text = proveedor.CompanyName;
            txtContactName.Text = proveedor.ContactName;
            txtContactTitle.Text = proveedor.ContactTitle;
            txtAddress.Text = proveedor.Address;
            txtCity.Text = proveedor.City;
            txtRegion.Text = proveedor.Region;
            txtPostalCode.Text = proveedor.PostalCode;
            txtCountry.Text = proveedor.Country;
            txtPhone.Text = proveedor.Phone;
            txtFax.Text = proveedor.Fax;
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
                "~/Proveedores/GestionDeProveedores.aspx");

            hlVolver.NavigateUrl = returnUrl;
        }
    }
}
