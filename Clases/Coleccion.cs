using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashCards.Clases
{
    public class Coleccion
    {
        public string Nombre { get; set; }
        public List<string> Palabras { get; set; }

        public Coleccion() // Necesario para deserialización
        {
            Palabras = new List<string>();
        }

        public Coleccion(string nombre)
        {
            Nombre = nombre;
            Palabras = new List<string>();
        }

        public void AgregarPalabra(string palabra)
        {
            if (!string.IsNullOrEmpty(palabra) && !Palabras.Contains(palabra))
                Palabras.Add(palabra);
        }

        public bool EliminarPalabra(string palabra)
        {
            var palabraExistente = Palabras.FirstOrDefault(p => p.Equals(palabra, StringComparison.OrdinalIgnoreCase));
            if (palabraExistente != null)
            {
                Palabras.Remove(palabraExistente);
                return true;
            }
            return false;
        }

    }

}

