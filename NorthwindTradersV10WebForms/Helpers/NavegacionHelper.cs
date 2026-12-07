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
                return VirtualPathUtility.ToAbsolute(returnUrl);

            if (returnUrl.StartsWith("/", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("//", StringComparison.Ordinal) &&
                !returnUrl.StartsWith("/\\", StringComparison.Ordinal))
                return returnUrl;

            return urlPredeterminada;
        }
    }
}
