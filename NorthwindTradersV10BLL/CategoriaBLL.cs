using NorthwindTradersV10Common;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public class CategoriaBLL : ICategoriaBLL
    {
        private readonly ICategoriaDAL _categoriaDAL;
        private readonly ComboDataHelper _comboDataHelper;
        public CategoriaBLL(ICategoriaDAL categoriaDAL, ComboDataHelper comboDataHelper)
        {
            _categoriaDAL = categoriaDAL;
            _comboDataHelper = comboDataHelper;
        }
        public CategoriaPaginadoDto ObtenerCategoriasPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            CategoriasBuscarDto filtro)
        {
            return _categoriaDAL.ObtenerCategoriasPaginadosConBusqueda(
                pageIndex,
                pageSize,
                filtro);
        }
        public Categoria ObtenerCategoriaPorId(int id)
        {
            return _categoriaDAL.ObtenerCategoriaPorId(id);
        }
        public ResultadoOperacion Eliminar(Categoria categoria)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _categoriaDAL.Eliminar(categoria);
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
        public ResultadoOperacion Insertar(Categoria categoria)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _categoriaDAL.Insertar(categoria);
            resultado.Codigo = numRegs;
            if (numRegs > 0)
                resultado.Exito = true;
            else
                resultado.Mensaje = StringsCommons.Nfrs;
            return resultado;
        }
        public ResultadoOperacion Actualizar(Categoria categoria)
        {
            var resultado = new ResultadoOperacion();
            int numRegs = _categoriaDAL.Actualizar(categoria);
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
        public List<Categoria> ObtenerCategoriasRpt()
        {
            var categorias = _categoriaDAL.ObtenerCategoriasRpt();

            foreach (var categoria in categorias)
            {
                categoria.Picture =
                    ImagenHelper.ConvertirImagenParaReporte(
                        categoria.Picture,
                        categoria.CategoryID);
            }

            return categorias;
        }
        public List<ComboItemDto> ObtenerCategoriasCbo()
        {
            return _comboDataHelper.LlenarCbo("SpCategoriaObtenerCbo");
        }
        public List<ComboItemDto> ObtenerCategoriasSinSeleccioneCbo()
        {
            return _comboDataHelper.LlenarCbo(
                "SpCategoriaObtenerCbo",
                false);
        }
        public List<ComboItemDto> ObtenerCategoriasConTodasCbo()
        {
            return _comboDataHelper.LlenarCbo(
                "SpCategoriaObtenerCbo",
                true,
                "»--- Todas ---«");
        }
    }
}
