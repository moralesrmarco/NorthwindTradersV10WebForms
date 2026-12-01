using NorthwindTradersV10DAL;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public class PermisoBLL : IPermisoBLL
    {
        private readonly IPermisoDAL _permisoDAL;

        public PermisoBLL(IPermisoDAL permisoDAL)
        {
            _permisoDAL = permisoDAL;
        }
        public HashSet<int> ObtenerPermisosPorUsuarioId(int idUsuario)
        {
            return _permisoDAL.ObtenerPermisosPorUsuarioId(idUsuario);
        }

    }
}
