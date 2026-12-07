// Sigue los datos desde el mensaje «La 3ra fecha es» hasta «Fecha».
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        const int BYTES_READ_WRITE = 8;
        string fecha = "";
        long bytes = 0;
        long skip = 0;
        FileStream? file = null;

        file = AbrirBinario("fechas.txt", "r+");

        file!.Seek(16, SeekOrigin.Begin);
        byte[] bloque1 = new System.IO.BinaryReader(file!, System.Text.Encoding.UTF8, true).ReadBytes(BYTES_READ_WRITE);

        if (bloque1.Length == BYTES_READ_WRITE)
        {
            fecha = System.Text.Encoding.UTF8.GetString(bloque1).Split('\0')[0];
        }

        Console.WriteLine($"La 3ra fecha es: {fecha}");
        file!.Seek((long)((6 * BYTES_READ_WRITE)), SeekOrigin.Begin);
        byte[] bloque2 = new System.IO.BinaryReader(file!, System.Text.Encoding.UTF8, true).ReadBytes(BYTES_READ_WRITE);

        if (bloque2.Length == BYTES_READ_WRITE)
        {
            fecha = System.Text.Encoding.UTF8.GetString(bloque2).Split('\0')[0];
        }

        Console.WriteLine($"La 7ma fecha es: {fecha}");
        file!.Seek(0, SeekOrigin.End);

        bytes = file!.Position;

        Console.Write($"\nEl archivo tiene {bytes} bytes.\n");
        Console.Write("\nEntre una nueva fecha (YYYYMMDD): ");
        fecha = (Console.ReadLine() ?? "");

        if (fecha.Length >= 9)
            fecha = fecha[..(9 - 1)];

        file!.Write(TextoFijo(fecha, BYTES_READ_WRITE));

        bytes += BYTES_READ_WRITE;

        file!.Seek(0, SeekOrigin.Begin);

        skip = 0;

        while ((skip * BYTES_READ_WRITE) != bytes)
        {
            file!.Seek(skip * BYTES_READ_WRITE, SeekOrigin.Begin);
            byte[] bloque3 = new System.IO.BinaryReader(file!, System.Text.Encoding.UTF8, true).ReadBytes(BYTES_READ_WRITE);

            if (bloque3.Length == BYTES_READ_WRITE)
            {
                fecha = System.Text.Encoding.UTF8.GetString(bloque3).Split('\0')[0];
            }

            skip++;

            Console.WriteLine($"Fecha {skip}: {fecha}");
        }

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
    static byte[] TextoFijo(string texto, int longitud)
    {
        byte[] resultado = new byte[longitud];
        byte[] origen = System.Text.Encoding.UTF8.GetBytes(texto);

        Array.Copy(origen, resultado, Math.Min(origen.Length, longitud));

        return resultado;
    }
}
