using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web;
using Unity;

namespace NorthwindTradersV10WebForms.Clientes
{
    public partial class Consultar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Clientes;

        private IClienteBLL _clienteBLL;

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
                CargarCliente();
            }
        }

        private void CargarCliente()
        {
            // Configurar siempre el botón de regreso.
            ConfigurarRegresar();

            string customerID = Request.QueryString["id"];

            if (string.IsNullOrWhiteSpace(customerID))
            {
                MostrarError(
                            "<p><strong>Identificador no proporcionado</strong></p>" +
                            "<p>No se recibió el identificador del cliente que deseas consultar.</p>");

                return;
            }

            Cliente cliente = _clienteBLL.ObtenerClientePorId(customerID);

            if (cliente == null)
            {
                MostrarError(
                    "<p><strong>Cliente no encontrado</strong></p>"
                    + StringsCommons.Nefep);

                return;
            }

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
        }

        private void ConfigurarRegresar()
        {
            string returnUrl = NavegacionHelper.ObtenerReturnUrl(
                Request,
                Request.QueryString["returnUrl"]);

            if (string.IsNullOrWhiteSpace(returnUrl))
            {
                returnUrl = ResolveUrl("~/Clientes/GestionDeClientes.aspx");
            }

            lnkRegresar.NavigateUrl = returnUrl;
        }
        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }

    }
}
