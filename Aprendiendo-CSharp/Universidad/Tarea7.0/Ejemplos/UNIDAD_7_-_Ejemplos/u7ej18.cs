// Sigue los datos desde el mensaje «Titulo» hasta «Desea agregar otra cancion (s/n)?».
using System.IO;
using System;

class Programa
{
    class Track
    {
        public int trackId = 0;
        public string titulo = "";
        public int duracion = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Track track = new();
        char continuar = '\0';
        FileStream? musicFile = null;
        int contador = 0;

        musicFile = AbrirBinario("musica.dat", "w");

        do
        {
            track.trackId = contador;
            contador++;

            Console.Write("Titulo         : ");
            track.titulo = (Console.ReadLine() ?? "");

            if (track.titulo.Length >= 40)
                track.titulo = track.titulo[..(40 - 1)];

            Console.Write("Duracion (segs): ");
            track.duracion = int.Parse(LeerPalabra());
            EscribirTrack(musicFile, track);
            Console.Write("\nDesea agregar otra cancion (s/n)? ");
            continuar = (char)Console.Read();
        }
        while (char.ToUpperInvariant(continuar) == 'S');

        musicFile?.Dispose();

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
    static void EscribirTrack(FileStream? archivo, Track dato)
    {
        byte[] bloque = new byte[48];

        BitConverter.GetBytes(dato.trackId).CopyTo(bloque, 0);
        TextoFijo(dato.titulo, 40).CopyTo(bloque, 4);
        BitConverter.GetBytes(dato.duracion).CopyTo(bloque, 44);
        archivo!.Write(bloque);
    }

}
