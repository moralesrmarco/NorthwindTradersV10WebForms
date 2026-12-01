using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;

namespace NorthwindTradersV10BLL
{
    public class UsuarioBLL : IUsuarioBLL
    {
        private readonly IUsuarioDAL _usuarioDAL;
        public UsuarioBLL(IUsuarioDAL usuarioDAL)
        {
            _usuarioDAL = usuarioDAL;
        }
        public int ValidarUsuario(string usuario, string password, out string nombreUsuarioAutenticado)
        {
            string passwordHash = PasswordHelper.GenerarHash(password);
            return _usuarioDAL.ValidarUsuario(usuario, passwordHash, out nombreUsuarioAutenticado);
        }
        public byte ValidarContraseñaActual(
            string usuario,
            string contrasenaActual)
        {
            string passwordHash = PasswordHelper.GenerarHash(contrasenaActual);
            return _usuarioDAL.ValidarContraseñaActual(usuario, passwordHash);
        }

        public byte ActualizarContraseña(
            string usuario,
            string nuevaContrasena)
        {
            string passwordHash = PasswordHelper.GenerarHash(nuevaContrasena);
            return _usuarioDAL.ActualizarContraseña(usuario, passwordHash);
        }
        public UsuarioPaginadoDto BuscarConPaginacion(
            int idIni,
            int idFin,
            string paterno,
            string materno,
            string nombres,
            string nombreUsuario,
            int pageIndex,
            int pageSize)
        {
            return _usuarioDAL.BuscarConPaginacion(
                idIni,
                idFin,
                paterno,
                materno,
                nombres,
                nombreUsuario,
                pageIndex,
                pageSize);
        }
        public Usuario ObtenerPorId(int id)
        {
            return _usuarioDAL.ObtenerPorId(id);
        }
        public bool ExisteNombreUsuario(string nombreUsuario, int? idExcluir = null)
        {
            return _usuarioDAL.ExisteNombreUsuario(nombreUsuario, idExcluir);
        }
        public int Insertar(Usuario usuario) => _usuarioDAL.Insertar(usuario);
        public int Actualizar(Usuario usuario) => _usuarioDAL.Actualizar(usuario);
        public int Eliminar(Usuario usuario) => _usuarioDAL.Eliminar(usuario);

    }
}