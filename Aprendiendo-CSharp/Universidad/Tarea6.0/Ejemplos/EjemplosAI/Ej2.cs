// Sigue los datos desde el mensaje «Direccion de edad» hasta «Valor apuntado por ptr». Las ubicaciones se muestran como etiquetas de variable e índice.
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int[] edad = new int[] { 20 };
        int[] ptr = edad;

        Console.WriteLine($"Edad: {edad[0]}");
        Console.WriteLine($"Direccion de edad: edad[{0}]");
        Console.WriteLine($"Contenido de ptr: edad[{0}]");
        Console.WriteLine($"Valor apuntado por ptr: {ptr[0]}");

        return 0;
    }

}
