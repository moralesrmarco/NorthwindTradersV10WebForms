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
                ConfigurarTituloFormulario("Registrar");
                ConfigurarPlaceholdersContrasena(false);
                CargarUsuarios();
            }
        }
        protected void btnCrearUsuario_Click(object sender, EventArgs e)
        {
            // 1. Validar los campos del formulario.
            if (!ValidarFormularioEdicion())
                return;

            // 3. Verificar que el nombre de usuario no esté duplicado.
            bool existe;
            try
            {
                existe = _usuarioBLL.ExisteNombreUsuario(
                    txtNombreUsuarioEdicion.Text.Trim());
            }
            catch (Exception)
            {
                MostrarMensajeValidacion(
                    "Ocurrió un error al verificar el usuario.");
                BloquearBotonesFormulario();
                return;
            }

            if (existe)
            {
                MostrarMensajeValidacion(
                    "El usuario ya existe.");

                return;
            }
            // 2. La contraseña es obligatoria al registrar.
            if (string.IsNullOrWhiteSpace(txtPasswordEdicion.Text))
            {
                MostrarMensajeValidacion("La contraseña es obligatoria.");
                return;
            }
            // La confirmación de contraseña es obligatoria.
            if (string.IsNullOrWhiteSpace(txtConfirmarPasswordEdicion.Text))
            {
                MostrarMensajeValidacion(
                    "Debe confirmar la contraseña.");

                return;
            }

            // Ambas contraseñas deben coincidir.
            if (txtPasswordEdicion.Text.Trim() !=
                txtConfirmarPasswordEdicion.Text.Trim())
            {
                MostrarMensajeValidacion(
                    "Las contraseñas no coinciden.");

                return;
            }

            // 4. Generar el hash de la contraseña.
            string passwordHash = PasswordHelper.GenerarHash(
                txtPasswordEdicion.Text.Trim());

            // 5. Construir la entidad del nuevo usuario.
            Usuario usuario = new Usuario
            {
                Paterno = txtPaternoEdicion.Text.Trim(),
                Materno = txtMaternoEdicion.Text.Trim(),
                Nombres = txtNombresEdicion.Text.Trim(),
                NombreUsuario = txtNombreUsuarioEdicion.Text.Trim(),
                Password = passwordHash,
                Estatus = chkEstatusEdicion.Checked
            };
            // 6. Ejecutar la inserción.
            int resultado;
            try
            {
                resultado = _usuarioBLL.Insertar(usuario);
            }
            catch (Exception)
            {
                MostrarMensajeValidacion(
                    "Ocurrió un error al intentar registrar el usuario.");
                BloquearBotonesFormulario();
                return;
            }

            if (resultado != 1)
            {
                MostrarMensajeValidacion(
                    "No fue posible registrar el usuario.");
                BloquearBotonesFormulario();
                return;
            }
            // 7. Actualizar el listado y regresar el formulario
            //    al estado inicial de registro.
            CargarUsuarios();

            LimpiarFormularioEdicion();
            LimpiarMensajeFormulario();

            ConfigurarTituloFormulario("Registrar");
            ConfigurarPlaceholdersContrasena(false);

            pnlBotonCrear.Visible = true;
            pnlBotonModificar.Visible = false;
            pnlBotonEliminar.Visible = false;

            HabilitarBotonesFormulario();
        }
        protected void paginacionSuperior_PageChanged(object sender, EventArgs e)
        {
            paginacionInferior.PageIndex = paginacionSuperior.PageIndex;
            LimpiarMensajeFormulario();
            CargarUsuarios();
        }
        protected void paginacionInferior_PageChanged(object sender, EventArgs e)
        {
            paginacionSuperior.PageIndex = paginacionInferior.PageIndex;
            LimpiarMensajeFormulario();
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
            if (e.CommandName != "Modificar" &&
                e.CommandName != "Eliminar")
                return;
            bool esEliminacion = e.CommandName == "Eliminar";
            ConfigurarTituloFormulario(esEliminacion ? "Eliminar" : "Modificar");
            HabilitarBotonesFormulario();
            LimpiarFormularioEdicion();

            txtPaternoEliminar.Text = string.Empty;
            txtMaternoEliminar.Text = string.Empty;
            txtNombresEliminar.Text = string.Empty;
            txtNombreUsuarioEliminar.Text = string.Empty;
            chkEstatusEliminar.Checked = false;

            hfIdEliminar.Value = string.Empty;
            hfRowVersionEliminar.Value = string.Empty;

            pnlEdicionUsuario.Visible = !esEliminacion;
            pnlEliminarUsuario.Visible = esEliminacion;

            pnlBotonCrear.Visible = false;
            pnlBotonModificar.Visible = !esEliminacion;
            pnlBotonEliminar.Visible = esEliminacion;

            if (!int.TryParse(e.CommandArgument?.ToString(), out int id) || id <= 0)
            {
                MostrarErrorFormulario("El identificador del usuario no es válido.");
                return;
            }
            if (id == 1 || id == 90)
            {
                MostrarErrorFormulario(
                    esEliminacion
                        ? "No está permitido eliminar este usuario."
                        : "No está permitido modificar este usuario.");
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
                MostrarErrorFormulario(StringsCommons.Nefep);
                CargarUsuarios();
                return;
            }

            if (esEliminacion)
            {
                txtPaternoEliminar.Text = usuario.Paterno;
                txtMaternoEliminar.Text = usuario.Materno;
                txtNombresEliminar.Text = usuario.Nombres;
                txtNombreUsuarioEliminar.Text = usuario.NombreUsuario;
                chkEstatusEliminar.Checked = usuario.Estatus;

                hfIdEliminar.Value = usuario.Id.ToString();
                hfRowVersionEliminar.Value = usuario.RowVersionStr;
            }
            else
            {
                txtPaternoEdicion.Text = usuario.Paterno;
                txtMaternoEdicion.Text = usuario.Materno;
                txtNombresEdicion.Text = usuario.Nombres;
                txtNombreUsuarioEdicion.Text = usuario.NombreUsuario;
                chkEstatusEdicion.Checked = usuario.Estatus;

                hfIdEdicion.Value = usuario.Id.ToString();
                hfRowVersion.Value = usuario.RowVersionStr;

                txtPasswordEdicion.Text = string.Empty;
                txtConfirmarPasswordEdicion.Text = string.Empty;
            }

            pnlEdicionUsuario.Visible = !esEliminacion;
            pnlEliminarUsuario.Visible = esEliminacion;

            pnlBotonCrear.Visible = false;
            pnlBotonModificar.Visible = !esEliminacion;
            pnlBotonEliminar.Visible = esEliminacion;

            if (!esEliminacion)
            {
                ConfigurarPlaceholdersContrasena(true);
                btnGuardarUsuario.Enabled = true;
            }

            LimpiarMensajeFormulario();
        }
        private void MostrarErrorFormulario(string mensaje)
        {
            bool esEliminacion = pnlEliminarUsuario.Visible;

            LimpiarFormularioEdicion();

            lblMensajeFormulario.Text = mensaje;
            divMensajeFormulario.Visible = true;

            pnlBotonCrear.Visible = false;
            pnlBotonModificar.Visible = !esEliminacion;
            pnlBotonEliminar.Visible = esEliminacion;

            BloquearBotonesFormulario();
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

            txtPaternoEliminar.Text = string.Empty;
            txtMaternoEliminar.Text = string.Empty;
            txtNombresEliminar.Text = string.Empty;
            txtNombreUsuarioEliminar.Text = string.Empty;
            chkEstatusEliminar.Checked = false;

            hfIdEliminar.Value = string.Empty;
            hfRowVersionEliminar.Value = string.Empty;

            pnlEdicionUsuario.Visible = true;
            pnlEliminarUsuario.Visible = false;

            ConfigurarTituloFormulario("Registrar");
            ConfigurarPlaceholdersContrasena(false);

            pnlBotonCrear.Visible = true;
            pnlBotonModificar.Visible = false;
            pnlBotonEliminar.Visible = false;

            HabilitarBotonesFormulario();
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
                    "Ocurrió un error al verificar el usuario.");
                BloquearBotonesFormulario();
                return false;
            }

            if (existe)
            {
                MostrarMensajeValidacion(
                    "El usuario ya existe.");

                return false;
            }

            return true;
        }
        private bool ValidarIdentificadorEdicion(out int id)
        {
            id = 0;

            if (!int.TryParse(hfIdEdicion.Value, out id) || id <= 0)
            {
                MostrarMensajeValidacion(
                    "El identificador del usuario no es válido.");
                BloquearBotonesFormulario();
                return false;
            }

            if (id == 1 || id == 90)
            {
                MostrarMensajeValidacion(
                    "No está permitido modificar este usuario.");

                BloquearBotonesFormulario();
                return false;
            }

            if (!long.TryParse(hfRowVersion.Value, out _))
            {
                MostrarMensajeValidacion(
                    "La versión original del registro no es válida. Seleccione nuevamente el usuario.");

                BloquearBotonesFormulario();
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
                BloquearBotonesFormulario();
                return false;
            }

            if (usuarioActual == null)
            {
                MostrarMensajeValidacion(
                    StringsCommons.Nefep);
                BloquearBotonesFormulario();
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
                BloquearBotonesFormulario();
                return;
            }
            // 7. Interpretar el resultado de la actualización.

            // El usuario ya no existe.
            if (resultado == -1)
            {
                MostrarMensajeValidacion(
                    "El usuario " + StringsCommons.Nfmfe);
                BloquearBotonesFormulario();
                return;
            }

            // El registro fue modificado por otro usuario.
            if (resultado == -2)
            {
                MostrarMensajeValidacion(
                    "El usuario " + StringsCommons.Nfmfm);
                BloquearBotonesFormulario();
                return;
            }

            // Resultado inesperado.
            if (resultado != 1)
            {
                MostrarMensajeValidacion(
                    "El usuario " + StringsCommons.Nfmmd);
                BloquearBotonesFormulario();
                return;
            }
            // 8. Actualización exitosa.
            CargarUsuarios();

            LimpiarFormularioEdicion();
            LimpiarMensajeFormulario();

            ConfigurarTituloFormulario("Registrar");
            ConfigurarPlaceholdersContrasena(false);

            pnlBotonCrear.Visible = true;
            pnlBotonModificar.Visible = false;
            pnlBotonEliminar.Visible = false;

            HabilitarBotonesFormulario();
        }
        protected void btnEliminarUsuario_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hfIdEliminar.Value, out int id) || id <= 0)
            {
                MostrarMensajeValidacion("El identificador del usuario no es válido.");
                BloquearBotonesFormulario();
                return;
            }
            if (id == 1 || id == 90)
            {
                MostrarMensajeValidacion("No está permitido eliminar este usuario.");
                BloquearBotonesFormulario();
                return;
            }
            if (!long.TryParse(hfRowVersionEliminar.Value, out long rowVersion))
            {
                MostrarMensajeValidacion("La versión del usuario no es válida.");
                BloquearBotonesFormulario();
                return;
            }
            Usuario usuario = new Usuario
            {
                Id = id,
                RowVersion = BitConverter.GetBytes(rowVersion)
            };
            int resultado;

            try
            {
                resultado = _usuarioBLL.Eliminar(usuario);
            }
            catch (Exception)
            {
                MostrarMensajeValidacion(
                    "Ocurrió un error al intentar eliminar el usuario.");
                BloquearBotonesFormulario();
                return;
            }
            if (resultado == -1)
            {
                MostrarMensajeValidacion("El usuario " + StringsCommons.Nfefe);
                BloquearBotonesFormulario();
                CargarUsuarios();
                return;
            }

            if (resultado == -2)
            {
                MostrarMensajeValidacion(
                    "El usuario " + StringsCommons.Nfefm);
                BloquearBotonesFormulario();
                CargarUsuarios();
                return;
            }

            if (resultado == -99)
            {
                MostrarMensajeValidacion(
                    "El usuario " + StringsCommons.Nfemd);
                BloquearBotonesFormulario();
                return;
            }
            // Resultado inesperado.
            if (resultado <= 0)
            {
                MostrarMensajeValidacion(
                    "No fue posible eliminar el usuario.");
                BloquearBotonesFormulario();
                return;
            }
            CargarUsuarios();

            LimpiarFormularioEdicion();
            LimpiarMensajeFormulario();

            txtPaternoEliminar.Text = string.Empty;
            txtMaternoEliminar.Text = string.Empty;
            txtNombresEliminar.Text = string.Empty;
            txtNombreUsuarioEliminar.Text = string.Empty;
            chkEstatusEliminar.Checked = false;

            hfIdEliminar.Value = string.Empty;
            hfRowVersionEliminar.Value = string.Empty;

            ConfigurarTituloFormulario("Registrar");

            pnlEdicionUsuario.Visible = true;
            pnlEliminarUsuario.Visible = false;

            pnlBotonCrear.Visible = true;
            pnlBotonModificar.Visible = false;
            pnlBotonEliminar.Visible = false;

            ConfigurarPlaceholdersContrasena(false);
            HabilitarBotonesFormulario();
        }
        private void BloquearBotonesFormulario()
        {
            btnCrearUsuario.Enabled = false;
            btnGuardarUsuario.Enabled = false;
            btnEliminarUsuario.Enabled = false;

            btnCrearUsuario.CssClass = "btn btn-sm btn-primary disabled";
            btnGuardarUsuario.CssClass = "btn btn-sm btn-primary disabled";
            btnEliminarUsuario.CssClass = "btn btn-sm btn-danger disabled";
        }
        private void HabilitarBotonesFormulario()
        {
            btnCrearUsuario.Enabled = true;
            btnGuardarUsuario.Enabled = true;
            btnEliminarUsuario.Enabled = true;

            btnCrearUsuario.CssClass = "btn btn-sm btn-primary";
            btnGuardarUsuario.CssClass = "btn btn-sm btn-primary";
            btnEliminarUsuario.CssClass = "btn btn-sm btn-danger";
        }
        private void ConfigurarTituloFormulario(string operacion)
        {
            switch (operacion)
            {
                case "Registrar":
                    icoTituloFormulario.Attributes["class"] =
                        "bi bi-person-plus-fill me-2";
                    lblTituloFormulario.Text = "Registrar usuario";
                    break;

                case "Modificar":
                    icoTituloFormulario.Attributes["class"] =
                        "bi bi-person-fill-gear me-2";
                    lblTituloFormulario.Text = "Modificar usuario";
                    break;

                case "Eliminar":
                    icoTituloFormulario.Attributes["class"] =
                        "bi bi-person-x-fill me-2";
                    lblTituloFormulario.Text = "Eliminar usuario";
                    break;
            }
        }
    }
}