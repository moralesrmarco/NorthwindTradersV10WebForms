using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface IPermisoDAL
    {
        HashSet<int> ObtenerPermisosPorUsuarioId(int idUsuario);
    }
}
