using System;

namespace CifradoSustitucion
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CIFRADO POR SUSTITUCIÓN ===");
            Console.Write("Ingrese una palabra: ");
            string palabra = Console.ReadLine();

            Cifrado cifrador = new Cifrado();

            string palabraCifrada = cifrador.Cifrar(palabra);
            Console.WriteLine("\nPalabra cifrada: " + palabraCifrada);

            string palabraDescifrada = cifrador.Descifrar(palabraCifrada);
            Console.WriteLine("Palabra descifrada: " + palabraDescifrada);

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
