using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EXAMEN_FINAL_ALGORITMOS
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Console.WriteLine("EXAMEN FINAL - 008 ALGORITMOS");
            Console.WriteLine("UMG - 2025\n");
            Console.WriteLine("Seleccione una opción:\n");
            Console.WriteLine("1. Mostrar Nombre Completo");
            Console.WriteLine("2. Mostrar Carné");
            Console.WriteLine("3. Mostrar DPI ");
            Console.WriteLine("4. Mostrar Fecha de Nacimiento");
            Console.WriteLine("5. Calcular Factorial de un Número");
            Console.Write("6. Salir");
            
            switch option
            {
                case 1:
                    MostrarNombreCompleto();
                    break;
                case 2:
                    MostrarCarne();
                    break;
                case 3:
                    MostrarDPI();
                    break;
                case 4:
                    MostrarFechaNacimiento();
                    break;
                case 5:
                    CalcularFactorial();
                    break;
                case 6:
                    Console.WriteLine("Saliendo del programa...");
                    break;
                default:
                    Console.WriteLine("Opción no válida. Por favor, seleccione una opción del 1 al 6.");
                    break;
            }









        }
    }
}
