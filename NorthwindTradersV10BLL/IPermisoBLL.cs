using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface IPermisoBLL
    {
        HashSet<int> ObtenerPermisosPorUsuarioId(int idUsuario);
    }
}
