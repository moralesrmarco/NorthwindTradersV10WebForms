using System;
using System.Web.Security;
using System.Web.UI;

namespace NorthwindTradersV10WebForms.Helpers
{
    public class PaginaBase : Page
    {
        protected virtual int PermisoRequerido => 0;

        protected override void OnInit(EventArgs e)
        {
            // 1. Vincular el ViewState con la sesión del usuario.
            ViewStateUserKey = Session.SessionID;

            // 2. Comprobar que el usuario haya iniciado sesión.
            if (!Context.User.Identity.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
                return;
            }

            // 3. Obtener la página maestra.
            SiteMaster master = Master as SiteMaster;

            // 4. Comprobar que la página tenga un permiso definido
            //    y que el usuario cuente con ese permiso.
            if (PermisoRequerido <= 0 ||
                master == null ||
                !master.TienePermiso(PermisoRequerido))
            {
                Response.Redirect(
                    ResolveUrl("~/Account/AccessDenied.aspx"));

                return;
            }

            base.OnInit(e);
        }
    }
}