// Sigue los datos desde el mensaje «Ingrese un texto» hasta «Alfanumericos (letras y digitos)».
using System;

class Programa
{
    static string texto = "";
    static int mayusculas = 0;
    static int minusculas = 0;
    static int digitos = 0;
    static int puntuacion = 0;
    static int alfanumericos = 0;
    static int i = 0;
    static char caracter = '\0';

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.Write("Ingrese un texto: ");
        texto = (Console.ReadLine() ?? "");

        i = 0;

        while (i < texto.Length)
        {
            caracter = texto[i];

            if (char.IsUpper(caracter))
            {
                mayusculas++;
            }

            if (char.IsLower(caracter))
            {
                minusculas++;
            }

            if (char.IsAsciiDigit(caracter))
            {
                digitos++;
            }

            if ((!char.IsAsciiLetterOrDigit(caracter) && !char.IsWhiteSpace(caracter) && !char.IsControl(caracter)))
            {
                puntuacion++;
            }

            if (char.IsAsciiLetterOrDigit(caracter))
            {
                alfanumericos++;
            }

            i++;
        }

        Console.WriteLine($"Mayusculas: {mayusculas}");
        Console.WriteLine($"Minusculas: {minusculas}");
        Console.WriteLine($"Digitos: {digitos}");
        Console.WriteLine($"Signos de puntuacion: {puntuacion}");
        Console.WriteLine($"Alfanumericos (letras y digitos): {alfanumericos}");

        return 0;
    }

}
