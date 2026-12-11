using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class Eliminar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Empleados;
        private IEmpleadoBLL _empleadoBLL;
        protected Empleado EmpleadoActual { get; set; }
        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }
        protected byte[] RowVersionEmpleado
        {
            get { return ViewState["RowVersionEmpleado"] as byte[]; }
            set { ViewState["RowVersionEmpleado"] = value; }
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
                lnkCancelar.NavigateUrl =
                    NavegacionHelper.ObtenerReturnUrl(
                        Request,
                        ResolveUrl("~/Empleados/GestionDeEmpleados.aspx"));

                ReturnUrl = lnkCancelar.NavigateUrl;

                int empleadoId;

                if (!int.TryParse(Request.QueryString["id"], out empleadoId) ||
                    empleadoId <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError("El identificador del empleado no es válido.");
                    BloquearEliminacion();
                    return;
                }

                EmpleadoActual = _empleadoBLL.ObtenerEmpleadoPorId(empleadoId);

                if (EmpleadoActual == null)
                {
                    MostrarImagenDefault();
                    MostrarErrorEmpleado();
                    BloquearEliminacion();
                    return;
                }
                RowVersionEmpleado = EmpleadoActual.RowVersion;
                imgEmpleado.ImageUrl =
                    ImagenHelper.ObtenerImagenEmpleado(EmpleadoActual.Photo);
                lblIdEmpleado.Text = EmpleadoActual.EmployeeID.ToString();
                lblNombreEmpleado.Text = $"{EmpleadoActual.FirstName} {EmpleadoActual.LastName}";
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
                txtJefeInmediato.Text = EmpleadoActual.ReportsToName;
            }
            else
            {
                txtJefeInmediato.Text = "N/A";
            }
            txtNotas.Text = EmpleadoActual.Notes;
        }
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!btnEliminar.Enabled)
                return;
            var empleado = new Empleado
            {
                EmployeeID = Convert.ToInt32(txtId.Text),
                RowVersion = RowVersionEmpleado
            };

            ResultadoOperacion resultado = _empleadoBLL.Eliminar(empleado);

            if (resultado.Exito)
            {
                string script = "window.location.href = '" +
                    HttpUtility.JavaScriptStringEncode(ReturnUrl) + "';";

                ScriptManager.RegisterStartupScript(
                    upEliminarEmpleado,
                    upEliminarEmpleado.GetType(),
                    "Redireccionar",
                    script,
                    true);

                return;
            }

            MostrarError($"<p>El empleado con Id: <strong>{lblIdEmpleado.Text}</strong> " +
                        $"- Nombre de empleado: <strong>{lblNombreEmpleado.Text}</strong>:</p>" + resultado.Mensaje);
            BloquearEliminacion();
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
        private void BloquearEliminacion()
        {
            btnEliminar.Enabled = false;
            btnEliminar.CssClass = "btn btn-outline-danger btn-sm me-1 disabled";
        }
        private void MostrarImagenDefault()
        {
            imgEmpleado.ImageUrl = ResolveUrl("~/images/FotoPerfil.png");
        }
    }
}