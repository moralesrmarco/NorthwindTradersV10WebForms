using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;

namespace NorthwindTradersV10DAL
{
    public interface IClienteDAL
    {
        ClientePaginadoDto ObtenerClientesPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ClientesBuscarDto filtro);
        Cliente ObtenerClientePorId(string id);
        bool ExisteCliente(string customerID);
        int Insertar(Cliente cliente);
        int Actualizar(Cliente cliente);
        int Eliminar(Cliente cliente);
    }
}
