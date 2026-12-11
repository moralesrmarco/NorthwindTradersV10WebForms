using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.IO;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class Insertar : System.Web.UI.Page
    {
        private IEmpleadoBLL _empleadoBLL;
        protected void Page_Init(object sender, EventArgs e)
        {
            var container = (IUnityContainer)Application["UnityContainer"];
            _empleadoBLL = container.Resolve<IEmpleadoBLL>();
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarJefesInmediatos();
                CargarPaises();
                imgEmpleado.ImageUrl = ResolveUrl("~/images/FotoPerfil.png");
            }
            string returnUrl = Request.QueryString["returnUrl"];

            lnkCancelar.NavigateUrl =
                NavegacionHelper.ObtenerReturnUrl(
                    Request,
                    ResolveUrl("~/Empleados/GestionDeEmpleados.aspx"));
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

        protected void btnInsertar_Click(object sender, EventArgs e)
        {
            pnlMensajeError.Visible = false;

            Page.Validate("vgEmpleado");
            if (!Page.IsValid)
                return;

            DateTime fechaNacimiento;
            DateTime fechaContratacion;

            if (!DateTime.TryParse(txtFechaNacimiento.Text, out fechaNacimiento) ||
                !DateTime.TryParse(txtFechaContratacion.Text, out fechaContratacion))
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

            byte[] fotoSubida = null;

            if (fileFoto.HasFile)
            {
                using (var lector = new BinaryReader(fileFoto.PostedFile.InputStream))
                {
                    fotoSubida = lector.ReadBytes(fileFoto.PostedFile.ContentLength);
                }
            }
            else
            {
                string rutaImagen = Server.MapPath("~/images/FotoPerfil.png");
                fotoSubida = File.ReadAllBytes(rutaImagen);
            }

            string nombreArchivo = fileFoto.FileName;

            if (string.IsNullOrWhiteSpace(nombreArchivo))
                nombreArchivo = "FotoPerfil.png";

            string mensajeFotografia;

            if (!ImagenHelper.ValidarFotografia(
                fotoSubida,
                nombreArchivo,
                out mensajeFotografia))
            {
                MostrarError(mensajeFotografia);
                return;
            }

            var empleado = new Empleado
            {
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
                ReportsTo = int.Parse(ddlJefeInmediato.SelectedValue),
                Notes = txtNotas.Text.Trim(),
                Photo = fotoSubida
            };

            var resultado = _empleadoBLL.Insertar(empleado);

            if (!resultado.Exito)
            {
                MostrarError(resultado.Mensaje);
                BloquearInsercion();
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
        private void BloquearInsercion()
        {
            btnInsertar.Enabled = false;
            btnInsertar.CssClass = "btn btn-outline-success btn-sm me-1 disabled";
            btnCargarImagen.Disabled = true;
            btnCargarImagen.Attributes["class"] = "btn btn-outline-primary ms-2 disabled";
        }
    }
}