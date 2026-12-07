// Este programa utiliza una estructura para leer un archivo binario
using System.IO;
using System;

class Programa
{
    class Info
    {
        public string nombre = "";
        public int edad = 0;
        public string direccion1 = "";
        public string direccion2 = "";
        public string telefono = "";
    }

    const int NOMBRE_SIZE = 51;
    const int DIRECCION_SIZE = 51;
    const int TELEFONO_SIZE = 14;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Info personas = new();
        char continuar = '\0';
        FileStream? archivoPersonas = null;
        bool finarchivoPersonas = false;

        archivoPersonas = AbrirBinario("curso.dat", "r");

        // Verifica que no haya errores
        if (archivoPersonas == null)
        {
            Console.Write("Error abriendo el archivo.\n");

            return 0;
        }

        Console.Write("Aqui estan los registros en el archivo:\n\n");

        // Lee el primer registro del archivo
        Info? registroLeido0 = LeerInfo(archivoPersonas);

        finarchivoPersonas = registroLeido0 == null;

        if (registroLeido0 != null)
        {
            personas = registroLeido0;
        }

        // Leer el archivo mientras mientras no llegues al fin del archivo
        while (!(finarchivoPersonas))
        {
            // Despliega la informacion del registro
            Console.Write("Nombre             : ");
            Console.WriteLine($"{personas.nombre}");
            Console.Write("Edad               : ");
            Console.WriteLine($"{personas.edad}");
            Console.Write("Direccion (linea 1): ");
            Console.WriteLine($"{personas.direccion1}");
            Console.Write("Direccion (linea 2): ");
            Console.WriteLine($"{personas.direccion2}");
            Console.Write("Telefono           : ");
            Console.WriteLine($"{personas.telefono}");

            // Realiza una pausa (espera que el usuario pulse enter)
            Console.Write("\nPresione Enter para ver el proximo record.\n");
            continuar = (char)Console.Read();

            // Lee el proximo registro del archivo
            Info? registroLeido1 = LeerInfo(archivoPersonas);

            finarchivoPersonas = registroLeido1 == null;

            if (registroLeido1 != null)
            {
                personas = registroLeido1;
            }
        }

        Console.Write("Esa es toda la data en el archivo!\n");
        archivoPersonas?.Dispose();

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
    static Info? LeerInfo(FileStream? archivo)
    {
        byte[] bloque = new byte[172];

        if (archivo == null || archivo.ReadAtLeast(bloque, 172, false) != 172)
        {
            return null;
        }

        var dato = new Info();

        dato.nombre = System.Text.Encoding.UTF8.GetString(bloque, 0, 51).Split('\0')[0];
        dato.edad = BitConverter.ToInt32(bloque, 52);
        dato.direccion1 = System.Text.Encoding.UTF8.GetString(bloque, 56, 51).Split('\0')[0];
        dato.direccion2 = System.Text.Encoding.UTF8.GetString(bloque, 107, 51).Split('\0')[0];
        dato.telefono = System.Text.Encoding.UTF8.GetString(bloque, 158, 14).Split('\0')[0];

        return dato;
    }

}
