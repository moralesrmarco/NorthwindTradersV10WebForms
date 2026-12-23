using NorthwindTradersV10Entities;
using NorthwindTradersV10Entities.DTOs;
using System.Collections.Generic;

namespace NorthwindTradersV10DAL
{
    public interface ICategoriaDAL
    {
        CategoriaPaginadoDto ObtenerCategoriasPaginadosConBusqueda(
            int pageIndex,
            int pageSize,
            CategoriasBuscarDto filtro);
        Categoria ObtenerCategoriaPorId(int id);
        int Eliminar(Categoria categoria);
        int Insertar(Categoria categoria);
        int Actualizar(Categoria categoria);
        List<Categoria> ObtenerCategoriasRpt();
    }
}
