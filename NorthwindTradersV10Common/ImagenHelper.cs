using ImageMagick;
using System;
using System.IO;

namespace NorthwindTradersV10Common
{
    public static class ImagenHelper
    {
        private const int TamanoMaximo = 2 * 1024 * 1024;
        public static string ObtenerImagenEmpleado(byte[] fotografia)
        {
            if (fotografia == null || fotografia.Length == 0)
                return "~/images/FotoPerfil.png";

            string tipoImagen = ObtenerTipoImagen(fotografia);

            if (tipoImagen == null)
                return "~/images/FotoPerfil.png";

            return "data:" + tipoImagen + ";base64," +
                   Convert.ToBase64String(fotografia);
        }
        public static bool ValidarFotografia(
            byte[] fotografia,
            string nombreArchivo,
            out string mensaje)
        {
            mensaje = null;

            if (fotografia == null || fotografia.Length == 0)
                return true;

            // Validar tamaño máximo.
            if (fotografia.Length > TamanoMaximo)
            {
                mensaje = "La imagen no puede exceder 2 MB.";
                return false;
            }

            // Obtener extensión del archivo.
            string extension = Path.GetExtension(
                nombreArchivo ?? string.Empty).ToLowerInvariant();

            // Validar extensión permitida.
            string[] extensionesPermitidas =
            {
                ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".webp"
            };

            if (Array.IndexOf(extensionesPermitidas, extension) < 0)
            {
                mensaje = "Selecciona una imagen JPG, PNG, BMP, GIF o WEBP.";
                return false;
            }

            // Identificar el formato real mediante su firma binaria.
            string tipoImagen = ObtenerTipoImagen(fotografia);

            if (tipoImagen == null)
            {
                mensaje = "El archivo seleccionado no contiene una imagen válida.";
                return false;
            }

            // Comprobar que la extensión corresponda al formato real.
            string extensionEsperada;

            switch (tipoImagen)
            {
                case "image/jpeg":
                    extensionEsperada = ".jpg";
                    break;
                case "image/png":
                    extensionEsperada = ".png";
                    break;
                case "image/bmp":
                    extensionEsperada = ".bmp";
                    break;
                case "image/gif":
                    extensionEsperada = ".gif";
                    break;
                case "image/webp":
                    extensionEsperada = ".webp";
                    break;
                default:
                    mensaje = "El formato de imagen no está permitido.";
                    return false;
            }

            bool extensionValida = extension == extensionEsperada ||
                (tipoImagen == "image/jpeg" && extension == ".jpeg");

            if (!extensionValida)
            {
                mensaje = "El formato del archivo no coincide con su contenido.";
                return false;
            }

            return true;
        }
        private static string ObtenerTipoImagen(byte[] fotografia)
        {
            if (fotografia == null || fotografia.Length == 0)
                return null;

            // BMP
            if (fotografia.Length >= 2 &&
                fotografia[0] == 0x42 &&
                fotografia[1] == 0x4D)
                return "image/bmp";

            // JPEG
            if (fotografia.Length >= 3 &&
                fotografia[0] == 0xFF &&
                fotografia[1] == 0xD8 &&
                fotografia[2] == 0xFF)
                return "image/jpeg";

            // PNG
            if (fotografia.Length >= 8 &&
                fotografia[0] == 0x89 &&
                fotografia[1] == 0x50 &&
                fotografia[2] == 0x4E &&
                fotografia[3] == 0x47 &&
                fotografia[4] == 0x0D &&
                fotografia[5] == 0x0A &&
                fotografia[6] == 0x1A &&
                fotografia[7] == 0x0A)
                return "image/png";

            // GIF
            if (fotografia.Length >= 6 &&
                fotografia[0] == 0x47 &&
                fotografia[1] == 0x49 &&
                fotografia[2] == 0x46 &&
                fotografia[3] == 0x38 &&
                (fotografia[4] == 0x37 || fotografia[4] == 0x39) &&
                fotografia[5] == 0x61)
                return "image/gif";

            // WEBP
            if (fotografia.Length >= 12 &&
                fotografia[0] == 0x52 &&
                fotografia[1] == 0x49 &&
                fotografia[2] == 0x46 &&
                fotografia[3] == 0x46 &&
                fotografia[8] == 0x57 &&
                fotografia[9] == 0x45 &&
                fotografia[10] == 0x42 &&
                fotografia[11] == 0x50)
                return "image/webp";

            return null;
        }
        public static byte[] ConvertirWebpAPng(byte[] imagen)
        {
            if (imagen == null || imagen.Length == 0)
                return imagen;

            // Comprobar el formato real de la imagen.
            string tipoImagen = ObtenerTipoImagen(imagen);

            // Si no es WebP, conservar la imagen original.
            if (tipoImagen != "image/webp")
                return imagen;

            using (var imagenes = new MagickImageCollection(imagen))
            {
                if (imagenes.Count == 0)
                    return imagen;

                // Obtener el primer fotograma (también funciona con WebP animados).
                using (var primerFotograma = (MagickImage)imagenes[0].Clone())
                using (var memoria = new MemoryStream())
                {
                    primerFotograma.Write(memoria, MagickFormat.Png);
                    return memoria.ToArray();
                }
            }
        }
        public static string ObtenerImagenCategoria(byte[] imagen)
        {
            if (imagen == null || imagen.Length == 0)
                return "~/images/Categorias.png";

            string tipoImagen = ObtenerTipoImagen(imagen);

            if (tipoImagen == null)
                return "~/images/Categorias.png";

            return "data:" + tipoImagen + ";base64," +
                   Convert.ToBase64String(imagen);
        }
        public static byte[] ConvertirImagenParaReporte(
            byte[] imagen,
            int categoriaId)
        {
            if (imagen == null || imagen.Length == 0)
                return imagen;

            // Retirar el encabezado OLE de los BMP originales
            // de Northwind cuando corresponda.
            if (categoriaId >= 1 && categoriaId <= 8)
                imagen = QuitarEncabezadoBmp(imagen);

            // Identificar el formato después de retirar el encabezado.
            string tipoImagen = ObtenerTipoImagen(imagen);

            // Convertir WebP a PNG.
            if (tipoImagen == "image/webp")
                imagen = ConvertirWebpAPng(imagen);

            return imagen;
        }
        private static byte[] QuitarEncabezadoBmp(byte[] imagen)
        {
            const int encabezadoBmp = 78;

            if (imagen == null ||
                imagen.Length <= encabezadoBmp + 1)
                return imagen;

            if (imagen[encabezadoBmp] != 0x42 ||
                imagen[encabezadoBmp + 1] != 0x4D)
                return imagen;

            byte[] resultado =
                new byte[imagen.Length - encabezadoBmp];

            Buffer.BlockCopy(
                imagen,
                encabezadoBmp,
                resultado,
                0,
                resultado.Length);

            return resultado;
        }
    }
}
