using System;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging; 
using System.Windows.Forms;   

namespace Proyecto_Panaderia.Backend.Util
{
    public static class ImageHelper
    {
        public static byte[] ImageToBytes(Image img)
        {
            if (img == null) return null;
            using (var ms = new MemoryStream())
            {
                img.Save(ms, ImageFormat.Png);
                return ms.ToArray();
            }
        }

        public static Image BytesToImage(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                using (var ms = new MemoryStream(bytes))
                {
                    return new Bitmap(ms);
                }
            }
            catch { return null; }
        }

        // MÉTODOS PARA EL SISTEMA DE ARCHIVOS

        // LÓGICA DE BÚSQUEDA 
        private static string CarpetaImagenes
        {
            get
            {
                string nombreCarpeta = "panes_img";
                string rutaBase = Application.StartupPath; 

                // 1. Buscar en la misma carpeta del .exe 
                string rutaProduccion = Path.Combine(rutaBase, nombreCarpeta);

                // Si ya existe la carpeta en bin/Debug, úsala directamente.
                if (Directory.Exists(rutaProduccion)) return rutaProduccion;

                // 2. Buscar hacia atrás 
                DirectoryInfo directorioActual = new DirectoryInfo(rutaBase);
                for (int i = 0; i < 5; i++)
                {
                    if (directorioActual == null) break;
                    string posibleRuta = Path.Combine(directorioActual.FullName, nombreCarpeta);
                    if (Directory.Exists(posibleRuta)) return posibleRuta;
                    directorioActual = directorioActual.Parent;
                }

                return rutaProduccion;
            }
        }

        public static void InitCarpeta()
        {
            if (!Directory.Exists(CarpetaImagenes))
            {
                try { Directory.CreateDirectory(CarpetaImagenes); } catch { }
            }
        }

        public static string GuardarImagen(string rutaOrigen)
        {
            InitCarpeta();

            if (string.IsNullOrEmpty(rutaOrigen) || !File.Exists(rutaOrigen)) return null;

            // Usamos el nombre real del archivo
            string nombreOriginal = Path.GetFileName(rutaOrigen);

            string rutaDestino = Path.Combine(CarpetaImagenes, nombreOriginal);

            try
            {
                // El 'true' al final permite SOBRESCRIBIR si ya existe una imagen con ese nombre. Útil para editar imagenes
                File.Copy(rutaOrigen, rutaDestino, true);

                return nombreOriginal; // Devolvemos el nombre para guardarlo en la BD
            }
            catch
            {
                return null;
            }
        }

        // Obtiene la ruta completa para cargarla en un PictureBox
        public static string ObtenerRuta(string nombreImagen)
        {
            if (string.IsNullOrEmpty(nombreImagen)) return null;
            string ruta = Path.Combine(CarpetaImagenes, nombreImagen);
            if (File.Exists(ruta)) return ruta;
            return null;
        }

        // MÉTODO PARA BORRAR IMAGEN FÍSICA
        public static bool EliminarImagen(string nombreImagen)
        {
            try
            {
                string ruta = ObtenerRuta(nombreImagen);

                if (!string.IsNullOrEmpty(ruta) && File.Exists(ruta))
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    File.Delete(ruta);
                    return true;
                }
            }
            catch
            {
                return false;
            }
            return false;
        }

        public static string RutaActual => CarpetaImagenes;
    }
}