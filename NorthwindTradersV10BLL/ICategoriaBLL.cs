using NorthwindTradersV10Common;
using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10BLL
{
    public interface ICategoriaBLL
    {
        CategoriaPaginadoDto ObtenerCategoriasPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            CategoriasBuscarDto filtro);
        Categoria ObtenerCategoriaPorId(int id);
        ResultadoOperacion Eliminar(Categoria categoria);
        ResultadoOperacion Insertar(Categoria categoria);
        ResultadoOperacion Actualizar(Categoria categoria);
        List<Categoria> ObtenerCategoriasRpt();
        List<ComboItemDto> ObtenerCategoriasCbo();
        List<ComboItemDto> ObtenerCategoriasSinSeleccioneCbo();
        List<ComboItemDto> ObtenerCategoriasConTodasCbo();
    }
}
