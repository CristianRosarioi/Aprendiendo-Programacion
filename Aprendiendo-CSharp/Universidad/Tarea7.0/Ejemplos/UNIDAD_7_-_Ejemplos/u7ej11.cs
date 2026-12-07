// Este programa demuestra el uso de la funcion tellg
using System.IO;
using System;

class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        long offset = 0;

        // Almacena la posicion a la que nos moveremos
        long numBytes = 0;

        // Almacena el tamanao del archivo
        char ch = '\0';

        // Almacena un caracter
        char again = '\0';

        // Almacena S o N
        // Abrir el archivo de solo lectura
        FileStream? file = null;

        file = AbrirBinario("letters.txt", "r");

        // Determinar el numero de bytes en el archivo
        file!.Seek(0, SeekOrigin.End);

        numBytes = file!.Position;

        Console.Write($"El archivo tiene {numBytes} bytes.\n");

        // Volvemos al inicio del archivo
        file!.Seek(0, SeekOrigin.Begin);

        // Permitir al usuario que se mueva libremente en el archivo
        do
        {
            // Muestra la posicion actual
            Console.WriteLine($"Posicion actual: {file!.Position}");

            // Pide el numero de byte al usuario
            Console.Write("Entre la posicion (offset) a la que quiere moverse desde el inicio: ");
            offset = long.Parse(LeerPalabra());

            // Nos movemos a la posicion especificada por el usuario
            // y desplegamos el caracter que hay en ella
            if (offset >= numBytes)
            {
                Console.Write("No puede leer una posicion luego del fin del archivo.\n");
            }
            else
            {
                file!.Seek(offset, SeekOrigin.Begin);
                int byteLeido1 = file!.ReadByte();

                if (byteLeido1 >= 0)
                {
                    ch = (char)byteLeido1;
                }

                Console.WriteLine($"Caracter leido: {ch}");
            }

            Console.Write("Leer otro caracter (S/N)? ");
            again = LeerLetra();
        }
        while ((again == 'S') || (again == 's'));

        // (toupper(again) == 'S')
        // Cerrar el archivo
        file?.Dispose();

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

    static char LeerLetra()
    {
        while (Console.In.Peek() >= 0 && char.IsWhiteSpace((char)Console.In.Peek()))
            Console.Read();

        return (char)Console.Read();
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
