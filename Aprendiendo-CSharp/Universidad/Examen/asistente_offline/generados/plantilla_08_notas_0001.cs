// Enunciado: Promediar solo notas aprobadas. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int cantidad = 0;

        // Numero de notas que se leeran.
        int suma = 0;
        int seleccionadas = 0;

        // Acumulador y contador empiezan en 0.
        Console.Write("Cantidad positiva de notas: ");
        cantidad = int.Parse(LeerPalabra());

        while (cantidad <= 0)
        {
            Console.Write("Debe ser positiva. Otra cantidad: ");
            cantidad = int.Parse(LeerPalabra());
        }

        for (int i = 0; i < cantidad; i++)
        {
            int nota = 0;

            // Nota de esta iteracion (se supone entre 0 y 100).
            Console.Write("Nota: ");
            nota = int.Parse(LeerPalabra());

            if (nota >= 70)
            {
                // Solo las aprobadas.
                suma += nota;
                seleccionadas++;
            }
        }

        if (seleccionadas == 0)
        {
            Console.WriteLine("No hay notas seleccionadas; no existe promedio.");
        }
        else
        {
            // Convertir antes de / evita perder decimales por division entera.
            double promedio = (double)(suma) / seleccionadas;

            Console.WriteLine($"Promedio: {promedio:g6}");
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
