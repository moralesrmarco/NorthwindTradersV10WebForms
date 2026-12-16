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
    public partial class Insertar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Clientes;

        private IClienteBLL _clienteBLL;

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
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

                CargarPaises();
            }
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

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            Page.Validate("vgCliente");

            if (!Page.IsValid)
                return;

            LimpiarMensajeError();

            Cliente cliente = ConstruirCliente();

            if (!ValidarCliente(cliente))
                return;

            // Validar ID duplicado.
            if (_clienteBLL.ExisteCliente(cliente.CustomerID))
            {
                MostrarError(
                    "El ID del cliente <strong>" +
                    Server.HtmlEncode(cliente.CustomerID) +
                    "</strong> ya existe. Proporcione un nuevo ID.");

                return;
            }

            // Insertar cliente.
            ResultadoOperacion resultado = _clienteBLL.Insertar(cliente);

            if (resultado.Exito)
            {
                string url = HttpUtility.JavaScriptStringEncode(ReturnUrl);

                ScriptManager.RegisterStartupScript(
                    upInsertarCliente,
                    upInsertarCliente.GetType(),
                    "Redireccionar",
                    "window.location.href = '" + url + "';",
                    true);

                return;
            }

            MostrarError(
                "<p>El cliente <strong>" +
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
                CustomerID = txtCustomerID.Text.Trim().ToUpperInvariant(),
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
        private bool ValidarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.CustomerID))
            {
                MostrarError("El ID del cliente es obligatorio.");
                return false;
            }
            if (cliente.CustomerID.Length != 5)
            {
                MostrarError("El ID del cliente debe tener exactamente 5 caracteres.");
                return false;
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(
                cliente.CustomerID,
                @"^[A-Z0-9]{5}$"))
            {
                MostrarError(
                    "El ID del cliente solamente puede contener letras y números.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.CompanyName) ||
                cliente.CompanyName.Length > 40)
            {
                MostrarError("Ingrese el nombre de compañía (máximo 40 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.ContactName) ||
                cliente.ContactName.Length > 30)
            {
                MostrarError("Ingrese el nombre del contacto (máximo 30 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.ContactTitle) ||
                cliente.ContactTitle.Length > 30)
            {
                MostrarError("Ingrese el título del contacto (máximo 30 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.Address) ||
                cliente.Address.Length > 60)
            {
                MostrarError("Ingrese el domicilio (máximo 60 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.City) ||
                cliente.City.Length > 15)
            {
                MostrarError("Ingrese la ciudad (máximo 15 caracteres).");
                return false;
            }

            if (cliente.Region?.Length > 15)
            {
                MostrarError("La región no puede exceder de 15 caracteres.");
                return false;
            }

            if (cliente.PostalCode?.Length > 10)
            {
                MostrarError("El código postal no puede exceder de 10 caracteres.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.Country) ||
                cliente.Country.Length > 15)
            {
                MostrarError("Seleccione o escriba un país (máximo 15 caracteres).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(cliente.Phone) ||
                cliente.Phone.Length > 24)
            {
                MostrarError("Ingrese el teléfono (máximo 24 caracteres).");
                return false;
            }

            if (cliente.Fax?.Length > 24)
            {
                MostrarError("El fax no puede exceder de 24 caracteres.");
                return false;
            }

            return true;
        }
    }
}
