// Sigue los datos desde el mensaje «Entre el numero del mes [1-12]» hasta «Numero de mes incorrecto».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int mes = 0;

        Console.Write("Entre el numero del mes [1-12]: ");
        mes = int.Parse(LeerPalabra());

        if (mes == 1 || mes == 3 || mes == 5 || mes == 7 || mes == 8 || mes == 10 || mes == 12)
        {
            Console.WriteLine("Tiene 31 dias.");
        }
        else if (mes == 2)
        {
            Console.WriteLine("Tiene 28 dias.");
        }
        else if (mes == 4 || mes == 6 || mes == 9 || mes == 11)
        {
            Console.WriteLine("Tiene 30 dias.");
        }
        else
        {
            Console.WriteLine("Numero de mes incorrecto.");
        }

        return 0;
    }

    static string LeerPalabra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        if (Console.In.Peek() < 0)
            throw new System.IO.EndOfStreamException();

        string palabra = "";

        while (Console.In.Peek() >= 0 && !char.IsWhiteSpace((char)Console.In.Peek()))
            palabra += (char)Console.Read();

        return palabra;
    }

}
