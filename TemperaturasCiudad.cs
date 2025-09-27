using System;

namespace practica3{
    public static class TemperaturasCiudad
    {
        public static void Ejecutar()
        {
            const int DIAS = 10;
            double[] temps = new double[DIAS];
            double suma = 0;
            double max = double.MinValue;
            double min = double.MaxValue;
            int conteoSobre30 = 0;

            Console.WriteLine("=== TEMPERATURAS (10 días) ===");
            for (int i = 0; i < DIAS; i++)
            {
                temps[i] = LeerDouble($"Ingrese la temperatura del día {i + 1}: ");
                double t = temps[i];

                suma += t;
                if (t > max) max = t;
                if (t < min) min = t;
                if (t > 30) conteoSobre30++;
            }

            double promedio = suma / DIAS;

            Console.WriteLine("\n--- Resultados ---");
            Console.WriteLine($"Temperatura más alta: {max:F2} °C");
            Console.WriteLine($"Temperatura más baja: {min:F2} °C");
            Console.WriteLine($"Promedio de temperaturas: {promedio:F2} °C");
            Console.WriteLine($"Días por encima de 30°C: {conteoSobre30}");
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
