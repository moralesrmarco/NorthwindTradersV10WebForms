using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Proveedores
{
    public partial class Eliminar : PaginaBase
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
                MostrarMensaje(
                    "El identificador del proveedor no es válido.");
                BloquearEliminacion();
                return;
            }

            Proveedor proveedor = _proveedorBLL.ObtenerProveedorPorId(id);

            if (proveedor == null)
            {
                MostrarMensaje(
                    "<p><strong>Proveedor no encontrado</strong></p>" +
                    StringsCommons.Nefep);
                BloquearEliminacion();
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

            lblSupplierID.Text = proveedor.SupplierID.ToString();
            lblCompanyName.Text = Server.HtmlEncode(proveedor.CompanyName);

            hfRowVersion.Value =
                Convert.ToBase64String(proveedor.RowVersion);
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;

            if (!int.TryParse(txtSupplierID.Text, out id) || id <= 0)
            {
                MostrarMensaje(
                    "No se puede identificar el proveedor.");
                BloquearEliminacion();
                return;
            }

            byte[] rowVersion;

            try
            {
                rowVersion = Convert.FromBase64String(hfRowVersion.Value);
            }
            catch (FormatException)
            {
                MostrarMensaje(
                    "La información de concurrencia no es válida.");
                
                BloquearEliminacion();
                return;
            }

            Proveedor proveedor = new Proveedor
            {
                SupplierID = id,
                RowVersion = rowVersion
            };

            ResultadoOperacion resultado = _proveedorBLL.Eliminar(proveedor);

            if (resultado.Exito)
            {
                Response.Redirect(
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        "~/Proveedores/GestionDeProveedores.aspx"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            MostrarMensaje(
                "<p>El proveedor con ID: <strong>" +
                Server.HtmlEncode(txtSupplierID.Text) +
                "</strong> - Nombre de compañía: <strong>" +
                Server.HtmlEncode(txtCompanyName.Text) +
                "</strong>:</p>" +
                resultado.Mensaje);
            if (resultado.Codigo < 0)
                BloquearEliminacion();

        }
        private void BloquearEliminacion()
        {
            btnEliminar.Enabled = false;
            btnEliminar.CssClass =
                "btn btn-outline-danger btn-sm me-1 disabled";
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
