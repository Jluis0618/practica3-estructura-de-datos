using System;

namespace practica3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Práctica: Arreglos Unidimensionales";
            while (true)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("   MENÚ DE EJERCICIOS");
                Console.WriteLine("==============================");
                Console.WriteLine("1) Ventas diarias (7 días)");
                Console.WriteLine("2) Temperaturas (10 días)");
                Console.WriteLine("3) Inversión de arreglo (6 números)");
                Console.WriteLine("0) Salir");
                Console.Write("Seleccione una opción: ");

                var op = Console.ReadLine();

                Console.WriteLine();
                switch (op)
                {
                    case "1":
                        VentasSemanales.Ejecutar();
                        break;
                    case "2":
                        TemperaturasCiudad.Ejecutar();
                        break;
                    case "3":
                        InversionArreglo.Ejecutar();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}