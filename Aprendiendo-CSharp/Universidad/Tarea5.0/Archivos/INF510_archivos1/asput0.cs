// Sigue los datos desde el mensaje «> Entre un caracter, para terminar CTRL+Z».
using System;
using System.IO;

Console.WriteLine("\n=> Entre un caracter, para terminar CTRL+Z:\n");

using var archivo = new StreamWriter("ggg.dat");
int codigo;

while ((codigo = Console.Read()) >= 0)
{
    char caracter = (char)codigo;

    if (!char.IsWhiteSpace(caracter))
        archivo.Write(caracter);
}
