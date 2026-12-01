using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;

namespace NorthwindTradersV10BLL
{
    public interface IUsuarioBLL
    {
        int ValidarUsuario(
            string usuario,
            string password,
            out string nombreUsuarioAutenticado);

        byte ValidarContraseñaActual(
            string usuario,
            string contrasenaActual);

        byte ActualizarContraseña(
            string usuario,
            string nuevaContrasena);
        UsuarioPaginadoDto BuscarConPaginacion(
            int idIni,
            int idFin,
            string paterno,
            string materno,
            string nombres,
            string nombreUsuario,
            int pageIndex,
            int pageSize);
        Usuario ObtenerPorId(int id);
        bool ExisteNombreUsuario(string nombreUsuario, int? idExcluir = null);
        int Insertar(Usuario usuario);
        int Actualizar(Usuario usuario);
        int Eliminar(Usuario usuario);
    }
}