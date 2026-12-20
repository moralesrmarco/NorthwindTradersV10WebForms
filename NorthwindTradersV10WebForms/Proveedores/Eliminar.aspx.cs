using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Proveedores
{
    public partial class Eliminar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Proveedores;

        private IProveedorBLL _proveedorBLL;

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }

        protected int? SupplierIDActual
        {
            get { return ViewState["SupplierIDActual"] as int?; }
            set { ViewState["SupplierIDActual"] = value; }
        }

        protected byte[] RowVersionProveedor
        {
            get { return ViewState["RowVersionProveedor"] as byte[]; }
            set { ViewState["RowVersionProveedor"] = value; }
        }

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
                hlVolver.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Proveedores/GestionDeProveedores.aspx"));

                ReturnUrl = hlVolver.NavigateUrl;

                int id;

                if (!int.TryParse(Request.QueryString["id"], out id) ||
                    id <= 0)
                {
                    MostrarMensaje(
                        "El identificador del proveedor no es válido.");
                    BloquearEliminacion();
                    return;
                }

                Proveedor proveedorActual =
                    _proveedorBLL.ObtenerProveedorPorId(id);

                if (proveedorActual == null)
                {
                    MostrarMensajeProveedor();
                    BloquearEliminacion();
                    return;
                }

                if (proveedorActual.RowVersion == null ||
                    proveedorActual.RowVersion.Length != 8)
                {
                    MostrarMensaje(
                        "No fue posible recuperar la versión original del proveedor.");
                    BloquearEliminacion();
                    return;
                }

                SupplierIDActual = proveedorActual.SupplierID;
                RowVersionProveedor = proveedorActual.RowVersion;

                CargarProveedor(proveedorActual);
            }
        }

        private void CargarProveedor(Proveedor proveedor)
        {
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

            lblSupplierID.Text =
                proveedor.SupplierID.ToString();

            lblCompanyName.Text =
                Server.HtmlEncode(proveedor.CompanyName);
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!SupplierIDActual.HasValue ||
                SupplierIDActual.Value <= 0)
            {
                MostrarMensaje(
                    "No fue posible recuperar el identificador original del proveedor.");
                BloquearEliminacion();
                return;
            }

            if (RowVersionProveedor == null ||
                RowVersionProveedor.Length != 8)
            {
                MostrarMensaje(
                    "No fue posible recuperar la versión original del proveedor.");
                BloquearEliminacion();
                return;
            }

            Proveedor proveedor = new Proveedor
            {
                SupplierID = SupplierIDActual.Value,
                RowVersion = RowVersionProveedor
            };

            ResultadoOperacion resultado =
                _proveedorBLL.Eliminar(proveedor);

            if (resultado.Exito)
            {
                string script =
                    "window.location.href = '" +
                    HttpUtility.JavaScriptStringEncode(ReturnUrl) +
                    "';";

                ScriptManager.RegisterStartupScript(
                    upEliminarProveedor,
                    upEliminarProveedor.GetType(),
                    "Redireccionar",
                    script,
                    true);

                return;
            }

            MostrarMensaje(
                "<p>El proveedor con ID: <strong>" +
                Server.HtmlEncode(SupplierIDActual.Value.ToString()) +
                "</strong> - Nombre de compañía: <strong>" +
                Server.HtmlEncode(txtCompanyName.Text) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEliminacion();
        }

        private void MostrarMensajeProveedor()
        {
            SupplierIDActual = null;
            RowVersionProveedor = null;

            MostrarMensaje(
                "<p><strong>Proveedor no encontrado</strong></p>" +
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
