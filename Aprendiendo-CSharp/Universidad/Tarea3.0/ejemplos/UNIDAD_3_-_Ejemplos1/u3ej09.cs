// Sigue los datos desde el mensaje «Caracter de prueba» hasta «Es un caracter imprimible?».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string msj = "Programando con C++ en INF-510";
        char CHR = msj[8];

        Console.WriteLine($"Caracter de prueba: {CHR}\n");
        Console.WriteLine($"Es alfabetico? {((((char.IsAsciiLetter(CHR)) ? "Si" : "No")))}");
        Console.WriteLine($"Es alfanumerico? {((((char.IsAsciiLetterOrDigit(CHR)) ? "Si" : "No")))}");
        Console.WriteLine($"Es un digito? {((((char.IsAsciiDigit(CHR)) ? "Si" : "No")))}");
        Console.WriteLine($"Esta en minuscula? {((((char.IsLower(CHR)) ? "Si" : "No")))}");
        Console.WriteLine($"Esta en mayuscula? {((((char.IsUpper(CHR)) ? "Si" : "No")))}");
        Console.WriteLine($"Es un espacio en blanco? {((((char.IsWhiteSpace(CHR)) ? "Si" : "No")))}");
        Console.WriteLine($"Es un caracter imprimible? {((((!char.IsControl(CHR)) ? "Si" : "No")))}");

        return 0;
    }

}
