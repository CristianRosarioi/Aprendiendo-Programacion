// Enunciado: Leer una cantidad de enteros, clasificarlos y sumar sus valores. Conceptos: for, contadores, acumulador, if / else if / else. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;

        // Indica cuántas lecturas harán falta.
        int numero = 0;

        // Guarda el valor de la lectura actual.
        int positivos = 0;

        // Contadores comienzan en 0: aún no hay casos.
        int negativos = 0;
        int ceros = 0;
        int suma = 0;

        // Acumulador comienza en 0: elemento neutro de la suma.
        Console.Write("Cantidad positiva de numeros: ");
        cantidad = int.Parse(LeerPalabra());

        while (cantidad <= 0)
        {
            Console.Write("Debe ser positiva. Cantidad: ");
            cantidad = int.Parse(LeerPalabra());
        }

        // La lectura se repite exactamente cantidad veces.
        for (int posicion = 1; posicion <= cantidad; posicion++)
        {
            Console.Write($"Numero {posicion}: ");
            numero = int.Parse(LeerPalabra());

            suma += numero;

            // Equivale a suma = suma + numero (valor variable).
            if (numero > 0)
            {
                positivos++;

                // ++ añade exactamente 1 a un contador.
            }
            else if (numero < 0)
            {
                negativos++;
            }
            else
            {
                ceros++;

                // Si no es positivo ni negativo, vale cero.
            }
        }

        Console.WriteLine($"Positivos: {positivos}, negativos: {negativos}, ceros: {ceros}, suma: {suma}");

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
