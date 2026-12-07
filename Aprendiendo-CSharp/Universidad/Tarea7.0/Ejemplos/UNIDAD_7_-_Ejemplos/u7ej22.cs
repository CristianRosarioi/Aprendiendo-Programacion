// Sigue los datos desde el mensaje «Ubicaciones [0 - para salir]» hasta «Longitud».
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

        ubicaciones = AbrirBinario("lugar.dat", "w");

        Console.Write("Ubicaciones [0 - para salir]\n\n");

        do
        {
            Console.Write("Lugar   : ");
            lugar.nombre = (Console.ReadLine() ?? "");

            if (lugar.nombre.Length >= 40)
                lugar.nombre = lugar.nombre[..(40 - 1)];

            if (string.CompareOrdinal(lugar.nombre, "0") == 0)
            {
                break;
            }

            Console.Write("Latitud : ");
            lugar.latitud = double.Parse(LeerPalabra());
            Console.Write("Longitud: ");
            lugar.longitud = double.Parse(LeerPalabra());
            Console.Read();
            EscribirUbicacion(ubicaciones, lugar);
        }
        while (true);

        ubicaciones?.Dispose();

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
    static void EscribirUbicacion(FileStream? archivo, Ubicacion dato)
    {
        byte[] bloque = new byte[56];

        TextoFijo(dato.nombre, 40).CopyTo(bloque, 0);
        BitConverter.GetBytes(dato.latitud).CopyTo(bloque, 40);
        BitConverter.GetBytes(dato.longitud).CopyTo(bloque, 48);
        archivo!.Write(bloque);
    }

}
