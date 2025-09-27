using System;

namespace practica3
{
    public static class VentasSemanales
    {
        public static void Ejecutar()
        {
            const int DIAS = 7;
            double[] ventas = new double[DIAS];
            double suma = 0;
            double max = double.MinValue;
            int diaMax = -1;

            Console.WriteLine("=== VENTAS SEMANALES (7 días) ===");
            for (int i = 0; i < DIAS; i++)
            {
                ventas[i] = LeerDouble($"Ingrese la venta del día {i + 1}: ");
                suma += ventas[i];

                if (ventas[i] > max)
                {
                    max = ventas[i];
                    diaMax = i + 1; 
                }
            }

            double promedio = suma / DIAS;

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Total vendido en la semana: {suma:F2}");
            Console.WriteLine($"Promedio diario: {promedio:F2}");
            Console.WriteLine($"Día con venta máxima: Día {diaMax} (Monto: {max:F2})");
        }

        private static double LeerDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (double.TryParse(s, out double n))
                    return n;

                Console.WriteLine("Entrada inválida. Intente de nuevo.");
            }
        }
    }
}
