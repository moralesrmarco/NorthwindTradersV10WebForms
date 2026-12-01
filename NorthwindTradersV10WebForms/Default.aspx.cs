using NorthwindTradersV10BLL;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Security;
using Unity;

namespace NorthwindTradersV10WebForms
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Inicio.aspx");
            }
        }
        protected void btnIngresar_ServerClick(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Value.Trim();
            string password = txtPassword.Text;
            lblMensaje.Visible = false;
            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(password))
            {
                lblMensaje.Text = "Ingresa tu usuario y contraseña.";
                lblMensaje.Visible = true;
                return;
            }
            IUnityContainer container = (IUnityContainer)Application["UnityContainer"];
            IUsuarioBLL usuarioBLL = container.Resolve<IUsuarioBLL>();
            string nombreUsuarioAutenticado;
            int usuarioId = usuarioBLL.ValidarUsuario(usuario, password, out nombreUsuarioAutenticado);
            if (usuarioId == 0)
            {
                lblMensaje.Text = "Usuario o contraseña incorrectos.";
                lblMensaje.Visible = true;
                return;
            }

            IPermisoBLL permisoBLL = container.Resolve<IPermisoBLL>();
            HashSet<int> permisosUsuario =
                permisoBLL.ObtenerPermisosPorUsuarioId(usuarioId);
            string permisosTexto = string.Join(",", permisosUsuario);

            DateTime fechaEmision = DateTime.Now;
            DateTime fechaExpiracion = fechaEmision.Add(FormsAuthentication.Timeout);
            FormsAuthenticationTicket ticket = new FormsAuthenticationTicket(
                1,
                usuario,
                fechaEmision,
                fechaExpiracion,
                chkRecordarme.Checked,
                usuarioId + "|" + nombreUsuarioAutenticado + "|" + permisosTexto,
                FormsAuthentication.FormsCookiePath
            );
            string ticketEncriptado = FormsAuthentication.Encrypt(ticket);
            HttpCookie cookie = new HttpCookie(
                FormsAuthentication.FormsCookieName,
                ticketEncriptado
            );
            if (chkRecordarme.Checked)
            {
                cookie.Expires = ticket.Expiration;
            }
            cookie.HttpOnly = true;
            Response.Cookies.Add(cookie);
            //Session["UsuarioId"] = usuarioId;
            //Session["NombreUsuario"] = nombreUsuarioAutenticado;
            Response.Redirect("~/Inicio.aspx");
        }
    }
}