// Sigue los datos desde el mensaje «Entre datos de contacto (0 - Salir)» hasta «Nombre».
using System.IO;
using System;

class Programa
{
    class Contacto
    {
        public string nombre = "";
        public int edad = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Contacto contc = new();
        FileStream? datos = null;

        datos = AbrirBinario("contacto.dat", "a");

        Console.Write("Entre datos de contacto (0 - Salir):\n");

        do
        {
            Console.Write("\nNombre: ");
            contc.nombre = (Console.ReadLine() ?? "");

            if (contc.nombre.Length >= 30)
                contc.nombre = contc.nombre[..(30 - 1)];

            if (string.CompareOrdinal(contc.nombre, "0") == 0)
            {
                break;
            }

            Console.Write("Edad  : ");
            contc.edad = int.Parse(LeerPalabra());
            Console.Read();
            EscribirContacto(datos, contc);
        }
        while (true);

        datos?.Dispose();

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
    static void EscribirContacto(FileStream? archivo, Contacto dato)
    {
        byte[] bloque = new byte[36];

        TextoFijo(dato.nombre, 30).CopyTo(bloque, 0);
        BitConverter.GetBytes(dato.edad).CopyTo(bloque, 32);
        archivo!.Write(bloque);
    }

}
