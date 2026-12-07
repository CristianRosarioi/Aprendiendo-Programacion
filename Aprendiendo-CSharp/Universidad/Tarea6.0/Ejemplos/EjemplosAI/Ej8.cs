// Sigue los datos desde el mensaje «Valor almacenado» hasta «Nuevo valor».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] numero = Array.Empty<int>();

        // Reservar memoria dinamicamente
        numero = new int[1];

        // Guardar un valor en esa memoria
        numero[0] = 100;

        Console.WriteLine($"Valor almacenado: {numero[0]}");

        // Modificar el valor
        numero[0] = 250;

        Console.WriteLine($"Nuevo valor: {numero[0]}");

        // Liberar la memoria
        // La memoria se libera cuando el arreglo deja de tener referencias.
        numero = Array.Empty<int>();

        return 0;
    }

}
