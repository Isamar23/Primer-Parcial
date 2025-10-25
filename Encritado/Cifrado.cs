using System;
using System.Collections.Generic;
using System.Text;

namespace CifradoSustitucion
{
    public class Cifrado
    {
        private readonly Dictionary<char, char> mapaCifrado;
        private readonly Dictionary<char, char> mapaDescifrado;

        public Cifrado()
        {
            mapaCifrado = new Dictionary<char, char>()
            {
                {'a', 'm'}, {'b', 'n'}, {'c', 'b'}, {'d', 'v'}, {'e', 'c'},
                {'f', 'x'}, {'g', 'z'}, {'h', 'l'}, {'i', 'k'}, {'j', 'j'},
                {'k', 'h'}, {'l', 'g'}, {'m', 'f'}, {'n', 'd'}, {'o', 's'},
                {'p', 'a'}, {'q', 'p'}, {'r', 'o'}, {'s', 'i'}, {'t', 'u'},
                {'u', 'y'}, {'v', 't'}, {'w', 'r'}, {'x', 'e'}, {'y', 'w'},
                {'z', 'q'}
            };

            // Crear el mapa inverso automáticamente
            mapaDescifrado = new Dictionary<char, char>();
            foreach (var par in mapaCifrado)
            {
                mapaDescifrado[par.Value] = par.Key;
            }
        }

        public string Cifrar(string texto)
        {
            StringBuilder resultado = new StringBuilder();

            foreach (char c in texto.ToLower())
            {
                if (mapaCifrado.ContainsKey(c))
                    resultado.Append(mapaCifrado[c]);
                else
                    resultado.Append(c); // Mantiene espacios o símbolos
            }

            return resultado.ToString();
        }

        public string Descifrar(string texto)
        {
            StringBuilder resultado = new StringBuilder();

            foreach (char c in texto.ToLower())
            {
                if (mapaDescifrado.ContainsKey(c))
                    resultado.Append(mapaDescifrado[c]);
                else
                    resultado.Append(c);
            }

            return resultado.ToString();
        }
    }
}
