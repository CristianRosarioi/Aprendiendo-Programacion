// Este programa lee de forma aleatoria un registro en un archivo
using System.IO;
using System;

class Programa
{
    class Info
    {
        public string name = "";
        public int age = 0;
        public string address1 = "";
        public string address2 = "";
        public string phone = "";
    }

    const int NAME_SIZE = 51;
    const int ADDR_SIZE = 51;
    const int PHONE_SIZE = 14;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Info person = new();
        FileStream? people = null;

        // Abrimos el archivo en modo binario y solo lectura
        people = AbrirBinario("curso.dat", "r");

        // Validamos si hay un error al abrir el archivo
        if (people == null)
        {
            Console.Write("Error abriendo el archivo.  Fin del programa.\n");

            return 0;
        }

        // Lee y muestra el record 1 (el 2do registro)
        Console.Write("Record 1:\n");
        people!.Seek(byteNum(1), SeekOrigin.Begin);
        Info? registroLeido0 = LeerInfo(people);

        if (registroLeido0 != null)
        {
            person = registroLeido0;
        }

        showRec(person);

        // Lee y muestra el record 0 (el 1er registro)
        Console.Write("\nRecord 0:\n");
        people!.Seek(byteNum(0), SeekOrigin.Begin);
        Info? registroLeido1 = LeerInfo(people);

        if (registroLeido1 != null)
        {
            person = registroLeido1;
        }

        showRec(person);

        // Cerrar el archivo
        people?.Dispose();

        return 0;
    }

    static long byteNum(int recNum)
    {
        return 172 * recNum;
    }

    static void showRec(Info record)
    {
        Console.Write("Nombre             : ");
        Console.WriteLine($"{record.name}");
        Console.Write("Edad               : ");
        Console.WriteLine($"{record.age}");
        Console.Write("Direccion (linea 1): ");
        Console.WriteLine($"{record.address1}");
        Console.Write("Direccion (linea 2): ");
        Console.WriteLine($"{record.address2}");
        Console.Write("Telefono           : ");
        Console.WriteLine($"{record.phone}");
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

        dato.name = System.Text.Encoding.UTF8.GetString(bloque, 0, 51).Split('\0')[0];
        dato.age = BitConverter.ToInt32(bloque, 52);
        dato.address1 = System.Text.Encoding.UTF8.GetString(bloque, 56, 51).Split('\0')[0];
        dato.address2 = System.Text.Encoding.UTF8.GetString(bloque, 107, 51).Split('\0')[0];
        dato.phone = System.Text.Encoding.UTF8.GetString(bloque, 158, 14).Split('\0')[0];

        return dato;
    }

}
