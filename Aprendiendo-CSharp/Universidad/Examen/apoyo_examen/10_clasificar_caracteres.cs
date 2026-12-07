// Enunciado: Contar mayúsculas, minúsculas, dígitos, puntuación y alfanuméricos. Conceptos: string, getline, at, size, for y funciones de <cctype>. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "";

        // Guarda toda la línea, sin perder sus espacios.
        int mayusculas = 0;

        // Cada contador comienza en cero: ningún hallazgo.
        int minusculas = 0;
        int digitos = 0;
        int puntuacion = 0;
        int alfanumericos = 0;

        Console.Write("Texto: ");
        texto = (Console.ReadLine() ?? "");

        // Se trabajan líneas habituales cuyo número de bytes cabe en int.
        int longitud = (int)(texto.Length);

        for (int i = 0; i < longitud; i++)
        {
            // at(i) lee la posición i; la primera es 0 y la última longitud-1.
            // cctype exige EOF o un valor representable como unsigned char.
            // Convertir el byte evita pasar un char negativo (comportamiento indefinido).
            int caracter = texto[i];

            if (char.IsUpper((char)(caracter)))
            {
                mayusculas++;
            }

            // Letra mayúscula.
            if (char.IsLower((char)(caracter)))
            {
                minusculas++;
            }

            // Letra minúscula.
            if (char.IsAsciiDigit((char)(caracter)))
            {
                digitos++;
            }

            // Dígito 0 a 9.
            if ((!char.IsAsciiLetterOrDigit((char)(caracter)) && !char.IsWhiteSpace((char)(caracter)) && !char.IsControl((char)(caracter))))
            {
                puntuacion++;
            }

            // Por ejemplo ! , .
            if (char.IsAsciiLetterOrDigit((char)(caracter)))
            {
                alfanumericos++;
            }

            // Letra O dígito.
            // Son if independientes: 'H' es mayúscula Y alfanumérica.
            // ++ agrega uno; == compararía, mientras = asignaría un valor.
        }

        Console.WriteLine($"Mayusculas: {mayusculas}");
        Console.WriteLine($"Minusculas: {minusculas}");
        Console.WriteLine($"Digitos: {digitos}");
        Console.WriteLine($"Puntuacion: {puntuacion}");
        Console.WriteLine($"Alfanumericos: {alfanumericos}");

        return 0;
    }

}
