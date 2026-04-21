using System;

namespace MayorDeEdad 
{
    class Program 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("======= VERIFICADOR DE EDAD =======\n");

            Console.WriteLine("¿Cuántos años tienes?");
            int edad = int.Parse(Console.ReadLine());

            if (edad >= 18)
            {
                Console.WriteLine("Eres mayor de edad.");
                Console.WriteLine("Puedes votar");
            }
            else 
            {
                Console.WriteLine("Eres menor de edad.");
                Console.WriteLine("Aún no puedes votar.");
            }

            Console.ReadKey();
        }
    }
}