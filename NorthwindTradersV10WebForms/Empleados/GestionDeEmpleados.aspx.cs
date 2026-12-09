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
        private IEmpleadoBLL _empleadoBLL;
        protected void Page_Init(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _empleadoBLL = container.Resolve<IEmpleadoBLL>();

            ConfigurarPaginacion(
                paginacionSuperior,
                paginacionInferior,
                Paginacion_PageChanged);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["pagina"] != null)
                {
                    RestaurarEstadoBusqueda();
                }
                else
                {
                    CargarEmpleados(1);
                }
            }
        }
        protected void Paginacion_PageChanged(object sender, EventArgs e)
        {
            int pageIndex = ((Paginacion)sender).PageIndex;

            SincronizarPaginacion(pageIndex);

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
            var resultado = _empleadoBLL.ObtenerEmpleadosPaginadosConBusqueda(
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

            ActualizarPaginacion(
                resultado.PageIndex,
                resultado.TotalRegistros);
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
        protected void gvEmpleados_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int empleadoId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "Consultar":
                    string returnUrl = ConstruirUrlRetorno();
                    Response.Redirect("~/Empleados/Consultar.aspx?id=" + empleadoId +
                        "&returnUrl=" + Server.UrlEncode(returnUrl));
                    break;

                case "Editar":
                    string returnUrlEditar = ConstruirUrlRetorno();
                    Response.Redirect("~/Empleados/Editar.aspx?id=" + empleadoId +
                        "&returnUrl=" + Server.UrlEncode(returnUrlEditar));
                    break;

                case "Eliminar":
                    string returnUrlEliminar = ConstruirUrlRetorno();
                    Response.Redirect("~/Empleados/Eliminar.aspx?id=" + empleadoId +
                        "&returnUrl=" + Server.UrlEncode(returnUrlEliminar));
                    break;
            }
        }
        protected void btnNuevoEmpleado_Click(object sender, EventArgs e)
        {
            string returnUrl = ConstruirUrlRetorno();

            Response.Redirect("~/Empleados/Insertar.aspx?returnUrl="
                + Server.UrlEncode(returnUrl));
        }
        private string ConstruirUrlRetorno()
        {
            var parametros = EstadoBusquedaHelper.ConstruirParametros(
                paginacionSuperior.PageIndex,
                hfPanelBusquedaAbierto.Value == "true",
                hfBusquedaRealizada.Value == "true");

            parametros["idIni"] = txtIdIni.Text;
            parametros["idFin"] = txtIdFin.Text;
            parametros["firstName"] = txtFirstName.Text;
            parametros["lastName"] = txtLastName.Text;
            parametros["title"] = txtTitle.Text;
            parametros["address"] = txtAddress.Text;
            parametros["city"] = txtCity.Text;
            parametros["region"] = txtRegion.Text;
            parametros["postalCode"] = txtPostalCode.Text;
            parametros["country"] = txtCountry.Text;
            parametros["phone"] = txtPhone.Text;

            return ResolveUrl("~/Empleados/GestionDeEmpleados.aspx")
                + "?" + parametros.ToString();
        }
        private void RestaurarEstadoBusqueda()
        {
            EstadoBusqueda estado =
                    EstadoBusquedaHelper.ObtenerEstado(Request.QueryString);

            hfPanelBusquedaAbierto.Value =
                estado.PanelAbierto.ToString().ToLowerInvariant();

            hfBusquedaRealizada.Value =
                estado.BusquedaRealizada.ToString().ToLowerInvariant();

            txtIdIni.Text = Request.QueryString["idIni"] ?? string.Empty;
            txtIdFin.Text = Request.QueryString["idFin"] ?? string.Empty;
            txtFirstName.Text = Request.QueryString["firstName"] ?? string.Empty;
            txtLastName.Text = Request.QueryString["lastName"] ?? string.Empty;
            txtTitle.Text = Request.QueryString["title"] ?? string.Empty;
            txtAddress.Text = Request.QueryString["address"] ?? string.Empty;
            txtCity.Text = Request.QueryString["city"] ?? string.Empty;
            txtRegion.Text = Request.QueryString["region"] ?? string.Empty;
            txtPostalCode.Text = Request.QueryString["postalCode"] ?? string.Empty;
            txtCountry.Text = Request.QueryString["country"] ?? string.Empty;
            txtPhone.Text = Request.QueryString["phone"] ?? string.Empty;

            CargarEmpleados(estado.Pagina);
        }
    }
}