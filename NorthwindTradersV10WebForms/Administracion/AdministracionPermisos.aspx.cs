using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10WebForms.Helpers;
using System;
using System.Collections.Generic;
using Unity;

namespace NorthwindTradersV10WebForms.Administracion
{
    public partial class AdministracionPermisos : PaginaBaseConPaginacion
    {
        protected override int PermisoRequerido => Permisos.Administracion;

        private IUsuarioBLL _usuarioBLL;
        private IPermisoBLL _permisoBLL;

        protected void Page_Load(object sender, EventArgs e)
        {
            IUnityContainer container =
                (IUnityContainer)Application["UnityContainer"];

            _usuarioBLL = container.Resolve<IUsuarioBLL>();
            _permisoBLL = container.Resolve<IPermisoBLL>();

            paginacionSuperior.PageChanged += paginacionSuperior_PageChanged;
            paginacionInferior.PageChanged += paginacionInferior_PageChanged;

            if (!IsPostBack)
            {
                paginacionSuperior.PageIndex = 1;
                paginacionInferior.PageIndex = 1;

                CargarUsuarios();
            }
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

            // Ajustar la página cuando ya no existe.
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

            LimpiarSeleccionUsuario();
            LimpiarMensajePermisos();

            gvUsuarios.DataSource = resultado.Usuarios;
            gvUsuarios.DataBind();
        }

        protected void gvUsuarios_RowCommand(
            object sender,
            System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            if (e.CommandName != "Seleccionar")
                return;

            LimpiarSeleccionUsuario();
            LimpiarMensajePermisos();

            if (!int.TryParse(e.CommandArgument?.ToString(), out int id) || id <= 0)
            {
                LimpiarSeleccionUsuario();
                MostrarMensajeError(
                    "El identificador del usuario no es válido.");
                return;
            }
            hfIdUsuarioSeleccionado.Value = id.ToString();

            Usuario usuario = ObtenerUsuarioSeleccionado();

            if (usuario == null)
                return;

            CargarPermisosUsuario(usuario);
        }

        private bool CargarPermisosUsuario(Usuario usuario)
        {
            System.Data.DataTable catalogo;
            System.Data.DataTable concedidos;

            try
            {
                catalogo = _permisoBLL.ObtenerPermisosDeCatalogo();
                concedidos = _permisoBLL.ObtenerPermisosConcedidos(usuario.Id);
            }
            catch (Exception)
            {
                LimpiarSeleccionUsuario();
                MostrarMensajeError(
                    "Ocurrió un error al consultar los permisos del usuario.");
                return false;
            }

            hfIdUsuarioSeleccionado.Value = usuario.Id.ToString();

            lblUsuarioSeleccionado.Text =
                usuario.Nombres + " " + usuario.Paterno + " " +
                usuario.Materno + " (" + usuario.NombreUsuario + ")";

            lstCatalogoPermisos.DataSource = catalogo;
            lstCatalogoPermisos.DataValueField = "PermisoId";
            lstCatalogoPermisos.DataTextField = "Descripción";
            lstCatalogoPermisos.DataBind();

            lstPermisosConcedidos.DataSource = concedidos;
            lstPermisosConcedidos.DataValueField = "PermisoId";
            lstPermisosConcedidos.DataTextField = "Descripción";
            lstPermisosConcedidos.DataBind();

            return true;
        }
        private bool ActualizarPermisosUsuario()
        {
            Usuario usuario = ObtenerUsuarioSeleccionado();

            if (usuario == null)
                return false;

            return CargarPermisosUsuario(usuario);
        }
        private void LimpiarSeleccionUsuario()
        {
            hfIdUsuarioSeleccionado.Value = string.Empty;

            lblUsuarioSeleccionado.Text =
                "Seleccione un usuario para administrar sus permisos";

            lstCatalogoPermisos.Items.Clear();
            lstPermisosConcedidos.Items.Clear();
        }

        private void MostrarMensajeExito(string mensaje)
        {
            lblMensajePermisos.Text = mensaje;
            divMensajePermisos.Attributes["class"] =
                "alert alert-success alert-dismissible fade show";
            divMensajePermisos.Visible = true;
        }

        private void MostrarMensajeAdvertencia(string mensaje)
        {
            lblMensajePermisos.Text = mensaje;
            divMensajePermisos.Attributes["class"] =
                "alert alert-warning alert-dismissible fade show";
            divMensajePermisos.Visible = true;
        }

