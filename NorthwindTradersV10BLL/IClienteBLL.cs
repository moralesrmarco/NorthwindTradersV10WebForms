using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface IClienteBLL
    {
        ClientePaginadoDto ObtenerClientesPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ClientesBuscarDto filtro);
        Cliente ObtenerClientePorId(string id);
        List<ComboItemDto> ObtenerClientesPaisesCbo();
        bool ExisteCliente(string customerID);
        ResultadoOperacion Insertar(Cliente cliente);
        ResultadoOperacion Actualizar(Cliente cliente);
        ResultadoOperacion Eliminar(Cliente cliente);
        List<Cliente> ObtenerClientesRpt();
        List<ComboItemDto> ObtenerClientesPaisesConTodosCbo();
    }
}
