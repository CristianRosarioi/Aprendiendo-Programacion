// Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        double num = 123.456;
        double x = 0;
        FileStream? escr_leer = null;

        escr_leer = AbrirBinario("arch4.bin", "r+");

        if (escr_leer != null)
        {
            escr_leer!.Write(BitConverter.GetBytes(num));
            escr_leer!.Seek(0, SeekOrigin.Begin);
            byte[] bloque1 = new System.IO.BinaryReader(escr_leer!, System.Text.Encoding.UTF8, true).ReadBytes(8);

            if (bloque1.Length == 8)
            {
                x = BitConverter.ToDouble(bloque1);
            }

            Console.WriteLine($"{x:g6}");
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
