// Enunciado: Contar por separado a, e, i, o, u sin distinguir mayúsculas. Conceptos: string, recorrido por posición, contadores, tolower de <cctype>. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "";

        // Incluye también espacios, que no son vocales.
        int aes = 0;
        int ees = 0;
        int ies = 0;
        int oes = 0;
        int ues = 0;

        // Los contadores comienzan en cero porque aún no se han visto vocales.
        Console.Write("Texto: ");
        texto = (Console.ReadLine() ?? "");

        int longitud = (int)(texto.Length);

        // Texto de tamaño habitual.
        for (int i = 0; i < longitud; i++)
        {
            // Se lee desde índice 0 hasta longitud-1, sin salir de la cadena.
            // tolower requiere byte no negativo: la conversión evita un char negativo.
            int letra = char.ToLowerInvariant(texto[i]);

            if (letra == 'a')
            {
                aes++;
            }
            else if (letra == 'e')
            {
                ees++;
            }
            else if (letra == 'i')
            {
                ies++;
            }
            else if (letra == 'o')
            {
                oes++;
            }
            else if (letra == 'u')
            {
                ues++;
            }

            // == compara; = asignaría. ++ añade un caso al contador elegido.
        }

        Console.WriteLine($"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}");

        return 0;
    }

}
