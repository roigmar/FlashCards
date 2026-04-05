using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashCards.Clases
{
    internal class Palabra
    {
        private string palabra;
        private string coleccion;


        public Palabra(string palabra, string coleccion)
        {
            this.palabra = palabra;
            this.coleccion = coleccion;
        }
        public string GetPalabra()
        {
            return palabra;
        }
        public string GetColeccion()
        {
            return coleccion;
        }

        public bool agregarPalabras(string palabra, string coleccion)
        {
            if (palabra == null || coleccion == null)
            {
                return false;
            }
            Palabra nuevaPalabra = new Palabra(palabra, coleccion);
           

            
            return true;
        }
    }
}
