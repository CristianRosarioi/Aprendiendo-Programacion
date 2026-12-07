// Práctica cstr0: sigue los argumentos, los valores iniciales y el resultado del código.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string cad1 = "Esto es una cadena al estilo C";
        string cad2 = "";
        string cad3 = "";

        // USO DE LA FUNCION strcpy( c2, c1)
        cad2 = cad1;
        cad3 = "Copiando a cad3";

        Console.WriteLine($"\n{cad1}\n\n{cad2}\n\n{cad3}");

        return 0;
    }

}
