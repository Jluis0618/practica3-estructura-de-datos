using System;

namespace practica3
{
    public static class InversionArreglo
    {
        public static void Ejecutar()
        {
            const int N = 6;
            int[] datos = new int[N];

            Console.WriteLine("=== INVERSIÓN DE ARREGLO (6 números) ===");
            for (int i = 0; i < N; i++)
            {
                datos[i] = LeerInt($"Ingrese el número {i + 1}: ");
            }

            Console.WriteLine("\nArreglo en orden inverso:");
            for (int i = N - 1; i >= 0; i--)
            {
                Console.Write($"{datos[i]} ");
            }

            Console.WriteLine();
        }

        private static int LeerInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (int.TryParse(s, out int n))
                    return n;

                Console.WriteLine("Entrada inválida. Intente de nuevo.");
            }
        }
    }
}
