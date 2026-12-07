using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Controles;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Web.UI.WebControls;
using Unity;

namespace NorthwindTradersV10WebForms.Empleados
{
    public partial class GestionDeEmpleados : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Empleados;
        private IEmpleadoBLL empleadoBLL;
        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];
            empleadoBLL = container.Resolve<IEmpleadoBLL>();
            paginacionSuperior.PageChanged += Paginacion_PageChanged;
            paginacionInferior.PageChanged += Paginacion_PageChanged;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarEmpleados(1);
            }
        }
        protected void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            paginacionSuperior.PageIndex = pageIndex;
            paginacionInferior.PageIndex = pageIndex;

            CargarEmpleados(pageIndex);
        }
        private void CargarEmpleados(int pageIndex)
        {
            LimpiarMensajeBusqueda();

            int? idIni = null;
            int? idFin = null;
            int valor;

            if (!string.IsNullOrWhiteSpace(txtIdIni.Text))
            {
                if (!int.TryParse(txtIdIni.Text.Trim(), out valor))
                {
                    MostrarMensajeBusqueda("El ID inicial debe ser un número entero válido.");
                    return;
                }
                idIni = valor;
            }

            if (!string.IsNullOrWhiteSpace(txtIdFin.Text))
            {
                if (!int.TryParse(txtIdFin.Text.Trim(), out valor))
                {
                    MostrarMensajeBusqueda("El ID final debe ser un número entero válido.");
                    return;
                }
                idFin = valor;
            }

            // Validar que ambos IDs estén proporcionados.
            if (idIni.HasValue != idFin.HasValue)
            {
                MostrarMensajeBusqueda("Debe proporcionar tanto el ID inicial como el ID final.");
                return;
            }
            // Validar que ambos IDs sean mayores que cero.
            if ((idIni.HasValue && idIni.Value <= 0) ||
                (idFin.HasValue && idFin.Value <= 0))
            {
                MostrarMensajeBusqueda("Los IDs deben ser números enteros mayores que cero.");
                return;
            }
            // Validar que el ID inicial no sea mayor que el final.
            if (idIni.HasValue && idIni.Value > idFin.Value)
            {
                MostrarMensajeBusqueda("El ID inicial no puede ser mayor que el ID final.");
                return;
            }
            var resultado = empleadoBLL.ObtenerEmpleadosPaginadosConBusqueda(
                pageIndex,
                PageSize,
                idIni,
                idFin,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtTitle.Text.Trim(),
                txtAddress.Text.Trim(),
                txtCity.Text.Trim(),
                txtRegion.Text.Trim(),
                txtPostalCode.Text.Trim(),
                txtCountry.Text.Trim(),
                txtPhone.Text.Trim()
            );

            gvEmpleados.DataSource = resultado.Empleados;
            gvEmpleados.DataBind();

            int totalPages = resultado.TotalRegistros == 0
                ? 1
                : (int)Math.Ceiling((double)resultado.TotalRegistros / PageSize);

            paginacionSuperior.PageIndex = resultado.PageIndex;
            paginacionSuperior.TotalPages = totalPages;
            paginacionSuperior.TotalRegistros = resultado.TotalRegistros;
            paginacionSuperior.ActualizarPaginacion();

            paginacionInferior.PageIndex = resultado.PageIndex;
            paginacionInferior.TotalPages = totalPages;
            paginacionInferior.TotalRegistros = resultado.TotalRegistros;
            paginacionInferior.ActualizarPaginacion();
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarEmpleados(1);
        }
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdIni.Text = string.Empty;
            txtIdFin.Text = string.Empty;
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtTitle.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtRegion.Text = string.Empty;
            txtPostalCode.Text = string.Empty;
            txtCountry.Text = string.Empty;
            txtPhone.Text = string.Empty;
            CargarEmpleados(1);
        }
        private void MostrarMensajeBusqueda(string mensaje)
        {
            litMensajeBusqueda.Text = Server.HtmlEncode(mensaje);
            divMensajeBusqueda.Visible = true;
        }

        private void LimpiarMensajeBusqueda()
        {
            litMensajeBusqueda.Text = string.Empty;
            divMensajeBusqueda.Visible = false;
        }
        protected string ObtenerImagenEmpleado(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return string.Empty;

            byte[] foto = valor as byte[];

            if (foto == null || foto.Length == 0)
                return string.Empty;

            string tipoMime;

            // BMP
            if (foto.Length >= 2 &&
                foto[0] == 0x42 && foto[1] == 0x4D)
            {
                tipoMime = "image/bmp";
            }
            // JPG / JPEG
            else if (foto.Length >= 3 &&
                     foto[0] == 0xFF &&
                     foto[1] == 0xD8 &&
                     foto[2] == 0xFF)
            {
                tipoMime = "image/jpeg";
            }
            // PNG
            else if (foto.Length >= 8 &&
                     foto[0] == 0x89 &&
                     foto[1] == 0x50 &&
                     foto[2] == 0x4E &&
                     foto[3] == 0x47 &&
                     foto[4] == 0x0D &&
                     foto[5] == 0x0A &&
                     foto[6] == 0x1A &&
                     foto[7] == 0x0A)
            {
                tipoMime = "image/png";
            }
            else
            {
                return string.Empty;
            }

            return "data:" + tipoMime + ";base64," +
                   Convert.ToBase64String(foto);
        }
        protected void gvEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int empleadoId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "Consultar":
                    Response.Redirect("~/Empleados/Consultar.aspx?id=" + empleadoId);
                    break;

                case "Editar":
                    Response.Redirect("~/Empleados/Editar.aspx?id=" + empleadoId);
                    break;

                case "Eliminar":
                    Response.Redirect("~/Empleados/Eliminar.aspx?id=" + empleadoId);
                    break;
            }
        }
        protected void btnNuevoEmpleado_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Empleados/Insertar.aspx");
        }
    }
}