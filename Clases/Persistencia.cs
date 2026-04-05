using System;
using System.Collections.Generic;
using System.Text.Json;
using System.IO;

namespace FlashCards.Clases
{
    public static class Persistencia
    {
        // Carpeta: C:\Usuarios\TuUsuario\AppData\Roaming\Flashcards
        private static readonly string rutaCarpeta = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Flashcards");

        private static readonly string archivo = Path.Combine(rutaCarpeta, "colecciones.json");

        public static void GuardarColecciones(List<Coleccion> colecciones)
        {
            Directory.CreateDirectory(rutaCarpeta); // Asegura que la carpeta exista

            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(colecciones, opciones);

            File.WriteAllText(archivo, json);
        }

        public static List<Coleccion> CargarColecciones()
        {
            if (!File.Exists(archivo))
                return new List<Coleccion>();

            string json = File.ReadAllText(archivo);
            return JsonSerializer.Deserialize<List<Coleccion>>(json) ?? new List<Coleccion>();
        }

        public static void GuardarAlumno(Alumno alumno)
        {
            string rutaAlumno = Path.Combine(rutaCarpeta, "alumno.json");
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(alumno, opciones);
            File.WriteAllText(rutaAlumno, json);
        }

        public static Alumno CargarAlumno()
        {
            string rutaAlumno = Path.Combine(rutaCarpeta, "alumno.json");
            if (!File.Exists(rutaAlumno))
                return null;
            string json = File.ReadAllText(rutaAlumno);
            return JsonSerializer.Deserialize<Alumno>(json);
        }
        public static void GuardarColeccionAlumno(Coleccion coleccion)
        {
            string rutaColeccionAlumno = Path.Combine(rutaCarpeta, "coleccion_alumno.json");
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(coleccion, opciones);
            File.WriteAllText(rutaColeccionAlumno, json);
        }
    }

}