        private void MostrarMensajeError(string mensaje)
        {
            lblMensajePermisos.Text = mensaje;
            divMensajePermisos.Attributes["class"] =
                "alert alert-danger alert-dismissible fade show";
            divMensajePermisos.Visible = true;
        }
        private void LimpiarMensajePermisos()
        {
            lblMensajePermisos.Text = string.Empty;
            divMensajePermisos.Visible = false;
        }
        private Usuario ObtenerUsuarioSeleccionado()
        {
            if (!int.TryParse(hfIdUsuarioSeleccionado.Value, out int id) || id <= 0)
            {
                LimpiarSeleccionUsuario();
                MostrarMensajeAdvertencia(
                    "Seleccione un usuario para administrar sus permisos.");
                return null;
            }
            if (id == 1 || id == 90)
            {
                LimpiarSeleccionUsuario();
                MostrarMensajeAdvertencia(
                    "No está permitido administrar los permisos de este usuario.");
                return null;
            }
            Usuario usuario;

            try
            {
                usuario = _usuarioBLL.ObtenerPorId(id);
            }
            catch (Exception)
            {
                LimpiarSeleccionUsuario();
                MostrarMensajeError(
                    "Ocurrió un error al consultar la información del usuario.");
                return null;
            }
            if (usuario == null)
            {
                LimpiarSeleccionUsuario();

                MostrarMensajeAdvertencia(StringsCommons.Nefep);

                CargarUsuarios();
                return null;
            }
            if (!usuario.Estatus)
            {
                LimpiarSeleccionUsuario();
                MostrarMensajeAdvertencia(
                    "No es posible administrar los permisos de un usuario inactivo.");
                return null;
            }
            return usuario;
        }
        protected void btnConcederPermiso_Click(object sender, EventArgs e)
        {
            LimpiarMensajePermisos();

            Usuario usuario = ObtenerUsuarioSeleccionado();
            if (usuario == null)
                return;

            if (lstCatalogoPermisos.GetSelectedIndices().Length != 1)
            {
                MostrarMensajeAdvertencia(
                    "Seleccione un permiso del catálogo.");
                return;
            }

            if (!int.TryParse(lstCatalogoPermisos.SelectedValue,
                out int permisoId) || permisoId <= 0)
            {
                MostrarMensajeError(
                    "La selección del permiso no es válida.");
                return;
            }

            bool yaConcedido = lstPermisosConcedidos.Items
                .FindByValue(permisoId.ToString()) != null;

            if (yaConcedido)
            {
                MostrarMensajeAdvertencia(
                    "El permiso seleccionado ya está concedido.");
                return;
            }

            try
            {
                _permisoBLL.InsertarPermiso(usuario.Id, permisoId);
            }
            catch (Exception)
            {
                MostrarMensajeError(
                    "Ocurrió un error al conceder el permiso seleccionado.");
                ActualizarPermisosUsuario();
                return;
            }

            if (!ActualizarPermisosUsuario())
                return;

            MostrarMensajeExito(
                "El permiso se concedió correctamente.");
        }
        protected void btnQuitarPermiso_Click(object sender, EventArgs e)
        {
            LimpiarMensajePermisos();

            Usuario usuario = ObtenerUsuarioSeleccionado();
            if (usuario == null)
                return;

            if (lstPermisosConcedidos.GetSelectedIndices().Length != 1)
            {
                MostrarMensajeAdvertencia(
                    "Seleccione un permiso concedido.");
                return;
            }

            if (!int.TryParse(lstPermisosConcedidos.SelectedValue,
                out int permisoId) || permisoId <= 0)
            {
                MostrarMensajeError(
                    "La selección del permiso no es válida.");
                return;
            }

            try
            {
                _permisoBLL.EliminarPermiso(usuario.Id, permisoId);
            }
            catch (Exception)
            {
                MostrarMensajeError(
                    "Ocurrió un error al quitar el permiso seleccionado.");
                ActualizarPermisosUsuario();
                return;
            }

            if (!ActualizarPermisosUsuario())
                return;

            MostrarMensajeExito(
                "El permiso se quitó correctamente.");
        }
        protected void btnConcederTodos_Click(object sender, EventArgs e)
        {
            LimpiarMensajePermisos();

            Usuario usuario = ObtenerUsuarioSeleccionado();
            if (usuario == null)
                return;

            var permisosIds = new List<int>();

            foreach (System.Web.UI.WebControls.ListItem item
                in lstCatalogoPermisos.Items)
            {
                if (!int.TryParse(item.Value, out int permisoId) ||
                    permisoId <= 0)
                {
                    MostrarMensajeError(
                        "El catálogo de permisos contiene una selección no válida.");
                    return;
                }

                bool yaConcedido = lstPermisosConcedidos.Items
                    .FindByValue(permisoId.ToString()) != null;

                if (!yaConcedido)
                    permisosIds.Add(permisoId);
            }

            if (permisosIds.Count == 0)
            {
                MostrarMensajeAdvertencia(
                    "El usuario ya tiene concedidos todos los permisos disponibles.");
                return;
            }

            try
            {
                _permisoBLL.InsertarPermisos(usuario.Id, permisosIds);
            }
            catch (Exception)
            {
                MostrarMensajeError(
                    "Ocurrió un error al conceder todos los permisos.");
                ActualizarPermisosUsuario();
                return;
            }

            if (!ActualizarPermisosUsuario())
                return;

            MostrarMensajeExito(
                "Todos los permisos disponibles se concedieron correctamente.");
        }
        protected void btnQuitarTodos_Click(object sender, EventArgs e)
        {
            LimpiarMensajePermisos();

            Usuario usuario = ObtenerUsuarioSeleccionado();
            if (usuario == null)
                return;

            if (lstPermisosConcedidos.Items.Count == 0)
            {
                MostrarMensajeAdvertencia(
                    "El usuario no tiene permisos concedidos.");
                return;
            }

            try
            {
                int permisosEliminados =
                    _permisoBLL.EliminarPermisos(usuario.Id);

                if (permisosEliminados == 0)
                {
                    MostrarMensajeAdvertencia(
                        "No se encontraron permisos para eliminar.");
                    ActualizarPermisosUsuario();
                    return;
                }
            }
            catch (Exception)
            {
                MostrarMensajeError(
                    "Ocurrió un error al quitar todos los permisos.");
                ActualizarPermisosUsuario();
                return;
            }

            if (!ActualizarPermisosUsuario())
                return;

            MostrarMensajeExito(
                "Todos los permisos se quitaron correctamente.");
        }
    }
}