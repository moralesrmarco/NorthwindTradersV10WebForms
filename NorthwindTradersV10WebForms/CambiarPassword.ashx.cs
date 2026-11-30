using NorthwindTradersV10BLL;
using NorthwindTradersV10Common;
using NorthwindTradersV10WebForms.Models;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using Unity;

namespace NorthwindTradersV10WebForms
{
    /// <summary>
    /// Descripción breve de CambiarPassword
    /// </summary>
    public class CambiarPassword : IHttpHandler, IRequiresSessionState
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json";

            if (context.Request.HttpMethod != "POST")
            {
                ResponderJson(context, 405, new
                {
                    ok = false,
                    mensaje = "Método no permitido."
                });

                return;
            }

            // Validar token CSRF
            string tokenRecibido = context.Request.Headers["X-CSRF-Token"];
            string tokenSesion = context.Session["TokenCSRF"] as string;

            if (string.IsNullOrWhiteSpace(tokenRecibido) ||
                string.IsNullOrWhiteSpace(tokenSesion) ||
                !string.Equals(tokenRecibido, tokenSesion, StringComparison.Ordinal))
            {
                ResponderJson(context, 403, new
                {
                    ok = false,
                    mensaje = "La solicitud no es válida. Actualiza la página e inténtalo nuevamente."
                });

                return;
            }

            // Verificar autenticación
            if (!context.User.Identity.IsAuthenticated)
            {
                ResponderJson(context, 401, new
                {
                    ok = false,
                    mensaje = "La sesión no está autenticada."
                });

                return;
            }

            // Obtener información del ticket
            FormsIdentity identidad = context.User.Identity as FormsIdentity;

            if (identidad == null ||
                string.IsNullOrWhiteSpace(identidad.Ticket.UserData))
            {
                ResponderJson(context, 401, new
                {
                    ok = false,
                    mensaje = "No se pudo identificar al usuario autenticado."
                });

                return;
            }

            string[] datosUsuario = identidad.Ticket.UserData.Split('|');

            int usuarioId;

            if (datosUsuario.Length < 2 ||
                !int.TryParse(datosUsuario[0], out usuarioId))
            {
                ResponderJson(context, 401, new
                {
                    ok = false,
                    mensaje = "La información del usuario no es válida."
                });

                return;
            }

            // Proteger usuarios del sistema
            if (usuarioId == 1 || usuarioId == 90)
            {
                ResponderJson(context, 403, new
                {
                    ok = false,
                    mensaje = "No está permitido cambiar la contraseña de este usuario."
                });

                return;
            }
            // Obtener nombre del usuario autenticado
            string usuario = identidad.Ticket.Name;

            if (string.IsNullOrWhiteSpace(usuario))
            {
                ResponderJson(context, 401, new
                {
                    ok = false,
                    mensaje = "No se pudo identificar al usuario autenticado."
                });

                return;
            }
            // Leer los datos enviados desde JavaScript
            string json = new StreamReader(context.Request.InputStream).ReadToEnd();

            CambiarPasswordInput input;

            try
            {
                input = JsonConvert.DeserializeObject<CambiarPasswordInput>(json);
            }
            catch (JsonException)
            {
                ResponderJson(context, 400, new
                {
                    ok = false,
                    mensaje = "Los datos recibidos no tienen un formato válido."
                });

                return;
            }

            // Validar información recibida
            if (input == null)
            {
                ResponderJson(context, 400, new
                {
                    ok = false,
                    mensaje = "No se recibieron los datos."
                });

                return;
            }
            // Validar contraseña actual
            if (string.IsNullOrWhiteSpace(input.ContrasenaActual))
            {
                ResponderJson(context, 400, new
                {
                    ok = false,
                    mensaje = "Debe ingresar su contraseña actual."
                });

                return;
            }

            // Validar nueva contraseña
            if (string.IsNullOrWhiteSpace(input.NuevaContrasena))
            {
                ResponderJson(context, 400, new
                {
                    ok = false,
                    mensaje = "La nueva contraseña es obligatoria."
                });

                return;
            }

            // Validar confirmación
            if (string.IsNullOrWhiteSpace(input.ConfirmarContrasena))
            {
                ResponderJson(context, 400, new
                {
                    ok = false,
                    mensaje = "La confirmación de la contraseña es obligatoria."
                });

                return;
            }

            // Validar coincidencia
            if (input.NuevaContrasena != input.ConfirmarContrasena)
            {
                ResponderJson(context, 400, new
                {
                    ok = false,
                    mensaje = "La nueva contraseña y la confirmación de la contraseña no coinciden."
                });

                return;
            }
            // Resolver UsuarioBLL mediante Unity
            IUnityContainer container =
                (IUnityContainer)context.Application["UnityContainer"];

            IUsuarioBLL usuarioBLL = container.Resolve<IUsuarioBLL>();

            // Validar contraseña actual
            byte numRegs = usuarioBLL.ValidarContraseñaActual(
                usuario,
                input.ContrasenaActual.Trim());

            if (numRegs == 0)
            {
                int intentos = context.Session["CambiarPassword_Intentos"] == null
                    ? 0
                    : (int)context.Session["CambiarPassword_Intentos"];

                intentos++;

                context.Session["CambiarPassword_Intentos"] = intentos;

                if (intentos >= 3)
                {
                    context.Session.Remove("CambiarPassword_Intentos");

                    ResponderJson(context, 400, new
                    {
                        ok = false,
                        cerrar = true,
                        mensaje = "Demasiados intentos fallidos.\n\n" +
                                  "Por favor, inténtelo de nuevo más tarde."
                    });

                    return;
                }

                ResponderJson(context, 400, new
                {
                    ok = false,
                    cerrar = false,
                    mensaje = "La contraseña actual es incorrecta."
                });

                return;
            }

            // Contraseña actual correcta: reiniciar contador
            context.Session.Remove("CambiarPassword_Intentos");

            // Generar hash y actualizar contraseña
            byte registrosActualizados = usuarioBLL.ActualizarContraseña(
                usuario,
                input.NuevaContrasena.Trim());

            if (registrosActualizados > 0)
            {
                ResponderJson(context, 200, new
                {
                    ok = true,
                    mensaje = "Contraseña cambiada correctamente."
                });

                return;
            }

            // No se pudo actualizar
            ResponderJson(context, 400, new
            {
                ok = false,
                mensaje = "No se pudo cambiar la contraseña. Verifique que su cuenta esté activa."
            });
        }
        private void ResponderJson(
            HttpContext context,
            int statusCode,
            object respuesta)
        {
            context.Response.StatusCode = statusCode;
            context.Response.Write(JsonConvert.SerializeObject(respuesta));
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