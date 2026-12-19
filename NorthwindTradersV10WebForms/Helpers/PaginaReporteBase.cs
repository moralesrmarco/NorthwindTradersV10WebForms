using System;
using System.Linq;
using System.Web.Security;
using System.Web.UI;
using Unity;

namespace NorthwindTradersV10WebForms.Helpers
{
    public abstract class PaginaReporteBase : Page
    {
        private bool _esRespuestaArchivo;

        // Cada reporte debe indicar el permiso que necesita.
        protected virtual int PermisoRequerido => 0;

        protected virtual int[] PermisosPermitidos =>
            PermisoRequerido > 0
                ? new[] { PermisoRequerido }
                : Array.Empty<int>();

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

        //private bool ValidarAcceso()
        //{
        //    // Comprobar autenticación.
        //    if (Context.User == null ||
        //        Context.User.Identity == null ||
        //        !Context.User.Identity.IsAuthenticated)
        //    {
        //        FormsAuthentication.RedirectToLoginPage();
        //        return false;
        //    }

        //    // Recuperar la identidad de Forms Authentication.
        //    FormsIdentity identidad =
        //        Context.User.Identity as FormsIdentity;

        //    if (identidad == null || identidad.Ticket == null)
        //    {
        //        FormsAuthentication.RedirectToLoginPage();
        //        return false;
        //    }

        //    // Recuperar los permisos del ticket.
        //    string userData = identidad.Ticket.UserData;

        //    if (string.IsNullOrWhiteSpace(userData))
        //    {
        //        DenegarAcceso();
        //        return false;
        //    }

        //    string[] datos = userData.Split('|');

        //    if (datos.Length < 3 ||
        //        string.IsNullOrWhiteSpace(datos[2]))
        //    {
        //        DenegarAcceso();
        //        return false;
        //    }

        //    // Comprobar el permiso requerido.
        //    string[] permisos = datos[2].Split(',');

        //    foreach (string permiso in permisos)
        //    {
        //        if (int.TryParse(permiso, out int permisoId) &&
        //            permisoId == PermisoRequerido)
        //        {
        //            return true;
        //        }
        //    }

        //    DenegarAcceso();
        //    return false;
        //}

        private bool ValidarAcceso()
        {
            // Comprobar autenticación.
            if (Context.User == null ||
                Context.User.Identity == null ||
                !Context.User.Identity.IsAuthenticated)
            {
                FormsAuthentication.RedirectToLoginPage();
                return false;
            }

            // Obtener la página maestra.
            SiteMaster master = Master as SiteMaster;

            // Obtener los permisos permitidos.
            int[] permisos = PermisosPermitidos;

            // Comprobar que la página tenga permisos definidos
            // y que el usuario tenga al menos uno.
            if (master == null ||
                permisos == null ||
                permisos.Length == 0 ||
                !permisos.Any(master.TienePermiso))
            {
                DenegarAcceso();
                return false;
            }

            return true;
        }

        private void DenegarAcceso()
        {
            _esRespuestaArchivo = true;

            Response.Redirect(
                "~/Account/AccessDenied.aspx",
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        // Enviar el archivo generado al navegador.
        protected void EnviarArchivoReporte(
            byte[] archivo,
            string formato,
            string nombreArchivoBase)
        {
            if (archivo == null || archivo.Length == 0)
            {
                throw new ArgumentException(
                    "El archivo del reporte está vacío.",
                    nameof(archivo));
            }

            if (string.IsNullOrWhiteSpace(formato))
            {
                ResponderFormatoInvalido();
                return;
            }

            if (string.IsNullOrWhiteSpace(nombreArchivoBase))
            {
                throw new ArgumentException(
                    "El nombre del archivo es obligatorio.",
                    nameof(nombreArchivoBase));
            }

            string contentType;
            string extension;
            string disposicion;

            switch (formato.Trim().ToUpperInvariant())
            {
                case "PDF":
                    contentType = "application/pdf";
                    extension = ".pdf";
                    disposicion = "inline";
                    break;

                case "EXCEL":
                    contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    extension = ".xlsx";
                    disposicion = "attachment";
                    break;

                case "WORD":
                    contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    extension = ".docx";
                    disposicion = "attachment";
                    break;

                default:
                    ResponderFormatoInvalido();
                    return;
            }

            nombreArchivoBase = System.IO.Path.GetFileName(
                nombreArchivoBase);

            nombreArchivoBase = nombreArchivoBase
                .Replace("\"", "")
                .Replace("\r", "")
                .Replace("\n", "");

            nombreArchivoBase = nombreArchivoBase.Trim();

            if (string.IsNullOrWhiteSpace(nombreArchivoBase) ||
                nombreArchivoBase == "." ||
                nombreArchivoBase == "..")
            {
                throw new ArgumentException(
                    "El nombre del archivo no es válido.",
                    nameof(nombreArchivoBase));
            }

            _esRespuestaArchivo = true;

            Response.Clear();
            Response.BufferOutput = true;
            Response.ContentType = contentType;

            Response.AddHeader(
                "Content-Disposition",
                $"{disposicion}; filename=\"{nombreArchivoBase}{extension}\"");

            Response.OutputStream.Write(
                archivo, 0, archivo.Length);

            Context.ApplicationInstance.CompleteRequest();
        }

        // Responder cuando se solicita un formato no admitido.
        protected void ResponderFormatoInvalido()
        {
            ResponderSolicitudInvalida(
                "Formato de reporte no válido.");
        }

        // Responder cuando los parámetros de la solicitud no son válidos.
        protected void ResponderSolicitudInvalida(string mensaje)
        {
            _esRespuestaArchivo = true;

            Response.Clear();
            Response.StatusCode = 400;
            Response.StatusDescription = mensaje;
            Response.TrySkipIisCustomErrors = true;

            Context.ApplicationInstance.CompleteRequest();
        }

        // Responder cuando el registro solicitado no existe.
        protected void ResponderNoEncontrado(string mensaje)
        {
            _esRespuestaArchivo = true;

            Response.Clear();
            Response.StatusCode = 404;
            Response.StatusDescription = mensaje;
            Response.TrySkipIisCustomErrors = true;

            Context.ApplicationInstance.CompleteRequest();
        }
        // Evitar que WebForms agregue HTML al archivo generado.
        protected override void Render(HtmlTextWriter writer)
        {
            if (_esRespuestaArchivo)
                return;

            base.Render(writer);
        }
        protected bool TryObtenerFormatoReporte(out string formato)
        {
            formato = (Request.QueryString["formato"] ?? string.Empty)
                .Trim()
                .ToUpperInvariant();

            if (formato == "PDF" ||
                formato == "EXCEL" ||
                formato == "WORD")
            {
                return true;
            }

            ResponderFormatoInvalido();
            return false;
        }
        protected T ObtenerServicio<T>()
        {
            var container = Application["UnityContainer"] as IUnityContainer;

            if (container == null)
            {
                throw new InvalidOperationException(
                    "No se encuentra configurado el contenedor de dependencias.");
            }

            return container.Resolve<T>();
        }
    }
}
