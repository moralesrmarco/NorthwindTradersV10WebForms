using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Web;

namespace NorthwindTradersV10WebForms.Helpers
{
    public static class ManejadorErrores
    {
        private static readonly object bloqueo = new object();

        public static void Registrar(Exception excepcion)
        {
            if (excepcion == null)
                return;

            try
            {
                HttpContext contexto = HttpContext.Current;

                string rutaCarpeta = contexto.Server.MapPath("~/App_Data/Logs");

                if (!Directory.Exists(rutaCarpeta))
                    Directory.CreateDirectory(rutaCarpeta);

                string nombreArchivo =
                    "Errores_" + DateTime.Now.ToString("yyyyMMdd") + ".log";

                string rutaArchivo =
                    Path.Combine(rutaCarpeta, nombreArchivo);

                StringBuilder registro = new StringBuilder();

                registro.AppendLine("==================================================");
                registro.AppendLine("Fecha: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                registro.AppendLine("Método HTTP: " + contexto.Request.HttpMethod);
                registro.AppendLine("Ruta: " + contexto.Request.Url.AbsolutePath);
                registro.AppendLine("Tipo de excepción: " + excepcion.GetType().FullName);
                registro.AppendLine("Mensaje: " + excepcion.Message);
                Exception excepcionOriginal = excepcion.GetBaseException();
                registro.AppendLine("Tipo de excepción original: " +
                    excepcionOriginal.GetType().FullName);
                registro.AppendLine("Mensaje original: " +
                    excepcionOriginal.Message);
                registro.AppendLine("Detalle:");
                registro.AppendLine(excepcion.ToString());
                registro.AppendLine();

                lock (bloqueo)
                {
                    File.AppendAllText(
                        rutaArchivo,
                        registro.ToString(),
                        Encoding.UTF8);
                }
            }
            catch (Exception errorRegistro)
            {
                Trace.TraceError(
                    "No fue posible registrar la excepción: " +
                    errorRegistro);
            }
        }
    }
}
