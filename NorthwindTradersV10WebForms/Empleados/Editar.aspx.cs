using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Globalization;
using System.IO;
using Unity;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class Editar : PaginaBase
    {
        protected override int PermisoRequerido => Permisos.Empleados;

        private IEmpleadoBLL _empleadoBLL;

        protected Empleado EmpleadoActual { get; set; }

        protected string ReturnUrl
        {
            get { return ViewState["ReturnUrl"] as string; }
            set { ViewState["ReturnUrl"] = value; }
        }
        private int EmployeeID
        {
            get
            {
                return ViewState["EmployeeID"] == null
                    ? 0
                    : (int)ViewState["EmployeeID"];
            }
            set
            {
                ViewState["EmployeeID"] = value;
            }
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

                CargarJefesInmediatos();
                CargarPaises();

                int empleadoId;

                if (!int.TryParse(Request.QueryString["id"], out empleadoId) ||
                    empleadoId <= 0)
                {
                    MostrarImagenDefault();
                    MostrarError("El identificador del empleado no es válido.");
                    BloquearActualizacion();
                    return;
                }

                EmpleadoActual =
                    _empleadoBLL.ObtenerEmpleadoPorId(empleadoId);

                if (EmpleadoActual == null)
                {
                    MostrarImagenDefault();
                    MostrarErrorEmpleado();
                    BloquearActualizacion();
                    return;
                }

                CargarDatosEmpleado();
            }
        }
        private void CargarDatosEmpleado()
        {
            EmployeeID = EmpleadoActual.EmployeeID;
            txtEmployeeID.Text = EmpleadoActual.EmployeeID.ToString();
            hfEmployeeID.Value = EmpleadoActual.EmployeeID.ToString();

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

            txtFechaNacimiento.Text = EmpleadoActual.BirthDate.HasValue
                ? EmpleadoActual.BirthDate.Value.ToString(
                    "yyyy-MM-dd", CultureInfo.InvariantCulture)
                : string.Empty;

            txtFechaContratacion.Text = EmpleadoActual.HireDate.HasValue
                ? EmpleadoActual.HireDate.Value.ToString(
                    "yyyy-MM-dd", CultureInfo.InvariantCulture)
                : string.Empty;

            if (EmpleadoActual.ReportsTo.HasValue)
            {
                ddlJefeInmediato.SelectedValue =
                    EmpleadoActual.ReportsTo.Value.ToString();
            }
            else
            {
                ddlJefeInmediato.SelectedValue = "-1";
            }

            txtNotas.Text = EmpleadoActual.Notes;

            imgEmpleado.ImageUrl =
                ImagenHelper.ObtenerImagenEmpleado(EmpleadoActual.Photo);

            string rowVersionOriginal =
                Convert.ToBase64String(EmpleadoActual.RowVersion);
            ViewState["RowVersionOriginal"] = rowVersionOriginal;

            hfRowVersion.Value = rowVersionOriginal;

            bool fotografiaProtegida =
                EmpleadoActual.EmployeeID >= 1 &&
                EmpleadoActual.EmployeeID <= 9;

            fileFoto.Enabled = !fotografiaProtegida;
            btnCargarImagen.Enabled = !fotografiaProtegida;

            if (fotografiaProtegida)
            {
                btnCargarImagen.Text = "<i class=\"bi bi-camera\"></i> Imagen protegida";
                btnCargarImagen.CssClass = "btn btn-outline-primary btn-sm me-1 ms-2 disabled";
            }
            else
            {
                btnCargarImagen.Text = "<i class=\"bi bi-camera\"></i> Cargar imagen";
                btnCargarImagen.CssClass = "btn btn-primary btn-sm ms-2";
            }
        }
        private void CargarJefesInmediatos()
        {
            ddlJefeInmediato.DataSource = _empleadoBLL.ObtenerEmpleadoEmpleadosCbo();
            ddlJefeInmediato.DataValueField = "Value";
            ddlJefeInmediato.DataTextField = "Text";
            ddlJefeInmediato.DataBind();
        }
        private void CargarPaises()
        {
            var paises = _empleadoBLL.ObtenerEmpleadosPaisesCbo();
            var opciones = new System.Text.StringBuilder();

            foreach (var pais in paises)
            {
                opciones.Append("<option value=\"");
                opciones.Append(Server.HtmlEncode(pais.Value));
                opciones.Append("\"></option>");
            }

            litPaises.Text = opciones.ToString();
        }
        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            pnlMensajeError.Visible = false;

            Page.Validate("vgEmpleado");
            if (!Page.IsValid)
                return;

            int empleadoId;
            if (!int.TryParse(hfEmployeeID.Value, out empleadoId) || empleadoId <= 0)
            {
                MostrarImagenDefault();
                MostrarError("El identificador del empleado no es válido.");
                BloquearActualizacion();
                return;
            }

            // Comprobar que el ID recibido corresponde al empleado cargado originalmente.
            if (EmployeeID <= 0 || EmployeeID != empleadoId)
            {
                MostrarImagenDefault();
                MostrarError("No fue posible verificar la identidad del empleado. Recargue la página e inténtelo nuevamente.");
                BloquearActualizacion();
                return;
            }

            // Recuperar el empleado actual para conservar su fotografía
            // y comprobar que el registro todavía existe.
            Empleado empleadoActual = _empleadoBLL.ObtenerEmpleadoPorId(empleadoId);

            if (empleadoActual == null)
            {
                MostrarImagenDefault();
                MostrarErrorEmpleado();
                BloquearActualizacion();
                return;
            }

            byte[] rowVersion;

            string rowVersionOriginal =
                ViewState["RowVersionOriginal"] as string;

            if (string.IsNullOrWhiteSpace(rowVersionOriginal) ||
                !string.Equals(
                    hfRowVersion.Value,
                    rowVersionOriginal,
                    StringComparison.Ordinal))
            {
                MostrarImagenDefault();
                MostrarError("No fue posible verificar la versión original del empleado. Recargue la página e inténtelo nuevamente.");
                BloquearActualizacion();
                return;
            }

            try
            {
                rowVersion = Convert.FromBase64String(rowVersionOriginal);
            }
            catch (FormatException)
            {
                MostrarImagenDefault();
                MostrarError("La información de control de cambios del empleado tiene un formato incorrecto. Recargue la página e inténtelo nuevamente.");
                BloquearActualizacion();
                return;
            }

            if (rowVersion.Length != 8)
            {
                MostrarImagenDefault();
                MostrarError("La información de control de cambios del empleado no es válida. Recargue la página e inténtelo nuevamente.");
                BloquearActualizacion();
                return;
            }

            DateTime fechaNacimiento;
            DateTime fechaContratacion;

            if (!DateTime.TryParseExact(
                    txtFechaNacimiento.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fechaNacimiento) ||
                !DateTime.TryParseExact(
                    txtFechaContratacion.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fechaContratacion))
            {
                MostrarError("Verifique las fechas de nacimiento y contratación.");
                return;
            }

            int jefeInmediato;
            if (!int.TryParse(ddlJefeInmediato.SelectedValue, out jefeInmediato))
            {
                MostrarError("Seleccione un jefe inmediato válido.");
                return;
            }

            // Conservar la fotografía original cuando no se carga una nueva.
            byte[] fotografia = empleadoActual.Photo;

            // Los empleados del 1 al 9 no pueden modificar su fotografía.
            bool fotografiaProtegida = empleadoId >= 1 && empleadoId <= 9;

            if (!fotografiaProtegida && fileFoto.HasFile)
            {
                byte[] fotoSubida;

                using (var lector = new BinaryReader(fileFoto.PostedFile.InputStream))
                {
                    fotoSubida = lector.ReadBytes(fileFoto.PostedFile.ContentLength);
                }

                string nombreArchivo = fileFoto.FileName;
                string mensajeFotografia;

                if (!ImagenHelper.ValidarFotografia(
                    fotoSubida,
                    nombreArchivo,
                    out mensajeFotografia))
                {
                    MostrarError(mensajeFotografia);
                    return;
                }

                fotografia = fotoSubida;
            }

            var empleado = new Empleado
            {
                EmployeeID = empleadoId,
                FirstName = txtNombre.Text.Trim(),
                LastName = txtApellido.Text.Trim(),
                Title = txtTitulo.Text.Trim(),
                TitleOfCourtesy = txtTituloCortesia.Text.Trim(),
                Address = txtDireccion.Text.Trim(),
                City = txtCiudad.Text.Trim(),
                Region = txtRegion.Text.Trim(),
                PostalCode = txtCodigoPostal.Text.Trim(),
                Country = txtPais.Text.Trim(),
                HomePhone = txtTelefono.Text.Trim(),
                Extension = txtExtension.Text.Trim(),
                BirthDate = fechaNacimiento,
                HireDate = fechaContratacion,
                ReportsTo = jefeInmediato,
                Notes = txtNotas.Text.Trim(),
                Photo = fotografia,
                RowVersion = rowVersion
            };
            var resultado = _empleadoBLL.Actualizar(empleado);

            if (!resultado.Exito)
            {
                if (resultado.Codigo < 0)
                {
                    MostrarError($"<p>El empleado con Id: <strong>{empleado.EmployeeID}</strong> - Nombre de empleado: <strong>{empleado.FirstName} {empleado.LastName}</strong></p> {resultado.Mensaje}");
                    BloquearActualizacion();
                }
                else
                    MostrarError($"{resultado.Mensaje}");
                return;
            }

            string urlRetorno = NavegacionHelper.ObtenerReturnUrl(
                Request,
                ResolveUrl("~/Empleados/GestionDeEmpleados.aspx"));

            Response.Redirect(urlRetorno);
        }
        private void MostrarError(string mensaje)
        {
            lblMensajeError.Text = mensaje;
            pnlMensajeError.Visible = true;
        }
        private void BloquearActualizacion()
        {
            btnActualizar.Enabled = false;
            btnActualizar.CssClass = "btn btn-outline-success btn-sm me-1 disabled";
            btnCargarImagen.Enabled = false;
            btnCargarImagen.CssClass = "btn btn-outline-primary btn-sm me-1 ms-2 disabled";
        }
        private void MostrarErrorEmpleado()
        {
            EmpleadoActual = null;
            MostrarError("<p><strong>Empleado no encontrado</strong></p>" + StringsCommons.Nefep);
        }
        private void MostrarImagenDefault()
        {
            imgEmpleado.ImageUrl = ResolveUrl("~/images/FotoPerfil.png");
        }
    }
}
