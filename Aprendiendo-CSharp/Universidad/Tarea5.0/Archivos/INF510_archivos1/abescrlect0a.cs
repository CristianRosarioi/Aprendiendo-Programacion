// Sigue los datos desde el mensaje «ERROR ABRIENDO EL ARCHIVO DE TEXTO».
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        string texto = "Archivos binarios solo como texto.";
        string cad = "";
        FileStream? escr_leer = null;

        escr_leer = AbrirBinario("arch4.bin", "r+");

        if (escr_leer != null)
        {
            escr_leer!.Write(TextoFijo(texto, 35));
            escr_leer!.Seek(0, SeekOrigin.Begin);
            byte[] bloque1 = new System.IO.BinaryReader(escr_leer!, System.Text.Encoding.UTF8, true).ReadBytes(35);

            if (bloque1.Length == 35)
            {
                cad = System.Text.Encoding.UTF8.GetString(bloque1).Split('\0')[0];
            }

            Console.WriteLine($"{cad}");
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
    static byte[] TextoFijo(string texto, int longitud)
    {
        byte[] resultado = new byte[longitud];
        byte[] origen = System.Text.Encoding.UTF8.GetBytes(texto);

        Array.Copy(origen, resultado, Math.Min(origen.Length, longitud));

        return resultado;
    }
}
