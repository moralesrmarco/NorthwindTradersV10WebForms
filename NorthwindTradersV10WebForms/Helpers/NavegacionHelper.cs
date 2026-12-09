using System;
using System.Web;

namespace NorthwindTradersV10WebForms.Helpers
{
    public static class NavegacionHelper
    {
        public static string ObtenerReturnUrl(
            HttpRequest request,
            string urlPredeterminada)
        {
            string returnUrl = request.QueryString["returnUrl"];

            if (string.IsNullOrWhiteSpace(returnUrl))
                return urlPredeterminada;

            if (returnUrl.StartsWith("~/", StringComparison.Ordinal))
                returnUrl = VirtualPathUtility.ToAbsolute(returnUrl);

            return EsUrlLocal(returnUrl)
                ? returnUrl
                : urlPredeterminada;
        }

        public static bool EsUrlLocal(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            if (url[0] != '/')
                return false;

            if (url.Length > 1 &&
                (url[1] == '/' || url[1] == '\\'))
                return false;

            return true;
        }
    }
}
