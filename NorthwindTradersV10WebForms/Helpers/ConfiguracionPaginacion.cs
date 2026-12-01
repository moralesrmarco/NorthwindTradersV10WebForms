using System.Configuration;

namespace NorthwindTradersV10WebForms.Helpers
{
    public static class ConfiguracionPaginacion
    {
        public static int RowsPerPage
        {
            get
            {
                string valor =
                    ConfigurationManager.AppSettings["rowsPerPage"];

                return int.TryParse(valor, out int registros) && registros > 0
                    ? registros
                    : 20;
            }
        }
    }
}