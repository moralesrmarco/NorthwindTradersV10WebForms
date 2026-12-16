using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Text;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Clientes
{
    public partial class Editar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Clientes;

        private IClienteBLL _clienteBLL;

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }

        protected string CustomerIDActual
        {
            get { return ViewState["CustomerIDActual"] as string; }
            set { ViewState["CustomerIDActual"] = value; }
        }

        protected byte[] RowVersionCliente
        {
            get { return ViewState["RowVersionCliente"] as byte[]; }
            set { ViewState["RowVersionCliente"] = value; }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _clienteBLL = container.Resolve<IClienteBLL>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Clientes/GestionDeClientes.aspx"));

                ReturnUrl = lnkCancelar.NavigateUrl;

                string id = Request.QueryString["id"];

                if (string.IsNullOrWhiteSpace(id))
                {
                    MostrarError("El identificador del cliente no es válido.");
                    BloquearEdicion();
                    return;
                }

                CargarCliente(id);
            }
        }

        private void CargarCliente(string id)
        {
            Cliente cliente = _clienteBLL.ObtenerClientePorId(id);

            if (cliente == null)
            {
                MostrarError("<p><strong>Cliente no encontrado</strong></p>" + StringsCommons.Nefep);

                BloquearEdicion();
                return;
            }

            if (cliente.RowVersion == null ||
                cliente.RowVersion.Length != 8)
            {
                MostrarError(
                    "No fue posible obtener la información de concurrencia del cliente.");

                BloquearEdicion();
                return;
            }

            // Conservar los valores originales en ViewState.
            CustomerIDActual = cliente.CustomerID;
            RowVersionCliente = cliente.RowVersion;

            // Cargar los controles.
            txtCustomerID.Text = cliente.CustomerID;
            txtCompanyName.Text = cliente.CompanyName;
            txtContactName.Text = cliente.ContactName;
            txtContactTitle.Text = cliente.ContactTitle;
            txtAddress.Text = cliente.Address;
            txtCity.Text = cliente.City;
            txtRegion.Text = cliente.Region;
            txtPostalCode.Text = cliente.PostalCode;
            txtCountry.Text = cliente.Country;
            txtPhone.Text = cliente.Phone;
            txtFax.Text = cliente.Fax;

            CargarPaises();
        }

        private void CargarPaises()
        {
            var paises = _clienteBLL.ObtenerClientesPaisesCbo();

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
            Page.Validate("vgCliente");

            if (!Page.IsValid)
                return;

            LimpiarMensajeError();

            // Comprobar que existan los valores originales.
            if (string.IsNullOrWhiteSpace(CustomerIDActual) ||
                RowVersionCliente == null ||
                RowVersionCliente.Length != 8)
            {
                MostrarError(
                    "No se dispone de la información original del cliente. Recargue la página e inténtelo nuevamente.");

                BloquearEdicion();
                return;
            }

            Cliente cliente = ConstruirCliente();

            if (!ValidarCliente(cliente))
                return;

            // No permitir modificar el identificador original.
            cliente.CustomerID = CustomerIDActual;

            // Enviar la RowVersion original, no una nueva consulta.
            cliente.RowVersion = RowVersionCliente;

            ResultadoOperacion resultado =
                _clienteBLL.Actualizar(cliente);

            if (resultado.Exito)
            {
                string url =
                    HttpUtility.JavaScriptStringEncode(ReturnUrl);

                ScriptManager.RegisterStartupScript(
                    upEditarCliente,
                    upEditarCliente.GetType(),
                    "Redireccionar",
                    "window.location.href = '" + url + "';",
                    true);

                return;
            }

            MostrarError(
                "<p>El cliente con Id: <strong>" +
                Server.HtmlEncode(cliente.CustomerID) +
                "</strong> - Nombre de compañía: <strong>" +
                Server.HtmlEncode(cliente.CompanyName) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEdicion();
        }

        private Cliente ConstruirCliente()
        {
            return new Cliente
            {
                CustomerID = CustomerIDActual,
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
                RowVersion = RowVersionCliente
            };
        }

        private bool ValidarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.CompanyName) ||
                cliente.CompanyName.Length > 40)
            {
                MostrarError(
                    "Ingrese el nombre de compañía (máximo 40 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.ContactName) ||
                cliente.ContactName.Length > 30)
            {
                MostrarError(
                    "Ingrese el nombre del contacto (máximo 30 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.ContactTitle) ||
                cliente.ContactTitle.Length > 30)
            {
                MostrarError(
                    "Ingrese el título del contacto (máximo 30 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.Address) ||
                cliente.Address.Length > 60)
            {
                MostrarError(
                    "Ingrese el domicilio (máximo 60 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.City) ||
                cliente.City.Length > 15)
            {
                MostrarError(
                    "Ingrese la ciudad (máximo 15 caracteres).");
                return false;
            }

            if (cliente.Region?.Length > 15)
            {
                MostrarError(
                    "La región no puede exceder de 15 caracteres.");
                return false;
            }

            if (cliente.PostalCode?.Length > 10)
            {
                MostrarError(
                    "El código postal no puede exceder de 10 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.Country) ||
                cliente.Country.Length > 15)
            {
                MostrarError(
                    "Seleccione o escriba un país (máximo 15 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.Phone) ||
                cliente.Phone.Length > 24)
            {
                MostrarError(
                    "Ingrese el teléfono (máximo 24 caracteres).");
                return false;
            }

            if (cliente.Fax?.Length > 24)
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

            txtCustomerID.Enabled = false;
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
