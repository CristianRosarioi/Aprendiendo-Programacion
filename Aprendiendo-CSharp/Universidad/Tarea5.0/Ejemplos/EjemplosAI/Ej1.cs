// Sigue saludar en el programa y observa la salida «Bienvenido al programa de C».
using System;

class Programa
{
    static void saludar()
    {
        Console.WriteLine("Bienvenido al programa de C++");
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        saludar();

        return 0;
    }

}
