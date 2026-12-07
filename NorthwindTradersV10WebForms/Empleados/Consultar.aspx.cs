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
        private IEmpleadoBLL empleadoBLL;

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

            empleadoBLL = container.Resolve<IEmpleadoBLL>();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ReturnUrl = ObtenerReturnUrl();
                lnkRegresar.NavigateUrl = ReturnUrl;
                int empleadoId;

                if (!int.TryParse(Request.QueryString["id"], out empleadoId) ||
                    empleadoId <= 0)
                {
                    MostrarErrorEmpleado();
                    return;
                }

                EmpleadoActual = empleadoBLL.ObtenerEmpleadoPorId(empleadoId);

                if (EmpleadoActual == null)
                {
                    MostrarErrorEmpleado();
                    return;
                }
                imgEmpleado.ImageUrl =
                    ImagenHelper.ObtenerImagenEmpleado(EmpleadoActual.Photo);
                CargarDatosEmpleado();
            }
        }
        private void MostrarErrorEmpleado()
        {
            EmpleadoActual = null;
            imgEmpleado.ImageUrl = ResolveUrl("~/images/FotoPerfil.png");
            btnImprimir.Enabled = false;
            btnImprimir.CssClass = "btn btn-primary btn-sm me-1 disabled";
            lblMensajeError.Text = "<p><strong>Empleado no encontrado</strong></p>" + StringsCommons.Nefep;
            pnlMensajeError.Visible = true;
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
        private string ObtenerReturnUrl()
        {
            string returnUrl = Request.QueryString["returnUrl"];

            if (string.IsNullOrWhiteSpace(returnUrl))
                return ResolveUrl("~/Empleados/GestionDeEmpleados.aspx");

            if (returnUrl.StartsWith("~/", StringComparison.Ordinal))
                return ResolveUrl(returnUrl);

            if (returnUrl.StartsWith("/", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("//", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("/\\", StringComparison.Ordinal))
                return returnUrl;

            return ResolveUrl("~/Empleados/GestionDeEmpleados.aspx");
        }
    }
}