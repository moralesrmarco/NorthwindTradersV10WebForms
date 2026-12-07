using System;

namespace NorthwindTradersV10Common
{
    public static class ImagenHelper
    {
        public static string ObtenerImagenEmpleado(byte[] fotografia)
        {
            if (fotografia == null || fotografia.Length == 0)
                return "~/images/FotoPerfil.png";

            string tipoImagen;

            if (fotografia.Length >= 2 &&
                fotografia[0] == 0x42 && fotografia[1] == 0x4D)
                tipoImagen = "image/bmp";
            else if (fotografia.Length >= 3 &&
                     fotografia[0] == 0xFF &&
                     fotografia[1] == 0xD8 &&
                     fotografia[2] == 0xFF)
                tipoImagen = "image/jpeg";
            else if (fotografia.Length >= 8 &&
                     fotografia[0] == 0x89 &&
                     fotografia[1] == 0x50 &&
                     fotografia[2] == 0x4E &&
                     fotografia[3] == 0x47 &&
                     fotografia[4] == 0x0D &&
                     fotografia[5] == 0x0A &&
                     fotografia[6] == 0x1A &&
                     fotografia[7] == 0x0A)
                tipoImagen = "image/png";
            else
                return "~/images/FotoPerfil.png";

            return "data:" + tipoImagen + ";base64," +
                   Convert.ToBase64String(fotografia);
        }
    }
}