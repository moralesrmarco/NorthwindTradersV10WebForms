using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.SessionState;

namespace NorthwindTradersV10WebForms
{
    /// <summary>
    /// Descripción breve de MantenerSesion
    /// </summary>
    public class MantenerSesion : IHttpHandler, IRequiresSessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";
            context.Response.SuppressFormsAuthenticationRedirect = true;
            context.Response.TrySkipIisCustomErrors = true;
            if (context.Request.HttpMethod != "POST")
            {
                context.Response.StatusCode = 405;

                context.Response.Write(
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        new { ok = false, mensaje = "Método no permitido." }
                    )
                );

                return;
            }
            if (!context.User.Identity.IsAuthenticated)
            {
                context.Response.StatusCode = 401;

                context.Response.Write(
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        new { ok = false, mensaje = "La autenticación ha expirado." }
                    )
                );

                return;
            }
            string tokenEnviado = context.Request.Headers["X-CSRF-Token"];
            string tokenSesion = context.Session["TokenCSRF"] as string;

            if (string.IsNullOrEmpty(tokenEnviado) ||
                string.IsNullOrEmpty(tokenSesion) ||
                !string.Equals(tokenEnviado, tokenSesion, StringComparison.Ordinal))
            {
                context.Response.StatusCode = 403;

                context.Response.Write(
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        new { ok = false, mensaje = "La solicitud no es válida." }
                    )
                );

                return;
            }
            DateTime ultimaActividad =
                (DateTime)context.Session["UltimaActividad"];

            if (context.Session["UltimaActividad"] == null)
            {
                context.Response.StatusCode = 440;

                context.Response.Write(
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        new { ok = false, mensaje = "La sesión ha expirado." }
                    )
                );

                return;
            }

            DateTime expiracion =
                ultimaActividad.AddMinutes(context.Session.Timeout);

            long expiracionUnix =
                new DateTimeOffset(expiracion).ToUnixTimeMilliseconds();
            context.Response.StatusCode = 200;

            context.Response.Write(
                Newtonsoft.Json.JsonConvert.SerializeObject(
                    new
                    {
                        ok = true,
                        expiracion = expiracionUnix
                    }
                )
            );
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}