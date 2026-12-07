// Práctica asescr0: sigue los argumentos, los valores iniciales y el resultado del código.
using System;
using System.IO;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        StreamWriter? escribir = Abrir_w("fff.dat");

        escribir!.Write("\nEscritura de archivo de texto\n");
        escribir!.Write("\nUsando los recursos de fstream\n");
        escribir?.Dispose();

        return 0;
    }

    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
