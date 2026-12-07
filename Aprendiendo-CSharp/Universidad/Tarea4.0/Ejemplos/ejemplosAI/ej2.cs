// Sigue los datos desde el mensaje «Cantidad de numeros» hasta «El numero mayor es».
using System;
using System.Collections.Generic;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        List<int> numeros = new();
        int cantidad = 0;
        int numero = 0;
        int mayor = 0;
        int contador = 0;
        int i = 0;

        Console.Write("Cantidad de numeros: ");
        cantidad = int.Parse(LeerPalabra());

        while (cantidad < 0)
        {
            Console.Write("La cantidad no puede ser negativa: ");
            cantidad = int.Parse(LeerPalabra());
        }

        contador = 0;

        while (contador < cantidad)
        {
            Console.Write($"Numero {contador + 1}: ");
            numero = int.Parse(LeerPalabra());
            numeros.Add(numero);

            contador++;
        }

        if (numeros.Count == 0)
        {
            Console.WriteLine("No se ingresaron numeros.");
        }
        else
        {
            mayor = numeros[0];
            i = 1;

            while (i < numeros.Count)
            {
                if (numeros[i] > mayor)
                {
                    mayor = numeros[i];
                }

                i++;
            }

            Console.WriteLine($"El numero mayor es: {mayor}");
        }

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

}
