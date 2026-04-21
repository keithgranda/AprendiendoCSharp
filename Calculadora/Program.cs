using System;

namespace Calculadora
{
    class Program 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("==============CALCULADORA INTERACTIVA==============");
            Console.WriteLine();
            
            //Pedir el primer numero
            Console.Write("Ingrese el primer número: ");
            string texto1=Console.ReadLine();
            double numero1 = double.Parse(texto1);

            //Pedir el segundo numero
            Console.Write("\nIngrese el segundo número: ");
            string texto2 = Console.ReadLine();
            double numero2 = double.Parse(texto2);

            //Pedir el radio de un circulo
            Console.Write("\nIngresa el radio del circulo: ");
            double radio = double.Parse(Console.ReadLine());

            double areaCirculo = Math.PI * Math.Pow(radio, 2);

            //Operaciones matemáticas
            double suma = numero1 + numero2;
            double resta = numero1 - numero2;
            double multiplicacion = numero1 * numero2;
            double division = numero1 / numero2;
            double modulo = numero1 % numero2;

            //Mostrar resultados
            Console.WriteLine("\n======== RESULTADOS ========");
            Console.WriteLine(" ");
            Console.WriteLine($"{numero1} + {numero2} = {suma}");
            Console.WriteLine($"{numero1} - {numero2} = {resta}");
            Console.WriteLine($"{numero1} X {numero2} = {multiplicacion}");
            Console.WriteLine($"{numero1} / {numero2} = {division}");
            Console.WriteLine($"{numero1} % {numero2} = {modulo}");

            Console.WriteLine($"\nEl área del círculo con radio {radio} es: {areaCirculo}");

            Console.ReadKey();

        }
    }
}