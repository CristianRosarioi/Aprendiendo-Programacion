// Lee cada carácter una vez. En el original se consulta eof antes de leer y se imprime por segunda vez el último carácter.
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        FileStream? leer = null;

        leer = AbrirBinario("arch1.dat", "r");

        bool finleer = false;
        char car = '\0';

        while (true)
        {
            int byteLeido1 = leer!.ReadByte();

            finleer = byteLeido1 == -1;

            if (byteLeido1 >= 0)
            {
                car = (char)byteLeido1;
            }

            if (finleer)
            {
                break;
            }

            Console.Write($"{car}");
        }

        leer?.Dispose();

        return 0;
    }

    static FileStream? AbrirBinario(string nombre, string modo)
    {
        try
        {
            FileMode apertura = modo == "a" ? FileMode.Append : modo == "w" ? FileMode.Create : FileMode.Open;
            FileAccess acceso = modo == "r" ? FileAccess.Read : modo == "r+" ? FileAccess.ReadWrite : FileAccess.Write;

            return new FileStream(nombre, apertura, acceso);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
