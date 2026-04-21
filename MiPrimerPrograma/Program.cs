using System;

namespace MiPrimerPrograma
{
    class Program
    {
        static void Main(string[] args)
        {
            string nombre = "keith";
            int edad = 31;
            string ciudad = "Chiclayo";

            Console.WriteLine("=== MI PRESENTACIÓN ===");
            Console.WriteLine("Mi nombre es: " + nombre);
            Console.WriteLine("Tengo: " + edad + " años.");
            Console.WriteLine("Vivo en: " + ciudad);
            Console.WriteLine("Estoy aprendiendo CSharp.");
            Console.WriteLine("============================");
            Console.ReadKey();
        }
    }
}