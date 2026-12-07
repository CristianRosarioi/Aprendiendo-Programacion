// Sigue los datos desde el mensaje «LECTURA SECUENCIAL DE ARCHIVO BINARIO» hasta «Apellido».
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

        Console.Write("\n LECTURA SECUENCIAL DE ARCHIVO BINARIO\n\n");

        FileStream? Lectura = null;

        Lectura = AbrirBinario("ced.bin", "r");

        bool finLectura = false;

        if (Lectura == null)
        {
            Console.Write("\n=> ERROR !, Archivo no exite, termina el proceso\n\n=> Pulse una tecla para continuar... ");
            Console.Write("\n\n");
            Environment.Exit(1);
        }
        else
        {
            // Procedemos a leer los datos y a visualizarlos
            Cedulado c1 = new();

            Cedulado? registroLeido0 = LeerCedulado(Lectura);

            finLectura = registroLeido0 == null;

            if (registroLeido0 != null)
            {
                c1 = registroLeido0;
            }

            // Lectura.read((char*)(&c1), sizeof(Cedulado));
            while (!(finLectura))
            {
                // ESCRIBE A PANTALLA EL REGISTRO LEIDO
                Console.WriteLine($" Cedula No.: {c1.cedula}");
                Console.WriteLine($"     Nombre: {c1.nombre}");
                Console.WriteLine($"   Apellido: {c1.apellido}");
                Console.WriteLine($"       Sexo: {c1.sexo}");
                Console.WriteLine("-------------------------------------");

                // LEE OTRO REGISTRO
                Cedulado? registroLeido1 = LeerCedulado(Lectura);

                finLectura = registroLeido1 == null;

                if (registroLeido1 != null)
                {
                    c1 = registroLeido1;
                }

                // Lectura.read((char*)(&c1), sizeof(Cedulado));
            }
        }

        // Fin del bloque de lectura/visualizacion
        Lectura?.Dispose();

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
