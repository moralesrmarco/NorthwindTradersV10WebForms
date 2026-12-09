using NorthwindTradersV10BLL;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10DAL.Helpers;
using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using Unity;

namespace NorthwindTradersV10WebForms
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Código que se ejecuta al iniciar la aplicación
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            IUnityContainer container = new UnityContainer();
            container.RegisterType<IDbConnectionFactory, DbConnectionFactory>();
            container.RegisterType<IUsuarioDAL, UsuarioDAL>();
            container.RegisterType<IUsuarioBLL, UsuarioBLL>();

            container.RegisterType<IPermisoDAL, PermisoDAL>();
            container.RegisterType<IPermisoBLL, PermisoBLL>();

            container.RegisterType<IEmpleadoDAL, EmpleadoDAL>();
            container.RegisterType<IEmpleadoBLL, EmpleadoBLL>();

            container.RegisterType<ComboDataHelper>();

            Application["UnityContainer"] = container;
        }
        void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;

            if (context.Session == null)
                return;

            // Detectar si ASP.NET creó una sesión nueva
            if (context.Session.IsNewSession &&
                context.User.Identity.IsAuthenticated)
            {
                string pagina = context.Request.AppRelativeCurrentExecutionFilePath;

                if (!string.Equals(
                    pagina,
                    "~/Default.aspx",
                    StringComparison.OrdinalIgnoreCase))
                {

                    if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                        context.Request.Headers["X-MicrosoftAjax"] != null)
                    {
                        context.Response.StatusCode = 440;
                        context.Response.TrySkipIisCustomErrors = true;
                        context.Response.Headers["X-Session-Expired"] = "true";
                    }
                    else
                    {
                        context.Response.Redirect("~/Default.aspx", false);
                    }

                    context.ApplicationInstance.CompleteRequest();
                    return;
                }
            }

            // Registrar la actividad de la sesión actual
            context.Session["UltimaActividad"] = DateTime.Now;
            DateTime expiracion =
                DateTime.Now.AddMinutes(context.Session.Timeout);

            long expiracionUnix =
                new DateTimeOffset(expiracion).ToUnixTimeMilliseconds();

            context.Response.Headers["X-Session-Expires"] =
                expiracionUnix.ToString();

        }
        void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;
            if (context.Session != null &&
                context.Session["UltimaActividad"] != null)
            {
                DateTime ultimaActividad =
                    (DateTime)context.Session["UltimaActividad"];
                DateTime expiracion =
                    ultimaActividad.AddMinutes(context.Session.Timeout);
                long expiracionUnix = new DateTimeOffset(expiracion)
                    .ToUnixTimeMilliseconds();
                context.Response.Headers["X-Session-Expires"] = expiracionUnix.ToString();
            }
        }
    }
}