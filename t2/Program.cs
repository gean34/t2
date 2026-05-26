using System;

class Program
{
    static void Main(string[] args)
    {
        // 1. Entrada de datos y validación de cantidad de notas
        Console.Write("¿Cuántas notas deseas ingresar? ");
        if (!int.TryParse(Console.ReadLine(), out int cantidadNotas) || cantidadNotas <= 0)
        {
            Console.WriteLine("Cantidad no válida de notas.");
            return;
        }

        double[] notasArray = new double[cantidadNotas];

        // Bucle para solicitar y validar cada nota entre 0 y 20
        for (int i = 0; i < cantidadNotas; i++)
        {
            bool esValida = false;
            while (!esValida)
            {
                Console.Write($"Ingresa la nota {i + 1}: ");
                if (double.TryParse(Console.ReadLine(), out double notaIngresada) && notaIngresada >= 0 && notaIngresada <= 20)
                {
                    notasArray[i] = notaIngresada;
                    esValida = true;
                }
                else
                {
                    Console.WriteLine("Nota inválida, ingresa entre 0 y 20.");
                }
            }
        }

        // 2. Llamada a la función por referencia para estadísticas (Promedio, Máx, Mín)
        CalcularEstadisticas(notasArray, out double promedioCalculado, out double notaMaxima, out double notaMinima);
    }
    /// <summary>
    /// Función por referencia usando 'out'.
    /// Calcula promedio, máximo y mínimo recorriendo el arreglo con bucles tradicionales.
    /// </summary>
    static void CalcularEstadisticas(double[] notas, out double promedio, out double max, out double min)
    {
        double sumaTotal = 0;
        max = notas[0];
        min = notas[0];

        for (int i = 0; i < notas.Length; i++)
        {
            sumaTotal += notas[i];
            if (notas[i] > max) max = notas[i];
            if (notas[i] < min) min = notas[i];
        }

        promedio = sumaTotal / notas.Length;
    }
}