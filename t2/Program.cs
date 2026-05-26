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

        // 3. Llamada a la función por valor para aprobados (nota >= 12)
        int totalAprobados = CalcularTotalAprobados(notasArray);
        int totalDesaprobados = cantidadNotas - totalAprobados;

        // Cálculos de porcentajes numéricos
        double porcentajeAprobados = ((double)totalAprobados / cantidadNotas) * 100;
        double porcentajeDesaprobados = ((double)totalDesaprobados / cantidadNotas) * 100;

        // 4. Impresión del Reporte del Salón en pantalla
        Console.WriteLine("\n-- Reporte del Salón --");
        
        // Imprimir formato de arreglo [nota1, nota2, ...]
        Console.Write("Notas ingresadas: [");
        for (int i = 0; i < notasArray.Length; i++)
        {
            Console.Write(notasArray[i]);
            if (i < notasArray.Length - 1) Console.Write(", ");
        }
        Console.WriteLine("]");

        // Formato con dos decimales para el promedio (.ToString("F2"))
        Console.WriteLine($"Promedio  :{promedioCalculado.ToString("F2")}");
        Console.WriteLine($"Nota máxima :{notaMaxima}");
        Console.WriteLine($"Nota mínima :{notaMinima}");
        Console.WriteLine();
        Console.WriteLine($"Aprobados  : {totalAprobados} ({porcentajeAprobados.ToString("F2")}%)");
        Console.WriteLine($"Desaprobados : {totalDesaprobados} ({porcentajeDesaprobados.ToString("F2")}%)");

        // Alerta si el porcentaje de desaprobados es mayor al 75%
        if (porcentajeDesaprobados > 75.0)
        {
            Console.WriteLine("\n¡Alerta! Más del 75% del salón ha desaprobado la actividad.");
        }
    }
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
    static int CalcularTotalAprobados(double[] notas)
    {
        int contadorAprobados = 0;
        for (int i = 0; i < notas.Length; i++)
        {
            if (notas[i] >= 12.0)
            {
                contadorAprobados++;
            }
        }
        return contadorAprobados;
    }
}