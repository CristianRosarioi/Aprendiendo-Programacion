// Sigue los datos desde el mensaje «INTRODUZCA LOS SIGUIENTES DATOS» hasta «Su nombre».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int TAMANO = 20;
        string nombre = "";

        Console.WriteLine("INTRODUZCA LOS SIGUIENTES DATOS\n");
        Console.Write("Nombre  : ");
        nombre = (Console.ReadLine() ?? "");

        if (nombre.Length >= TAMANO)
            nombre = nombre[..(TAMANO - 1)];

        Console.WriteLine($"\n\nSu nombre: {nombre}");

        return 0;
    }

}
