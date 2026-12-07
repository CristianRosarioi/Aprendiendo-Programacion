// Enunciado: Contar cada vocal a/e/i/o/u sin distinguir mayusculas. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "";

        // Incluye espacios si se eligio getline.
        Console.Write("Texto (puede incluir espacios): ");
        texto = (Console.ReadLine() ?? "");

        int aes = 0;
        int ees = 0;
        int ies = 0;
        int oes = 0;
        int ues = 0;

        // Contadores.
        // Textos habituales: size() devuelve bytes y cabe en int.
        int longitud = (int)(texto.Length);

        for (int i = 0; i < longitud; i++)
        {
            // Indices: 0..longitud-1.
            // Convertir a unsigned char ANTES de cctype evita bytes negativos.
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
        }

        Console.WriteLine($"a: {aes}, e: {ees}, i: {ies}, o: {oes}, u: {ues}");

        return 0;
    }

}
