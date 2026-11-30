using NorthwindTradersV10DAL;
using NorthwindTradersV10Common;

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
    }
}