using System;
using System.Web.Security;
using System.Web.UI;

namespace NorthwindTradersV10WebForms.Helpers
{
    public abstract class PaginaReporteBase : Page
    {
        // Cada reporte debe indicar el permiso que necesita.
        protected abstract int PermisoRequerido { get; }

        // Cada reporte implementará su propia generación.
        protected abstract void GenerarReporte();
        protected virtual bool EsSolicitudDeReporte
        {
            get { return true; }
        }

        protected sealed override void OnLoad(EventArgs e)
        {
            // Validar antes de ejecutar la generación del reporte.
            if (!ValidarAcceso())
                return;

            base.OnLoad(e);

            if (EsSolicitudDeReporte)
                GenerarReporte();
        }

        private bool ValidarAcceso()
        {
            // Comprobar autenticación.
            if (Context.User == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
                return false;
            }

            // Recuperar la identidad de Forms Authentication.
            FormsIdentity identidad =
                Context.User.Identity as FormsIdentity;

            if (identidad == null)
            {
                FormsAuthentication.RedirectToLoginPage();
                return false;
            }

            // Recuperar los permisos del ticket.
            string userData = identidad.Ticket.UserData;

            if (string.IsNullOrWhiteSpace(userData))
            {
                DenegarAcceso();
                return false;
            }

            string[] datos = userData.Split('|');

            if (datos.Length < 3 ||
                string.IsNullOrWhiteSpace(datos[2]))
            {
                DenegarAcceso();
                return false;
            }

            // Comprobar el permiso requerido.
            string[] permisos = datos[2].Split(',');

            foreach (string permiso in permisos)
            {
                if (int.TryParse(permiso, out int permisoId) &&
                    permisoId == (int)PermisoRequerido)
                {
                    return true;
                }
            }

            DenegarAcceso();
            return false;
        }

        private void DenegarAcceso()
        {
            Response.Redirect(
                "~/Account/AccessDenied.aspx",
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}