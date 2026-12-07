// Sigue los datos desde el mensaje «retorna | length -> msj.length()» hasta «msj.erase(2, 1);».
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string una = "Lo unico que no cambia es el cambio.";
        string msj = "Vive como si fueras a morir manana, ";

        msj += "aprende como si fueras a vivir para siempre.";

        Console.WriteLine($"retorna | length -> msj.length(): {msj.Length}");
        Console.WriteLine($"retorna | empty  -> msj.empty() : {(((msj.Length == 0) ? 1 : 0))}");
        Console.WriteLine($"retorna | at     -> msj.at(int) : {msj[7]}");
        Console.WriteLine($"retorna | substr -> msj.substr(2, 4): {msj.Substring(2, 4)}");
        Console.WriteLine($"retorna | substr -> msj.substr(70): {msj.Substring(70)}");
        Console.WriteLine($"retorna | size   -> msj.size()    : {msj.Length}");
        Console.WriteLine($"retorna | data   -> msj.data()    : {msj}");
        Console.WriteLine($"retorna | c_str  -> msj.c_str()   : {msj}");
        Console.WriteLine($"retorna | find   -> msj.find(char, int): {msj.IndexOf('z')}");
        Console.Write("msj.push_back('Z'); \n");

        msj += 'Z';

        Console.WriteLine($"{msj}");
        Console.Write("msj.insert(2, '@'); \n");

        msj = msj.Insert(2, "@**@");

        Console.WriteLine($"{msj}");
        Console.Write("msj.erase(2, 1); \n");

        msj = msj.Remove(2, 1);

        Console.WriteLine($"{msj}");

        (msj, una) = (una, msj);
        (msj, una) = (una, msj);

        Console.WriteLine($"{msj}");

        return 0;
    }

}
