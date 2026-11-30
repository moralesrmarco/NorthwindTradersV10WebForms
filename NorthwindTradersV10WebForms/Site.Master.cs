using System;
using System.Security.Cryptography;
using System.Web.Security;
using System.Web.UI;

namespace NorthwindTradersV10WebForms
{
    public partial class SiteMaster : MasterPage
    {
        protected string NombreUsuario
        {
            get
            {
                if (Context.User.Identity.IsAuthenticated)
                {
                    FormsIdentity identidad = (FormsIdentity)Context.User.Identity;
                    string[] datos = identidad.Ticket.UserData.Split('|');

                    return datos[1];
                }
                return string.Empty;
            }
        }
        protected int UsuarioId
        {
            get
            {
                if (Context.User.Identity.IsAuthenticated)
                {
                    FormsIdentity identidad = (FormsIdentity)Context.User.Identity;
                    string[] datos = identidad.Ticket.UserData.Split('|');

                    return Convert.ToInt32(datos[0]);
                }

                return 0;
            }
        }
        protected string Usuario
        {
            get
            {
                if (Context.User.Identity.IsAuthenticated)
                {
                    FormsIdentity identidad = (FormsIdentity)Context.User.Identity;
                    return identidad.Ticket.Name;
                }

                return string.Empty;
            }
        }
        protected bool UsuarioProtegido
        {
            get
            {
                return UsuarioId == 1 || UsuarioId == 90;
            }
        }
        protected string TokenCSRF
        {
            get
            {
                if (Session["TokenCSRF"] == null)
                {
                    byte[] bytes = new byte[32];

                    using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
                    {
                        rng.GetBytes(bytes);
                    }

                    Session["TokenCSRF"] = Convert.ToBase64String(bytes);
                }

                return Session["TokenCSRF"].ToString();
            }
        }
        protected long ExpiracionSesion
        {
            get
            {
                DateTime ultimaActividad = (DateTime)Session["UltimaActividad"];

                DateTime expiracion = ultimaActividad.AddMinutes(Session.Timeout);

                return new DateTimeOffset(expiracion).ToUnixTimeMilliseconds();
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            btnCambiarContrasena.Disabled = UsuarioProtegido;
        }
        protected void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Default.aspx");
        }
    }
}