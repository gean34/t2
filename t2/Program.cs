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
    }
}