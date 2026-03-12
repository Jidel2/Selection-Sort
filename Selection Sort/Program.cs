using System;

class Program
{
    static void Main()
    {
        // Pregunta cuántos productos se van a ingresar
        Console.Write("Cuantos productos desea ingresar: ");
        int n = int.Parse(Console.ReadLine());

        // Se crea el arreglo para almacenar los precios
        int[] precios = new int[n];

        // Ciclo para ingresar los precios
        for (int i = 0; i < n; i++)
        {
            Console.Write("Precio del producto " + (i + 1) + ": ");
            precios[i] = int.Parse(Console.ReadLine());
        }

        // Algoritmo Selection Sort
        for (int i = 0; i < n - 1; i++)
        {
            int minIndex = i; // Se asume que el menor es el actual

            // Buscar el valor mínimo en el resto del arreglo
            for (int j = i + 1; j < n; j++)
            {
                if (precios[j] < precios[minIndex])
                {
                    // Se actualiza el índice del valor mínimo
                    minIndex = j;
                }
            }

            // Intercambio del elemento actual con el mínimo encontrado
            int temp = precios[i];
            precios[i] = precios[minIndex];
            precios[minIndex] = temp;

            // Mostrar el índice donde se encontró el valor mínimo
            Console.WriteLine("Iteracion " + (i + 1) + " minimo en indice: " + minIndex);
        }

        // Mostrar el arreglo final ordenado
        Console.WriteLine("\nLista ordenada:");
        foreach (int p in precios)
            Console.Write(p + " ");
    }
}