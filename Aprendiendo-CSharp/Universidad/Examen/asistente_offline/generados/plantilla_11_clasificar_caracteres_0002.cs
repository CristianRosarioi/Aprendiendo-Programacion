// Enunciado: Contar categorias seleccionadas en un texto. 
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "";

        // Texto que se recorrera posicion por posicion.
        Console.Write("Texto (puede incluir espacios): ");
        texto = (Console.ReadLine() ?? "");

        int mayusculas = 0;

        // Contador inicial.
        int minusculas = 0;

        // Contador inicial.
        int digitos = 0;

        // Contador inicial.
        int puntuacion = 0;

        // Contador inicial.
        int alfanumericos = 0;

        // Contador inicial.
        // Textos habituales: size() devuelve bytes y cabe en int.
        int longitud = (int)(texto.Length);

        for (int i = 0; i < longitud; i++)
        {
            // Indices: 0..longitud-1.
            // cctype acepta EOF o un byte convertible a unsigned char.
            // Convertir ANTES impide pasar un char negativo.
            int caracter = texto[i];

            if (char.IsUpper((char)(caracter)))
            {
                mayusculas++;
            }

            if (char.IsLower((char)(caracter)))
            {
                minusculas++;
            }

            if (char.IsAsciiDigit((char)(caracter)))
            {
                digitos++;
            }

            if ((!char.IsAsciiLetterOrDigit((char)(caracter)) && !char.IsWhiteSpace((char)(caracter)) && !char.IsControl((char)(caracter))))
            {
                puntuacion++;
            }

            if (char.IsAsciiLetterOrDigit((char)(caracter)))
            {
                alfanumericos++;
            }

            // if independientes: 'A' es mayuscula Y alfanumerica.
        }

        Console.WriteLine($"Mayusculas: {mayusculas}");
        Console.WriteLine($"Minusculas: {minusculas}");
        Console.WriteLine($"Digitos: {digitos}");
        Console.WriteLine($"Puntuacion: {puntuacion}");
        Console.WriteLine($"Alfanumericos: {alfanumericos}");

        return 0;
    }

}
