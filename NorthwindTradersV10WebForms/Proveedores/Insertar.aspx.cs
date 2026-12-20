using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Text;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Proveedores
{
    public partial class Insertar : PaginaBase
    {
        protected override int PermisoRequerido
        {
            get { return Permisos.Proveedores; }
        }

        private IProveedorBLL _proveedorBLL;

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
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
                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Proveedores/GestionDeProveedores.aspx"));

                ReturnUrl = lnkCancelar.NavigateUrl;

                CargarPaises();
            }
        }

        private void CargarPaises()
        {
            var paises = _proveedorBLL.ObtenerProveedoresPaisesCbo();

            StringBuilder opciones = new StringBuilder();

            foreach (var pais in paises)
            {
                if (!string.IsNullOrWhiteSpace(pais.Value))
                {
                    opciones.Append("<option value=\"")
                        .Append(HttpUtility.HtmlAttributeEncode(pais.Value))
                        .Append("\"></option>");
                }
            }

            litPaises.Text = opciones.ToString();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Page.Validate("vgProveedor");

            if (!Page.IsValid)
                return;

            LimpiarMensajeError();

            Proveedor proveedor = ConstruirProveedor();

            if (!ValidarProveedor(proveedor))
                return;

            ResultadoOperacion resultado =
                _proveedorBLL.Insertar(proveedor);

            if (resultado.Exito)
            {
                string url =
                    HttpUtility.JavaScriptStringEncode(ReturnUrl);

                ScriptManager.RegisterStartupScript(
                    upInsertarProveedor,
                    upInsertarProveedor.GetType(),
                    "Redireccionar",
                    "window.location.href = '" + url + "';",
                    true);

                return;
            }

            MostrarError(
                "<p>El proveedor <strong>" +
                Server.HtmlEncode(proveedor.CompanyName) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEdicion();
        }

        private Proveedor ConstruirProveedor()
        {
            return new Proveedor
            {
                CompanyName = txtCompanyName.Text.Trim(),
                ContactName = txtContactName.Text.Trim(),
                ContactTitle = txtContactTitle.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                City = txtCity.Text.Trim(),
                Region = txtRegion.Text.Trim(),
                PostalCode = txtPostalCode.Text.Trim(),
                Country = txtCountry.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Fax = txtFax.Text.Trim()
            };
        }

        private bool ValidarProveedor(Proveedor proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor.CompanyName) ||
                proveedor.CompanyName.Length > 40)
            {
                MostrarError("El nombre de la compañía es obligatorio y no debe exceder 40 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.ContactName) ||
                proveedor.ContactName.Length > 30)
            {
                MostrarError("El nombre del contacto es obligatorio y no debe exceder 30 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.ContactTitle) ||
                proveedor.ContactTitle.Length > 30)
            {
                MostrarError("El cargo del contacto es obligatorio y no debe exceder 30 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.Address) ||
                proveedor.Address.Length > 60)
            {
                MostrarError("El domicilio es obligatorio y no debe exceder 60 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.City) ||
                proveedor.City.Length > 15)
            {
                MostrarError("La ciudad es obligatoria y no debe exceder 15 caracteres.");
                return false;
            }

            if (proveedor.Region.Length > 15)
            {
                MostrarError("La región no debe exceder 15 caracteres.");
                return false;
            }

            if (proveedor.PostalCode.Length > 10)
            {
                MostrarError("El código postal no debe exceder 10 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.Country) ||
                proveedor.Country.Length > 15)
            {
                MostrarError("El país es obligatorio y no debe exceder 15 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.Phone) ||
                proveedor.Phone.Length > 24)
            {
                MostrarError("El teléfono es obligatorio y no debe exceder 24 caracteres.");
                return false;
            }

            if (proveedor.Fax.Length > 24)
            {
                MostrarError("El fax no debe exceder 24 caracteres.");
                return false;
            }

            return true;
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
            btnGuardar.Enabled = false;
            btnGuardar.CssClass =
                "btn btn-outline-success btn-sm me-1 disabled";
        }
    }
}
