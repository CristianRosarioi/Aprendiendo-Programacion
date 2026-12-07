// Enunciado: Promediar los múltiplos de 7 de [inicio, final], con inicio < final. Conceptos: validación, while, %, contador, acumulador, promedio decimal. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int inicio = 0;

        // Primer número que será examinado.
        int final = 0;

        // Último número que también será examinado.
        int actual = 0;

        // Avanza de uno en uno sin pasar del final.
        int cantidad = 0;

        // Cuenta SOLO los múltiplos encontrados.
        int suma = 0;

        // Acumula sus valores, no todos los del intervalo.
        Console.Write("Inicio y final (inicio < final): ");
        inicio = int.Parse(LeerPalabra());
        final = int.Parse(LeerPalabra());

        while (inicio >= final)
        {
            Console.Write("Intervalo invalido. Escriba ambos otra vez: ");
            inicio = int.Parse(LeerPalabra());
            final = int.Parse(LeerPalabra());
        }

        actual = inicio;

        // = asigna el punto de partida; == compara igualdad.
        while (actual <= final)
        {
            // <= incluye el límite final.
            if (actual % 7 == 0)
            {
                // % da el residuo; cero indica múltiplo.
                suma += actual;

                // Agrega el valor al total anterior.
                cantidad++;

                // Agrega uno a la cantidad de hallazgos.
            }

            // Evita incrementar int si final es su mayor valor representable.
            if (actual == final)
            {
                break;
            }

            actual++;

            // El progreso garantiza que el ciclo termina.
        }

        if (cantidad == 0)
        {
            Console.WriteLine("No hay multiplos de 7; no existe promedio.");
        }
        else
        {
            // Convertir antes de dividir evita que int / int pierda decimales.
            double promedio = (double)(suma) / cantidad;

            Console.WriteLine($"Cantidad: {cantidad}, suma: {suma}, promedio: {promedio:g6}");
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
