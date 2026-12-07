// Enunciado: Calcular potencia con multiplicaciones, sin pow. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double baseNumero = 0;

        // Factor que se multiplica varias veces.
        int exponente = 0;

        // Signo negativo indica multiplicar su inversa.
        double potencia = 1.0;

        // El producto vacio (exponente 0) vale 1.
        Console.Write("Base y exponente entero: ");
        baseNumero = double.Parse(LeerPalabra());
        exponente = int.Parse(LeerPalabra());

        if ((baseNumero == 0.0) && (exponente < 0))
        {
            Console.WriteLine("No se puede dividir entre cero.");

            return 0;
        }

        int pendientes = exponente;

        if (exponente >= 0)
        {
            while (pendientes > 0)
            {
                potencia *= baseNumero;

                // Equivale a potencia = potencia * base.
                pendientes--;

                // Queda una multiplicacion menos.
            }
        }
        else
        {
            double inversa = 1.0 / baseNumero;

            // Base no nula, comprobada arriba.
            while (pendientes < 0)
            {
                potencia *= inversa;
                pendientes++;

                // Evita negar el minimo int.
            }
        }

        Console.WriteLine($"Resultado: {potencia:g6}");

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
