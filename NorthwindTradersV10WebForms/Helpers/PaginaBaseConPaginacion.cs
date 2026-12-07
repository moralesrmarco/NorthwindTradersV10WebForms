
using NorthwindTradersV10WebForms.Controles;
using System;

namespace NorthwindTradersV10WebForms.Helpers
{
    public class PaginaBaseConPaginacion : PaginaBase
    {
        protected int PageSize => ConfiguracionPaginacion.RowsPerPage;

        protected Paginacion PaginacionSuperior { get; private set; }
        protected Paginacion PaginacionInferior { get; private set; }

        protected void ConfigurarPaginacion(
            Paginacion paginacionSuperior,
            Paginacion paginacionInferior,
            EventHandler eventoPageChanged)
        {
            PaginacionSuperior = paginacionSuperior;
            PaginacionInferior = paginacionInferior;

            PaginacionSuperior.PageChanged += eventoPageChanged;
            PaginacionInferior.PageChanged += eventoPageChanged;
        }

        protected void SincronizarPaginacion(int pageIndex)
        {
            PaginacionSuperior.PageIndex = pageIndex;
            PaginacionInferior.PageIndex = pageIndex;
        }

        protected void ActualizarPaginacion(int pageIndex, int totalRegistros)
        {
            int totalPages = totalRegistros == 0
                ? 1
                : (int)Math.Ceiling((double)totalRegistros / PageSize);

            foreach (Paginacion paginacion in new[]
            {
                PaginacionSuperior,
                PaginacionInferior
            })
            {
                paginacion.PageIndex = pageIndex;
                paginacion.TotalPages = totalPages;
                paginacion.TotalRegistros = totalRegistros;
                paginacion.ActualizarPaginacion();
            }
        }
    }
}
