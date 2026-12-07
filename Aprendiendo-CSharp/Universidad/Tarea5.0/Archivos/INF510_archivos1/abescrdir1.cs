// Sigue los datos desde el mensaje «> Escritura directa sobre registros en el archivo ced.bi» hasta «> OTRO REGISTRO A ESCRIBIR ?, S/N».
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

        bool lecturaCorrecta = true;

        Console.Write($"\n\n=> Escritura directa sobre registros en el archivo ced.bin \n\n\n=> El Tamano del registro es {72} bytes\n\n");

        FileStream? flujo = null;

        flujo = AbrirBinario("ced.bin", "r+");

        if (flujo == null)
        {
            Console.Write("\n=> El archivo no se pudo abrir, termina ejecucion\n\n ");
            Environment.Exit(1);
        }

        long longarchivo = 0;

        // OBTENEMOS LA LONGITUD ACTUAL DEL ARCHIVO
        flujo!.Seek(0, SeekOrigin.End);

        // Posiciona el puntero al final
        // Otener la posicion actual del puntero de archivo
        // La cual es la longitud del archivo hasta ese momento
        longarchivo = flujo!.Position;

        Console.WriteLine($"\n\n=> El  tamano ACTUAL del archivo ES DE : {longarchivo} bytes");

        Cedulado c = new();
        char respuesta = '\0';
        int numreg = 0;

        do
        {
            // Captura de la cedula del registro a escribir
            Console.Write($"\n\n=> El total actual de registros es de: {longarchivo / 72}\n\n=> Entre el numero del registro a escribir: ");

            lecturaCorrecta = true;

            try
            {
                numreg = int.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }

            // VERIFICACION DEL NUMERO DE REGISTRO
            if ((numreg <= 0) || (!lecturaCorrecta))
            {
                Console.Write("\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... ");
                Console.WriteLine();
                Environment.Exit(1);
            }
            else if (numreg > longarchivo / 72)
            {
                Console.Write("\n\n=> Error en el dato, Termina ejecucion!!\n\n\n=> Pulse una tecla... ");
                Console.WriteLine();
                Environment.Exit(1);
            }
            else
            {
                Console.Write("\n\n=> El registro existe y se procede a capturar\n   los datos para su reescritura o modificacion =>\n\n");
            }

            // Captura de los otros datos del registro
            Console.Write(" \n=> Entre la cedula del registro a escribir: ");

            lecturaCorrecta = true;

            try
            {
                c.cedula = long.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }

            Console.Read();
            Console.Write("    Nombre : ");
            c.nombre = (Console.ReadLine() ?? "");

            if (c.nombre.Length >= 30)
                c.nombre = c.nombre[..(30 - 1)];

            Console.Write("  Apellido : ");
            c.apellido = (Console.ReadLine() ?? "");

            if (c.apellido.Length >= 30)
                c.apellido = c.apellido[..(30 - 1)];

            Console.Write("    Sexo, M/F:  ");

            lecturaCorrecta = true;

            try
            {
                c.sexo = LeerLetra();
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }

            if (!lecturaCorrecta)
            {
                Console.Write("ERROR!!, pulse ENTER: ");
                Environment.Exit(1);
            }

            // Posicionamiento del puntero de escritura
            flujo!.Seek(((numreg - 1) * 72), SeekOrigin.Begin);

            // Escritura del registro
            EscribirCedulado(flujo, c);
            Console.Write("\n\n=> OTRO REGISTRO A ESCRIBIR ?, S/N:  ");

            lecturaCorrecta = true;

            try
            {
                respuesta = LeerLetra();
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }
        }
        while ((respuesta == 'S') || (respuesta == 's'));

        flujo?.Dispose();
        Console.Write("\n\n");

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
