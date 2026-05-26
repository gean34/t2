using System;
class Program
{
    static void Main(string[]args)
    {
    Console.WriteLine("¿Cuantas notas deseas ingresar?");
    if (!int.TryParse(Console.ReadLine(), out int cantidadNotas) || cantidadNotas <= 0)
    {
        Console.WriteLine("cantidad no valida de notas.");
        return;
    }
    double[] notasArray = new double[cantidadNotas];
    for (int i = 0; i < cantidadNotas; i++)
    {
            bool esValida = false;
            while (!esValida)
            {
                Console.Write($"Ingresa la nota {i + 1}:");
                if (double.TryParse(Console.ReadLine(), out double notaIngresada) && notaIngresada >= 0 && notaIngresada <=20)
                {
                    notasArray[i] = notaIngresada;
                    esValida = true;
                }
                else
                {
                    Console.WriteLine("Nota invalida, ingresa entre 0 y 20");
                }
            }
    }
    CalcularEstadisticas(notasArray, out double promedioCalculado, out double notaMaxima, out double notaMinima);
    