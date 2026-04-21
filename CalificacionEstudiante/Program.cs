using System;
using System.Globalization;

namespace CalificacionEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔===========================================╗");
            Console.WriteLine("╠         Calificacion de Estudiantes       ╣");
            Console.WriteLine("╚===========================================╝");

            decimal calificacion;

            Console.WriteLine("Ingrese calificación del Estudiante: ");
            calificacion= Convert.ToDecimal(Console.ReadLine(),CultureInfo.InvariantCulture);

            if (calificacion >= 70) 
            {
                Console.WriteLine("El estudiante ha aprobado.!!");
            }
            else
            {
                Console.WriteLine("Estudiante reprobado.!!");
            }
            Console.ReadKey();
        }
    }
}