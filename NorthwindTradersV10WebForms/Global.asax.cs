using NorthwindTradersV10BLL;
using NorthwindTradersV10DAL;
using NorthwindTradersV10DAL.Helpers;
using NorthwindTradersV10DAL.Infrastructure;
using NorthwindTradersV10WebForms.Helpers;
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
            // Cargar bibliotecas nativas de SQL Server.
            SqlServerTypes.Utilities.LoadNativeAssemblies(Server.MapPath("~/bin"));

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

            container.RegisterType<IClienteDAL, ClienteDAL>();
            container.RegisterType<IClienteBLL, ClienteBLL>();

            container.RegisterType<
                IClientesProveedoresDAL,
                ClientesProveedoresDAL>();

            container.RegisterType<
                IClientesProveedoresBLL,
                ClientesProveedoresBLL>();

            container.RegisterType<IProveedorDAL, ProveedorDAL>();
            container.RegisterType<IProveedorBLL, ProveedorBLL>();

            container.RegisterType<IProveedoresProductosDAL, ProveedoresProductosDAL>();
            container.RegisterType<IProveedoresProductosBLL, ProveedoresProductosBLL>();

            container.RegisterType<ICategoriaDAL, CategoriaDAL>();
            container.RegisterType<ICategoriaBLL, CategoriaBLL>();

            container.RegisterType<ICategoriasProductosDAL, CategoriasProductosDAL>();
            container.RegisterType<ICategoriasProductosBLL, CategoriasProductosBLL>();

            container.RegisterType<IProductoDAL, ProductoDAL>();
            container.RegisterType<IProductoBLL, ProductoBLL>();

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


        void Application_Error(object sender, EventArgs e)
        {
            HttpContext contexto = HttpContext.Current;

            // Evitar un ciclo si también falla la página de error.
            if (contexto.Items["ErrorEnProceso"] != null)
            {
                Server.ClearError();
                contexto.Response.Clear();
                contexto.Response.StatusCode = 500;
                contexto.Response.TrySkipIisCustomErrors = true;
                contexto.Response.ContentType = "text/plain";
                contexto.Response.Write("Ocurrió un error inesperado.");
                return;
            }

            contexto.Items["ErrorEnProceso"] = true;

            Exception excepcion = Server.GetLastError();
            ManejadorErrores.Registrar(excepcion);
            Server.ClearError();

            contexto.Response.Clear();
            contexto.Response.StatusCode = 500;
            contexto.Response.TrySkipIisCustomErrors = true;

            bool esSolicitudAjax =
                contexto.Request.Headers["X-Requested-With"] == "XMLHttpRequest" ||
                contexto.Request.Headers["X-MicrosoftAjax"] != null;

            if (esSolicitudAjax)
            {
                contexto.Response.ContentType = "text/plain";
                contexto.Response.Write("ERROR_GENERAL");
                contexto.ApplicationInstance.CompleteRequest();
                return;
            }

            Server.Transfer("~/Errores/Error.aspx", false);
        }
    }
}