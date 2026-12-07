// Sigue los datos desde el mensaje «LECTURA DIRECTA DE ced.da» hasta «> OTRO REGISTRO A PROCESAR ?, S/N».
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

    static int posicion = 0;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        bool lecturaCorrecta = true;

        Console.WriteLine("\n LECTURA DIRECTA DE ced.dat");

        // Apertura del archivo para lectura
        FileStream? Lectura = null;

        Lectura = AbrirBinario("ced.bin", "r");

        bool finLectura = false;

        if (Lectura == null)
        {
            Console.WriteLine("ERROR!, Archivo no existe, termina proceso, Pulse ENTER");
            Environment.Exit(1);
        }

        long longarchivo = 0;

        Lectura!.Seek(0, SeekOrigin.End);

        // Posiciona el puntero al final
        longarchivo = Lectura!.Position;

        Lectura!.Seek(0, SeekOrigin.Begin);

        // Reposiciona el puntero al principio
        Console.WriteLine($"\n\n=> El Tamano del archivo a leer es de: {longarchivo} bytes\n\n\n=> El total actual de registros es de: {longarchivo / 72}");

        // Procesamiento de  lecturas
        char respuesta = '\0';
        int numreg = 0;

        do
        {
            // Captura del numero del registro a leer
            Console.Write(" \n\n=> Entre el numero del registro a leer: ");

            lecturaCorrecta = true;

            try
            {
                numreg = int.Parse(LeerPalabra());
            }
            catch (Exception error) when (error is System.IO.EndOfStreamException or FormatException or OverflowException)
            {
                lecturaCorrecta = false;
            }

            // VERIFICACION DEL NUMERO DE REGISTRO O CEDULA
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
            }

            // No hace nada (-_-)
            // Posicionamiento del puntero de lectura
            Lectura!.Seek((numreg - 1) * 72, SeekOrigin.Begin);

            // Verificacion, lectura y visualizacion
            Cedulado c = new();

            if ((long)(Lectura!.Position) < longarchivo)
            {
                // Lectura del registro
                Cedulado? registroLeido0 = LeerCedulado(Lectura);

                finLectura = registroLeido0 == null;

                if (registroLeido0 != null)
                {
                    c = registroLeido0;
                }

                // Visualizacion del registro
                Console.WriteLine($"\n  Cedula: {c.cedula}\n  Nombre: {c.nombre}\nApellido: {c.apellido}\n    Sexo: {c.sexo}");
            }
            else
            {
                Console.Write("\nNo mas registro, voy a terminar");
                Environment.Exit(1);
            }

            Console.Write("\n\n=> OTRO REGISTRO A PROCESAR ?, S/N:  ");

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
        while (((!(finLectura)) && (respuesta == 'S')) || (respuesta == 's'));

        Lectura?.Dispose();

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
    static Cedulado? LeerCedulado(FileStream? archivo)
    {
        byte[] bloque = new byte[72];

        if (archivo == null || archivo.ReadAtLeast(bloque, 72, false) != 72)
        {
            return null;
        }

        var dato = new Cedulado();

        dato.cedula = (long)BitConverter.ToUInt64(bloque, 0);
        dato.nombre = System.Text.Encoding.UTF8.GetString(bloque, 8, 30).Split('\0')[0];
        dato.apellido = System.Text.Encoding.UTF8.GetString(bloque, 38, 30).Split('\0')[0];
        dato.sexo = (char)bloque[68];

        return dato;
    }

}
