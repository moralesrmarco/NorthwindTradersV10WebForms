using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Globalization;
using System.Web;
using Unity;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class Consultar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Empleados;
        private IEmpleadoBLL _empleadoBLL;

        protected Empleado EmpleadoActual { get; set; }
        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _empleadoBLL = container.Resolve<IEmpleadoBLL>();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lnkRegresar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Empleados/GestionDeEmpleados.aspx"));

                int empleadoId;

                if (!int.TryParse(Request.QueryString["id"], out empleadoId) ||
                    empleadoId <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError("El identificador del empleado no es válido.");
                    BloquearImpresion();
                    return;
                }

                EmpleadoActual = _empleadoBLL.ObtenerEmpleadoPorId(empleadoId);

                if (EmpleadoActual == null)
                {
                    MostrarImagenDefault();
                    MostrarErrorEmpleado();
                    BloquearImpresion();
                    return;
                }
                imgEmpleado.ImageUrl =
                    ImagenHelper.ObtenerImagenEmpleado(EmpleadoActual.Photo);
                CargarDatosEmpleado();
            }
        }
        private void CargarDatosEmpleado()
        {
            txtId.Text = EmpleadoActual.EmployeeID.ToString();
            txtNombre.Text = EmpleadoActual.FirstName;
            txtApellido.Text = EmpleadoActual.LastName;
            txtTitulo.Text = EmpleadoActual.Title;
            txtTituloCortesia.Text = EmpleadoActual.TitleOfCourtesy;
            txtDireccion.Text = EmpleadoActual.Address;
            txtCiudad.Text = EmpleadoActual.City;
            txtRegion.Text = EmpleadoActual.Region;
            txtCodigoPostal.Text = EmpleadoActual.PostalCode;
            txtPais.Text = EmpleadoActual.Country;
            txtTelefono.Text = EmpleadoActual.HomePhone;
            txtExtension.Text = EmpleadoActual.Extension;
            CultureInfo cultura = new CultureInfo("es-ES");
            txtFechaNacimiento.Text = EmpleadoActual.BirthDate.HasValue
                ? EmpleadoActual.BirthDate.Value.ToString("dd 'de' MMMM 'de' yyyy", cultura)
                : string.Empty;
            txtFechaContratacion.Text = EmpleadoActual.HireDate.HasValue
                ? EmpleadoActual.HireDate.Value.ToString("dd 'de' MMMM 'de' yyyy", cultura)
                : string.Empty;
            if (EmpleadoActual.ReportsTo.HasValue)
            {
                lnkJefeInmediato.Text = EmpleadoActual.ReportsToName;
                lnkJefeInmediato.NavigateUrl =
                    "Consultar.aspx?id=" + EmpleadoActual.ReportsTo.Value +
                    "&returnUrl=" + HttpUtility.UrlEncode(ReturnUrl);
                lnkJefeInmediato.Visible = true;
                txtJefeInmediato.Visible = false;
            }
            else
            {
                txtJefeInmediato.Text = "N/A";
                txtJefeInmediato.Visible = true;
                lnkJefeInmediato.Visible = false;
            }
            txtNotas.Text = EmpleadoActual.Notes;
        }
        private void MostrarErrorEmpleado()
        {
            EmpleadoActual = null;
            MostrarError("<p><strong>Empleado no encontrado</strong></p>" + StringsCommons.Nefep);
        }
        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }
        private void BloquearImpresion()
        {
            btnImprimir.Enabled = false;
            btnImprimir.CssClass = "btn btn-outline-primary btn-sm me-1 disabled";
        }
        private void MostrarImagenDefault()
        {
            imgEmpleado.ImageUrl = ResolveUrl("~/images/FotoPerfil.png");
        }
    }
}