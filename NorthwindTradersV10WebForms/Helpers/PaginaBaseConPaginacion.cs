namespace NorthwindTradersV10WebForms.Helpers
{
    public class PaginaBaseConPaginacion : PaginaBase
    {
        protected int PageSize => ConfiguracionPaginacion.RowsPerPage;
    }
}