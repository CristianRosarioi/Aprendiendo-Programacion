// Sigue los datos desde el mensaje «INICIO DE CAPTURA DE DATOS» hasta «Su nombre».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int TAMANO = 20;
        string nombre = "";
        char pausa = '\0';

        Console.Write("INICIO DE CAPTURA DE DATOS\n\nPulse enter para comenzar");
        pausa = (char)Console.Read();
        Console.Write("\n\nNombre  : ");
        nombre = (Console.ReadLine() ?? "");

        if (nombre.Length >= TAMANO)
            nombre = nombre[..(TAMANO - 1)];

        Console.WriteLine($"\n\nSu nombre: {nombre}");

        return 0;
    }

}
