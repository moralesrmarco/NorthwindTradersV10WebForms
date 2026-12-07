using System;
using System.Collections.Specialized;
using System.Web;

namespace NorthwindTradersV10WebForms.Helpers
{
    public static class EstadoBusquedaHelper
    {
        public static NameValueCollection ConstruirParametros(
            int pagina,
            bool panelAbierto,
            bool busquedaRealizada)
        {
            var parametros = HttpUtility.ParseQueryString(string.Empty);

            parametros["pagina"] = pagina.ToString();
            parametros["panelAbierto"] = panelAbierto.ToString().ToLowerInvariant();
            parametros["busquedaRealizada"] = busquedaRealizada.ToString().ToLowerInvariant();

            return parametros;
        }

        public static EstadoBusqueda ObtenerEstado(
            NameValueCollection parametros)
        {
            int pagina = 1;

            int.TryParse(parametros["pagina"], out pagina);

            if (pagina <= 0)
                pagina = 1;

            return new EstadoBusqueda
            {
                Pagina = pagina,
                PanelAbierto = string.Equals(
                    parametros["panelAbierto"],
                    "true",
                    StringComparison.OrdinalIgnoreCase),
                BusquedaRealizada = string.Equals(
                    parametros["busquedaRealizada"],
                    "true",
                    StringComparison.OrdinalIgnoreCase)
            };
        }
    }

    public class EstadoBusqueda
    {
        public int Pagina { get; set; }
        public bool PanelAbierto { get; set; }
        public bool BusquedaRealizada { get; set; }
    }
}
