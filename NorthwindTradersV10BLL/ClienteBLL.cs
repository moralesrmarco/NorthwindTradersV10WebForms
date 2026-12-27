using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;
using System.Text.RegularExpressions;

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

            string mensajeValidacion = ValidarCliente(cliente);

            if (!string.IsNullOrEmpty(mensajeValidacion))
            {
                resultado.Exito = false;
                resultado.Mensaje = mensajeValidacion;
                resultado.Codigo = -10;
                return resultado;
            }

            // Validar ID duplicado.
            if (_clienteDAL.ExisteCliente(cliente.CustomerID))
            {
                resultado.Exito = false;
                resultado.Mensaje =
                    "El ID del cliente ya existe. Proporcione un nuevo ID.";
                resultado.Codigo = -11;
                return resultado;
            }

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

            string mensajeValidacion = ValidarCliente(cliente);

            if (!string.IsNullOrEmpty(mensajeValidacion))
            {
                resultado.Codigo = -10;
                resultado.Mensaje = mensajeValidacion;
                return resultado;
            }

            // Validar RowVersion original.
            if (cliente.RowVersion == null || cliente.RowVersion.Length != 8)
            {
                resultado.Codigo = -10;
                resultado.Mensaje =
                    "La información de concurrencia del cliente no es válida.";
                return resultado;
            }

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
        private string ValidarCliente(Cliente cliente)
        {
            if (cliente == null)
                return "No se recibió la información del cliente.";

            // CustomerID
            if (string.IsNullOrWhiteSpace(cliente.CustomerID))
                return "El ID del cliente es obligatorio.";

            if (cliente.CustomerID.Length != 5)
                return "El ID del cliente debe tener exactamente 5 caracteres.";

            if (!Regex.IsMatch(cliente.CustomerID, @"^[A-Za-z0-9]{5}$"))
                return "El ID del cliente solamente puede contener letras y números.";

            // CompanyName
            if (string.IsNullOrWhiteSpace(cliente.CompanyName) ||
                cliente.CompanyName.Length > 40)
                return "Ingrese el nombre de compañía (máximo 40 caracteres).";

            // ContactName
            if (string.IsNullOrWhiteSpace(cliente.ContactName) ||
                cliente.ContactName.Length > 30)
                return "Ingrese el nombre del contacto (máximo 30 caracteres).";

            // ContactTitle
            if (string.IsNullOrWhiteSpace(cliente.ContactTitle) ||
                cliente.ContactTitle.Length > 30)
                return "Ingrese el título del contacto (máximo 30 caracteres).";

            // Address
            if (string.IsNullOrWhiteSpace(cliente.Address) ||
                cliente.Address.Length > 60)
                return "Ingrese el domicilio (máximo 60 caracteres).";

            // City
            if (string.IsNullOrWhiteSpace(cliente.City) ||
                cliente.City.Length > 15)
                return "Ingrese la ciudad (máximo 15 caracteres).";

            // Region
            if (cliente.Region?.Length > 15)
                return "La región no puede exceder de 15 caracteres.";

            // PostalCode
            if (cliente.PostalCode?.Length > 10)
                return "El código postal no puede exceder de 10 caracteres.";

            // Country
            if (string.IsNullOrWhiteSpace(cliente.Country) ||
                cliente.Country.Length > 15)
                return "Seleccione o escriba un país (máximo 15 caracteres).";

            // Phone
            if (string.IsNullOrWhiteSpace(cliente.Phone) ||
                cliente.Phone.Length > 24)
                return "Ingrese el teléfono (máximo 24 caracteres).";

            // Fax
            if (cliente.Fax?.Length > 24)
                return "El fax no puede exceder de 24 caracteres.";

            return string.Empty;
        }
        public List<Cliente> ObtenerClientesRpt()
        {
            List<Cliente> clientes = _clienteDAL.ObtenerClientesRpt();
            return clientes;
        }
        public List<ComboItemDto> ObtenerClientesPaisesConTodosCbo()
        {
            return _comboDataHelper.LlenarCbo(
                "SpClienteObtenerPaisesCbo",
                true,
                "»--- Todos ---«");
        }
    }
}
