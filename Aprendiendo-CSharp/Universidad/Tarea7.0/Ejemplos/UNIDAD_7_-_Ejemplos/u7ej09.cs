// Este programa demuestra el uso de la funcion seekg().
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char ch = '\0';

        // Abre un archivo de solo lectura
        FileStream? file = null;

        file = AbrirBinario("letters.txt", "r");

        // Nos movemos 5 bytes desde el inicio del archivo
        // (al 6to byte) y leemos el caracter que hay ahi
        file!.Seek(5, SeekOrigin.Begin);
        int byteLeido1 = file!.ReadByte();

        if (byteLeido1 >= 0)
        {
            ch = (char)byteLeido1;
        }

        Console.WriteLine($"5 bytes desde el inicio: {ch}");

        // Nos movemos al 10mo byte desde el fin del archivo
        // y leemos el caracter que hay ahi
        file!.Seek(-10, SeekOrigin.End);
        int byteLeido2 = file!.ReadByte();

        if (byteLeido2 >= 0)
        {
            ch = (char)byteLeido2;
        }

        Console.WriteLine($"10mo byte desde el fin: {ch}");

        // Movemos 3 bytes desde la posicion actual
        // (al 4to byte) y leemos el caracter que hay ahi
        file!.Seek(3, SeekOrigin.Current);
        int byteLeido3 = file!.ReadByte();

        if (byteLeido3 >= 0)
        {
            ch = (char)byteLeido3;
        }

        Console.WriteLine($"3 bytes desde la poscion actual: {ch}");
        file?.Dispose();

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
