using NorthwindTradersV10BLL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Administracion
{
    public partial class AdministracionUsuarios : PaginaBaseConPaginacion
    {
        private IUsuarioBLL _usuarioBLL;
        protected void Page_Load(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _usuarioBLL = container.Resolve<IUsuarioBLL>();

            paginacionSuperior.PageChanged += paginacionSuperior_PageChanged;
            paginacionInferior.PageChanged += paginacionInferior_PageChanged;

            if (!IsPostBack)
            {
                paginacionSuperior.PageIndex = 1;
                CargarUsuarios();
            }
        }
        protected void paginacionSuperior_PageChanged(object sender, EventArgs e)
        {
            paginacionInferior.PageIndex = paginacionSuperior.PageIndex;
            CargarUsuarios();
        }
        protected void paginacionInferior_PageChanged(object sender, EventArgs e)
        {
            paginacionSuperior.PageIndex = paginacionInferior.PageIndex;
            CargarUsuarios();
        }
        private void CargarUsuarios()
        {
            int.TryParse(txtIdIni.Text.Trim(), out int idIni);
            int.TryParse(txtIdFin.Text.Trim(), out int idFin);

            string paterno = txtPaterno.Text.Trim();
            string materno = txtMaterno.Text.Trim();
            string nombres = txtNombres.Text.Trim();
            string nombreUsuario = txtNombreUsuario.Text.Trim();

            var resultado = _usuarioBLL.BuscarConPaginacion(
                idIni,
                idFin,
                paterno,
                materno,
                nombres,
                nombreUsuario,
                paginacionSuperior.PageIndex,
                PageSize
            );

            int totalPages = resultado.TotalRegistros == 0
                ? 1
                : (int)Math.Ceiling(
                    (double)resultado.TotalRegistros / PageSize);

            // Corrección del número de página para cuando el registro eliminado haya sido el ultimo de la lista:
            // Si los filtros aplicados o la eliminación de registros provocan
            // que la página solicitada ya no exista, se ajusta PageIndex a la
            // última página disponible y se realiza una nueva consulta.
            // Esto evita mostrar una página vacía cuando todavía existen registros.
            // La segunda consulta solamente se ejecuta cuando es necesaria.
            if (paginacionSuperior.PageIndex > totalPages)
            {
                paginacionSuperior.PageIndex = totalPages;
                paginacionInferior.PageIndex = totalPages;

                resultado = _usuarioBLL.BuscarConPaginacion(
                    idIni,
                    idFin,
                    paterno,
                    materno,
                    nombres,
                    nombreUsuario,
                    totalPages,
                    PageSize
                );
            }

            paginacionSuperior.TotalRegistros = resultado.TotalRegistros;
            paginacionSuperior.TotalPages = totalPages;
            paginacionSuperior.ActualizarPaginacion();

            paginacionInferior.TotalRegistros = resultado.TotalRegistros;
            paginacionInferior.TotalPages = totalPages;
            paginacionInferior.ActualizarPaginacion();

            gvUsuarios.DataSource = resultado.Usuarios;
            gvUsuarios.DataBind();
        }
        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            paginacionSuperior.PageIndex = 1;
            paginacionInferior.PageIndex = 1;

            CargarUsuarios();
        }
        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtIdIni.Text = string.Empty;
            txtIdFin.Text = string.Empty;
            txtPaterno.Text = string.Empty;
            txtMaterno.Text = string.Empty;
            txtNombres.Text = string.Empty;
            txtNombreUsuario.Text = string.Empty;

            paginacionSuperior.PageIndex = 1;
            paginacionInferior.PageIndex = 1;

            CargarUsuarios();
        }
        protected void gvUsuarios_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Modificar")
                return;

            if (!int.TryParse(e.CommandArgument?.ToString(), out int id) || id <= 0)
            {
                MostrarErrorFormulario("El identificador del usuario no es válido.");
                return;
            }
            if (id == 1 || id == 90)
            {
                MostrarErrorFormulario("No está permitido modificar este usuario.");
                return;
            }

            Usuario usuario;

            try
            {
                usuario = _usuarioBLL.ObtenerPorId(id);
            }
            catch (Exception)
            {
                MostrarErrorFormulario("Ocurrió un error al consultar la información del usuario.");
                return;
            }
            if (usuario == null)
            {
                MostrarErrorFormulario("El usuario que intenta modificar ya no existe.");
                return;
            }
            txtPaternoEdicion.Text = usuario.Paterno;
            txtMaternoEdicion.Text = usuario.Materno;
            txtNombresEdicion.Text = usuario.Nombres;
            txtNombreUsuarioEdicion.Text = usuario.NombreUsuario;

            chkEstatusEdicion.Checked = usuario.Estatus;

            hfIdEdicion.Value = usuario.Id.ToString();
            hfRowVersion.Value = usuario.RowVersionStr;

            txtPasswordEdicion.Text = string.Empty;
            txtConfirmarPasswordEdicion.Text = string.Empty;

            lblTituloFormulario.Text = "Modificar usuario";

            pnlBotonCrear.Visible = false;
            pnlBotonModificar.Visible = true;
            pnlBotonEliminar.Visible = false;

            LimpiarMensajeFormulario();
            btnGuardarUsuario.Enabled = true;
        }
        private void MostrarErrorFormulario(string mensaje)
        {
            lblMensajeFormulario.Text = mensaje;
            divMensajeFormulario.Visible = true;
            btnGuardarUsuario.Enabled = false;
        }
        private void LimpiarMensajeFormulario()
        {
            lblMensajeFormulario.Text = string.Empty;
            divMensajeFormulario.Visible = false;
        }
        private void LimpiarFormularioEdicion()
        {
            txtPaternoEdicion.Text = string.Empty;
            txtMaternoEdicion.Text = string.Empty;
            txtNombresEdicion.Text = string.Empty;
            txtNombreUsuarioEdicion.Text = string.Empty;

            txtPasswordEdicion.Text = string.Empty;
            txtConfirmarPasswordEdicion.Text = string.Empty;

            chkEstatusEdicion.Checked = true;

            hfIdEdicion.Value = string.Empty;
            hfRowVersion.Value = string.Empty;
        }
    }
}