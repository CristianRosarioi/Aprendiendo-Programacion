// Práctica u6ej11: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numeros = Array.Empty<int>();

        // Obtiene un arreglo de 5 numeros aleatorios
        numeros = getRandomNums(5, 10);

        // Despliega los numeros
        for (int contador = 0; contador < 5; contador++)
        {
            Console.WriteLine($"{numeros[contador]}");
        }

        // Libera la memoria
        // La memoria se libera cuando el arreglo deja de tener referencias.
        numeros = Array.Empty<int>();

        return 0;
    }

    static int[] getRandomNums(int num, int divisor)
    {
        int[] arr = Array.Empty<int>();

        // Arreglo para almacenar los numeros
        // Retorna NULL si num es cero o negativo
        if (num <= 0)
        {
            return null;
        }

        // Asigna dinamicamente el arreglo
        arr = new int[num];

        // Coloca la semilla para la generacion aleatoria de los numeros
        // El generador de números aleatorios ya se inicializa al arrancar.
        // Poblar el arreglo con numeros aleatorios
        for (int contador = 0; contador < num; contador++)
        {
            arr[contador] = Random.Shared.Next() % divisor + 1;
        }

        // Retorna el puntero
        return arr;
    }

}
