using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Clientes
{
    public partial class Eliminar : PaginaBase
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

                string customerID = Request.QueryString["id"];

                if (string.IsNullOrWhiteSpace(customerID))
                {
                    MostrarError(
                        "El identificador del cliente no es válido.");

                    BloquearEliminacion();
                    return;
                }

                Cliente clienteActual =
                    _clienteBLL.ObtenerClientePorId(customerID);

                if (clienteActual == null)
                {
                    MostrarErrorCliente();
                    BloquearEliminacion();
                    return;
                }

                CustomerIDActual = clienteActual.CustomerID;
                RowVersionCliente = clienteActual.RowVersion;

                CargarCliente(clienteActual);
            }
        }

        private void CargarCliente(Cliente cliente)
        {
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

            lblCustomerIDConfirmacion.Text =
                Server.HtmlEncode(cliente.CustomerID);

            lblCompanyNameConfirmacion.Text =
                Server.HtmlEncode(cliente.CompanyName);
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CustomerIDActual))
            {
                MostrarError(
                    "No fue posible recuperar el identificador original del cliente.");

                BloquearEliminacion();
                return;
            }

            if (RowVersionCliente == null ||
                RowVersionCliente.Length != 8)
            {
                MostrarError(
                    "No fue posible recuperar la versión original del cliente.");

                BloquearEliminacion();
                return;
            }

            Cliente cliente = new Cliente
            {
                CustomerID = CustomerIDActual,
                RowVersion = RowVersionCliente
            };

            ResultadoOperacion resultado =
                _clienteBLL.Eliminar(cliente);

            if (resultado.Exito)
            {
                string script =
                    "window.location.href = '" +
                    HttpUtility.JavaScriptStringEncode(ReturnUrl) +
                    "';";

                ScriptManager.RegisterStartupScript(
                    upEliminarCliente,
                    upEliminarCliente.GetType(),
                    "Redireccionar",
                    script,
                    true);

                return;
            }

            MostrarError(
                "<p>El cliente con ID: <strong>" +
                Server.HtmlEncode(CustomerIDActual) +
                "</strong> - Nombre de compañía: <strong>" +
                Server.HtmlEncode(txtCompanyName.Text) +
                "</strong>:</p>" +
                resultado.Mensaje);

            if (resultado.Codigo < 0)
                BloquearEliminacion();
        }

        private void MostrarErrorCliente()
        {
            CustomerIDActual = null;
            RowVersionCliente = null;

            MostrarError(
                "<p><strong>Cliente no encontrado</strong></p>" +
                StringsCommons.Nefep);
        }

        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }

        private void BloquearEliminacion()
        {
            btnEliminar.Enabled = false;
            btnEliminar.CssClass =
                "btn btn-outline-danger btn-sm me-1 disabled";
        }
    }
}
