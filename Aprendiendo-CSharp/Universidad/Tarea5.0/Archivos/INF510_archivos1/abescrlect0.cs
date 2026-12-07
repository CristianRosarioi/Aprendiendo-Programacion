// Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char car = 'F';
        FileStream? escr_leer = null;

        escr_leer = AbrirBinario("arch3.dat", "r+");

        if (escr_leer != null)
        {
            escr_leer!.WriteByte((byte)car);

            // escribe el contenido de car en el archivo
            escr_leer!.Seek(0, SeekOrigin.Begin);

            // va al principio del archivo
            int byteLeido1 = escr_leer!.ReadByte();

            if (byteLeido1 >= 0)
            {
                car = (char)byteLeido1;
            }

            // lee el caracter apuntado
            Console.WriteLine($"\n{car}");

            // muestra el caracter leido
        }
        else
        {
            Console.Write("\nERROR ABRIENDO EL ARCHIVO DE TEXTO\n");
            Environment.Exit(1);
        }

        escr_leer?.Dispose();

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
