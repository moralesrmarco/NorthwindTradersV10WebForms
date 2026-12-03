using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using Unity;

namespace NorthwindTradersV10WebForms.Administracion
{
    public partial class AdministracionUsuarios : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Administracion;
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
                ConfigurarPlaceholdersContrasena(false);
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
            ConfigurarPlaceholdersContrasena(true);

            pnlBotonCrear.Visible = false;
            pnlBotonModificar.Visible = true;
            pnlBotonEliminar.Visible = false;

            LimpiarMensajeFormulario();
            btnGuardarUsuario.Enabled = true;
        }
        private void MostrarErrorFormulario(string mensaje)
        {
            LimpiarFormularioEdicion();

            lblMensajeFormulario.Text = mensaje;
            divMensajeFormulario.Visible = true;

            pnlBotonCrear.Visible = false;
            pnlBotonModificar.Visible = true;
            pnlBotonEliminar.Visible = false;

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
        protected void btnCancelarUsuario_Click(object sender, EventArgs e)
        {
            LimpiarFormularioEdicion();
            LimpiarMensajeFormulario();

            lblTituloFormulario.Text = "Registrar usuario";
            ConfigurarPlaceholdersContrasena(false);

            pnlBotonCrear.Visible = true;
            pnlBotonModificar.Visible = false;
            pnlBotonEliminar.Visible = false;
            
            btnGuardarUsuario.Enabled = true;
        }
        private void ConfigurarPlaceholdersContrasena(bool esEdicion)
        {
            if (esEdicion)
            {
                txtPasswordEdicion.Attributes["placeholder"] =
                    "Dejar en blanco para conservar la contraseña actual";

                txtConfirmarPasswordEdicion.Attributes["placeholder"] =
                    "Dejar en blanco para conservar la contraseña actual";
            }
            else
            {
                txtPasswordEdicion.Attributes["placeholder"] =
                    "Proporcione la contraseña";

                txtConfirmarPasswordEdicion.Attributes["placeholder"] =
                    "Proporcione la confirmación de la contraseña";
            }
        }
        private bool ValidarFormularioEdicion()
        {
            LimpiarMensajeFormulario();

            if (string.IsNullOrWhiteSpace(txtNombresEdicion.Text))
            {
                MostrarMensajeValidacion("El nombre es obligatorio.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNombreUsuarioEdicion.Text))
            {
                MostrarMensajeValidacion("El usuario es obligatorio.");
                return false;
            }

            string password = txtPasswordEdicion.Text.Trim();
            string confirmarPassword = txtConfirmarPasswordEdicion.Text.Trim();

            if (string.IsNullOrWhiteSpace(password) &&
                !string.IsNullOrWhiteSpace(confirmarPassword))
            {
                MostrarMensajeValidacion(
                    "Debe proporcionar la nueva contraseña.");

                return false;
            }

            if (!string.IsNullOrWhiteSpace(password) &&
                string.IsNullOrWhiteSpace(confirmarPassword))
            {
                MostrarMensajeValidacion(
                    "Debe confirmar la nueva contraseña.");

                return false;
            }

            if (password != confirmarPassword)
            {
                MostrarMensajeValidacion(
                    "Las contraseñas no coinciden.");

                return false;
            }

            return true;
        }
        private void MostrarMensajeValidacion(string mensaje)
        {
            lblMensajeFormulario.Text = mensaje;
            divMensajeFormulario.Visible = true;

            btnGuardarUsuario.Enabled = true;
        }
        private bool ValidarNombreUsuarioDuplicado(int id)
        {
            bool existe;

            try
            {
                existe = _usuarioBLL.ExisteNombreUsuario(
                    txtNombreUsuarioEdicion.Text.Trim(),
                    id);
            }
            catch (Exception)
            {
                MostrarMensajeValidacion(
                    "Ocurrió un error al verificar el nombre de usuario.");
                btnGuardarUsuario.Enabled = false;
                return false;
            }

            if (existe)
            {
                MostrarMensajeValidacion(
                    "El nombre de usuario ya existe.");

                return false;
            }

            return true;
        }
        private bool ValidarIdentificadorEdicion(out int id)
        {
            id = 0;

            if (!int.TryParse(hfIdEdicion.Value, out id) || id <= 0)
            {
                MostrarErrorFormulario(
                    "El identificador del usuario no es válido.");

                return false;
            }

            if (id == 1 || id == 90)
            {
                MostrarErrorFormulario(
                    "No está permitido modificar este usuario.");

                return false;
            }

            if (!long.TryParse(hfRowVersion.Value, out _))
            {
                MostrarErrorFormulario("La versión original del registro no es válida. Seleccione nuevamente el usuario.");
                return false;
            }

            return true;
        }
        private bool ObtenerPasswordActual(int id, out string password)
        {
            password = string.Empty;

            Usuario usuarioActual;

            try
            {
                usuarioActual = _usuarioBLL.ObtenerPorId(id);
            }
            catch (Exception)
            {
                MostrarMensajeValidacion(
                    "Ocurrió un error al consultar la contraseña actual.");
                btnGuardarUsuario.Enabled = false;
                return false;
            }

            if (usuarioActual == null)
            {
                MostrarErrorFormulario(
                    "El usuario ya no existe. Seleccione nuevamente el registro.");
                return false;
            }

            password = usuarioActual.Password;

            return true;
        }
        private Usuario CrearUsuarioParaActualizar(
            int id,
            string password,
            string rowVersionStr)
        {
            return new Usuario
            {
                Id = id,
                Paterno = txtPaternoEdicion.Text.Trim(),
                Materno = txtMaternoEdicion.Text.Trim(),
                Nombres = txtNombresEdicion.Text.Trim(),
                NombreUsuario = txtNombreUsuarioEdicion.Text.Trim(),
                Password = password,
                Estatus = chkEstatusEdicion.Checked,
                RowVersionStr = rowVersionStr
            };
        }
        protected void btnGuardarUsuario_Click(object sender, EventArgs e)
        {
            // 1. Validar los campos del formulario.
            if (!ValidarFormularioEdicion())
                return;

            // 2. Validar el identificador y el RowVersion.
            if (!ValidarIdentificadorEdicion(out int id))
                return;

            // 3. Verificar que el nombre de usuario no esté duplicado.
            if (!ValidarNombreUsuarioDuplicado(id))
                return;

            // 4. Determinar la contraseña que se guardará.
            string password = txtPasswordEdicion.Text.Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                // Si no se proporcionó una contraseña nueva,
                // recuperar el hash de la contraseña actual.
                if (!ObtenerPasswordActual(id, out password))
                    return;
            }
            else
            {
                // Si se proporcionó una contraseña nueva,
                // generar su hash.
                password = PasswordHelper.GenerarHash(password);
            }
            // 5. Construir la entidad con los datos del formulario.
            Usuario usuario = CrearUsuarioParaActualizar(
                id,
                password,
                hfRowVersion.Value
            );
            // 6. Ejecutar la actualización.
            int resultado;

            try
            {
                resultado = _usuarioBLL.Actualizar(usuario);
            }
            catch (Exception)
            {
                MostrarMensajeValidacion(
                    "Ocurrió un error al intentar actualizar el usuario.");

                btnGuardarUsuario.Enabled = false;
                return;
            }
            // 7. Interpretar el resultado de la actualización.

            // El usuario ya no existe.
            if (resultado == -1)
            {
                MostrarErrorFormulario(
                    "El usuario " + StringsCommons.Nfmfe);
                return;
            }

            // El registro fue modificado por otro usuario.
            if (resultado == -2)
            {
                MostrarErrorFormulario(
                    "El usuario " + StringsCommons.Nfmfm);
                return;
            }

            // Resultado inesperado.
            if (resultado != 1)
            {
                MostrarMensajeValidacion(
                    "El usuario " + StringsCommons.Nfmmd);
                btnGuardarUsuario.Enabled = false;
                return;
            }
            // 8. Actualización exitosa.
            CargarUsuarios();

            LimpiarFormularioEdicion();
            LimpiarMensajeFormulario();

            lblTituloFormulario.Text = "Registrar usuario";
            ConfigurarPlaceholdersContrasena(false);

            pnlBotonCrear.Visible = true;
            pnlBotonModificar.Visible = false;
            pnlBotonEliminar.Visible = false;

            btnGuardarUsuario.Enabled = true;
        }
    }
}