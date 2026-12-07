// Sigue los datos desde el mensaje «> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bi» hasta «¿ OTRO REGISTRO A PROCESAR ? S/N».
using System.IO;
using System;

class Programa
{
    class Cedulado
    {
        public long cedula = 0;
        public string nombre = "";
        public string apellido = "";
        public char sexo = '\0';
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        char respuesta = '\0';

        Console.WriteLine($"\n\n=> ESCRITURA DE REGISTROS EN EL ARCHIVO BINARIO ced.bin \n\n=> El Tamano del registro es {72} bytes ");

        FileStream? Escritura = null;

        Escritura = AbrirBinario("ced.bin", "w");

        // Se crea el archivo vacio y abierto para escritura
        if (Escritura == null)
        {
            Console.Write("\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... ");
            Console.Write("\n\n");
            Environment.Exit(1);
        }
        else
        {
            // Procedemos a capturar los datos y a escribirlos
            Cedulado c1 = new();

            do
            {
                // CAPTURA POR TECLADO DE LOS DATOS DE CADA REGISTRO
                Console.Write("\nCEDULA: ");
                c1.cedula = long.Parse(LeerPalabra());
                Console.Write("\nNOMBRE: ");
                Console.Read();
                c1.nombre = (Console.ReadLine() ?? "");

                if (c1.nombre.Length >= 30)
                    c1.nombre = c1.nombre[..(30 - 1)];

                Console.Write("\nAPELLIDO: ");
                c1.apellido = (Console.ReadLine() ?? "");

                if (c1.apellido.Length >= 30)
                    c1.apellido = c1.apellido[..(30 - 1)];

                Console.Write("\nSEXO [M/F]:  ");
                c1.sexo = LeerLetra();

                // ESCRIBIMOS EN EL ARCHIVO EL REGISTRO CAPTURADO
                EscribirCedulado(Escritura, c1);
                Console.Write("\n\n ¿ OTRO REGISTRO A PROCESAR ? S/N:  ");
                respuesta = LeerLetra();
            }
            while ((respuesta == 'S') || (respuesta == 's'));
        }

        // Fin del bloque de captura/escritura
        Escritura?.Dispose();

        // cierra el flujo de escritura.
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
    static byte[] TextoFijo(string texto, int longitud)
    {
        byte[] resultado = new byte[longitud];
        byte[] origen = System.Text.Encoding.UTF8.GetBytes(texto);

        Array.Copy(origen, resultado, Math.Min(origen.Length, longitud));

        return resultado;
    }
    static void EscribirCedulado(FileStream? archivo, Cedulado dato)
    {
        byte[] bloque = new byte[72];

        BitConverter.GetBytes(dato.cedula).CopyTo(bloque, 0);
        TextoFijo(dato.nombre, 30).CopyTo(bloque, 8);
        TextoFijo(dato.apellido, 30).CopyTo(bloque, 38);
        TextoFijo(dato.sexo.ToString(), 1).CopyTo(bloque, 68);
        archivo!.Write(bloque);
    }

}
