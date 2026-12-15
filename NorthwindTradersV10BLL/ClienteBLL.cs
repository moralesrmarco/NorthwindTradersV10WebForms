using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;
using System.Threading;

namespace NorthwindTradersV10BLL
{
    public class ClienteBLL : IClienteBLL
    {
        private readonly IClienteDAL _clienteDAL;
        private readonly ComboDataHelper _comboDataHelper;
        public ClienteBLL(IClienteDAL clienteDAL, ComboDataHelper comboDataHelper)
        {
            _clienteDAL = clienteDAL;
            _comboDataHelper = comboDataHelper;
        }
        public ClientePaginadoDto ObtenerClientesPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            ClientesBuscarDto filtro)
        {
            return _clienteDAL.ObtenerClientesPaginadosConBusqueda(
                pageIndex,
                pageSize,
                filtro);
        }
        public Cliente ObtenerClientePorId(string id)
        {
            return _clienteDAL.ObtenerClientePorId(id);
        }
        public List<ComboItemDto> ObtenerClientesPaisesCbo()
        {
            return _comboDataHelper.LlenarCbo("SpClienteObtenerPaisesCbo");
        }
        public bool ExisteCliente(string customerID)
        {
            return _clienteDAL.ExisteCliente(customerID);
        }
        public ResultadoOperacion Insertar(Cliente cliente)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _clienteDAL.Insertar(cliente);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else
                resultado.Mensaje = StringsCommons.Nfrs;
            return resultado;
        }
        public ResultadoOperacion Actualizar(Cliente cliente)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _clienteDAL.Actualizar(cliente);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else if (numRegs == -1)
                resultado.Mensaje = StringsCommons.Nfmfe;
            else if (numRegs == -2)
                resultado.Mensaje = StringsCommons.Nfmfm;
            else
                resultado.Mensaje = StringsCommons.Nfmmd;
            return resultado;
        }
        public ResultadoOperacion Eliminar(Cliente cliente)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _clienteDAL.Eliminar(cliente);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else if (numRegs == -1)
                resultado.Mensaje = StringsCommons.Nfefe;
            else if (numRegs == -2)
                resultado.Mensaje = StringsCommons.Nfefm;
            else if (numRegs == -3)
                resultado.Mensaje = StringsCommons.Nferr;
            else
                resultado.Mensaje = StringsCommons.Nfemd;
            return resultado;
        }

    }
}
