namespace NorthwindTradersV10WebForms.Helpers
{
    public class PaginaBaseConPaginacion : System.Web.UI.Page
    {
        protected int PageSize => ConfiguracionPaginacion.RowsPerPage;
    }
}