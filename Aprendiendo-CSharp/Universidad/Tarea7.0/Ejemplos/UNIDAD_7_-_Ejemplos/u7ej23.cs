// Sigue byteNumero, muestraUbicacion en el programa y observa la salida «Existe».
using System.IO;
using System;

class Programa
{
    class Ubicacion
    {
        public string nombre = "";
        public double latitud = 0;
        public double longitud = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Ubicacion lugar = new();
        FileStream? ubicaciones = null;
        long bytes = 0;
        int pos = 0;

        ubicaciones = AbrirBinario("lugar.dat", "r");

        if (ubicaciones != null)
        {
            ubicaciones!.Seek(0, SeekOrigin.End);

            bytes = ubicaciones!.Position;

            Console.Write($"Existen {bytes / 56} ubicaciones, cual desea visualizar (1 - {bytes / 56})? [0 - Salir]\n\n");

            do
            {
                Console.Write("Ubicacion No.: ");
                pos = int.Parse(LeerPalabra());

                if (pos == 0)
                {
                    break;
                }
                else if ((pos > bytes / 56) || (pos < 0))
                {
                    Console.Write("Numero de ubicacion incorrecto.\n\n");
                    continue;
                }

                ubicaciones!.Seek(byteNumero(pos), SeekOrigin.Begin);
                Ubicacion? registroLeido0 = LeerUbicacion(ubicaciones);

                if (registroLeido0 != null)
                {
                    lugar = registroLeido0;
                }

                muestraUbicacion(lugar);
            }
            while (true);
        }

        ubicaciones?.Dispose();

        return 0;
    }

    static long byteNumero(int recNumero)
    {
        return 56 * (recNumero - 1);
    }

    static void muestraUbicacion(Ubicacion record)
    {
        Console.WriteLine($"{record.nombre} -> Latitud: {record.latitud:g6} Longitud: {record.longitud:g6}\n");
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
    static Ubicacion? LeerUbicacion(FileStream? archivo)
    {
        byte[] bloque = new byte[56];

        if (archivo == null || archivo.ReadAtLeast(bloque, 56, false) != 56)
        {
            return null;
        }

        var dato = new Ubicacion();

        dato.nombre = System.Text.Encoding.UTF8.GetString(bloque, 0, 40).Split('\0')[0];
        dato.latitud = BitConverter.ToDouble(bloque, 40);
        dato.longitud = BitConverter.ToDouble(bloque, 48);

        return dato;
    }

}
