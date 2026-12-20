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
    public partial class Editar : PaginaBase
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

        protected int SupplierIDActual
        {
            get
            {
                return ViewState["SupplierIDActual"] == null
                    ? 0
                    : (int)ViewState["SupplierIDActual"];
            }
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
                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Proveedores/GestionDeProveedores.aspx"));

                ReturnUrl = lnkCancelar.NavigateUrl;

                string id = Request.QueryString["id"];

                int supplierID;

                if (string.IsNullOrWhiteSpace(id) ||
                    !int.TryParse(id, out supplierID) ||
                    supplierID <= 0)
                {
                    MostrarError("El identificador del proveedor no es válido.");
                    BloquearEdicion();
                    return;
                }

                CargarProveedor(supplierID);
            }
        }

        private void CargarProveedor(int id)
        {
            Proveedor proveedor =
                _proveedorBLL.ObtenerProveedorPorId(id);

            if (proveedor == null)
            {
                MostrarError(
                    "<p><strong>Proveedor no encontrado</strong></p>" +
                    StringsCommons.Nefep);

                BloquearEdicion();
                return;
            }

            if (proveedor.RowVersion == null ||
                proveedor.RowVersion.Length != 8)
            {
                MostrarError(
                    "No fue posible obtener la información de concurrencia del proveedor.");

                BloquearEdicion();
                return;
            }

            // Conservar los valores originales en ViewState.
            SupplierIDActual = proveedor.SupplierID;
            RowVersionProveedor = proveedor.RowVersion;

            // Cargar los controles.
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

            CargarPaises();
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

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            Page.Validate("vgProveedor");

            if (!Page.IsValid)
                return;

            LimpiarMensajeError();

            // Comprobar que existan los valores originales.
            if (SupplierIDActual <= 0 ||
                RowVersionProveedor == null ||
                RowVersionProveedor.Length != 8)
            {
                MostrarError(
                    "No se dispone de la información original del proveedor. Recargue la página e inténtelo nuevamente.");

                BloquearEdicion();
                return;
            }

            Proveedor proveedor = ConstruirProveedor();

            if (!ValidarProveedor(proveedor))
                return;

            // No permitir modificar el identificador original.
            proveedor.SupplierID = SupplierIDActual;

            // Enviar la RowVersion original, no una nueva consulta.
            proveedor.RowVersion = RowVersionProveedor;

            ResultadoOperacion resultado =
                _proveedorBLL.Actualizar(proveedor);

            if (resultado.Exito)
            {
                string url =
                    HttpUtility.JavaScriptStringEncode(ReturnUrl);

                ScriptManager.RegisterStartupScript(
                    upEditarProveedor,
                    upEditarProveedor.GetType(),
                    "Redireccionar",
                    "window.location.href = '" + url + "';",
                    true);

                return;
            }

            MostrarError(
                "<p>El proveedor con Id: <strong>" +
                proveedor.SupplierID +
                "</strong> - Nombre de compañía: <strong>" +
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
                SupplierID = SupplierIDActual,
                CompanyName = txtCompanyName.Text.Trim(),
                ContactName = txtContactName.Text.Trim(),
                ContactTitle = txtContactTitle.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                City = txtCity.Text.Trim(),
                Region = txtRegion.Text.Trim(),
                PostalCode = txtPostalCode.Text.Trim(),
                Country = txtCountry.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Fax = txtFax.Text.Trim(),
                RowVersion = RowVersionProveedor
            };
        }

        private bool ValidarProveedor(Proveedor proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor.CompanyName) ||
                proveedor.CompanyName.Length > 40)
            {
                MostrarError(
                    "Ingrese el nombre de compañía (máximo 40 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.ContactName) ||
                proveedor.ContactName.Length > 30)
            {
                MostrarError(
                    "Ingrese el nombre del contacto (máximo 30 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.ContactTitle) ||
                proveedor.ContactTitle.Length > 30)
            {
                MostrarError(
                    "Ingrese el título del contacto (máximo 30 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.Address) ||
                proveedor.Address.Length > 60)
            {
                MostrarError(
                    "Ingrese el domicilio (máximo 60 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.City) ||
                proveedor.City.Length > 15)
            {
                MostrarError(
                    "Ingrese la ciudad (máximo 15 caracteres).");
                return false;
            }

            if (proveedor.Region?.Length > 15)
            {
                MostrarError(
                    "La región no puede exceder de 15 caracteres.");
                return false;
            }

            if (proveedor.PostalCode?.Length > 10)
            {
                MostrarError(
                    "El código postal no puede exceder de 10 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.Country) ||
                proveedor.Country.Length > 15)
            {
                MostrarError(
                    "Seleccione o escriba un país (máximo 15 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(proveedor.Phone) ||
                proveedor.Phone.Length > 24)
            {
                MostrarError(
                    "Ingrese el teléfono (máximo 24 caracteres).");
                return false;
            }

            if (proveedor.Fax?.Length > 24)
            {
                MostrarError(
                    "El fax no puede exceder de 24 caracteres.");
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
            btnActualizar.Enabled = false;

            btnActualizar.CssClass =
                "btn btn-outline-success btn-sm me-1 disabled";

            txtSupplierID.Enabled = false;
            txtCompanyName.Enabled = false;
            txtContactName.Enabled = false;
            txtContactTitle.Enabled = false;
            txtAddress.Enabled = false;
            txtCity.Enabled = false;
            txtRegion.Enabled = false;
            txtPostalCode.Enabled = false;
            txtCountry.Enabled = false;
            txtPhone.Enabled = false;
            txtFax.Enabled = false;
        }
    }
}
