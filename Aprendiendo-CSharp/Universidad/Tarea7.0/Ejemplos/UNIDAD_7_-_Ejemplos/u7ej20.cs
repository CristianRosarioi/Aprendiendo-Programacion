// Sigue los datos desde el mensaje «Presione cualquier tecla para listar los contactos».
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

        datos = AbrirBinario("contacto.dat", "r");

        bool findatos = false;

        Console.Write("Presione cualquier tecla para listar los contactos:");
        Console.WriteLine("\n");
        Contacto? registroLeido0 = LeerContacto(datos);

        findatos = registroLeido0 == null;

        if (registroLeido0 != null)
        {
            contc = registroLeido0;
        }

        while (!(findatos))
        {
            Console.WriteLine($"{contc.nombre,-30}\t{contc.edad,5}");
            Contacto? registroLeido1 = LeerContacto(datos);

            findatos = registroLeido1 == null;

            if (registroLeido1 != null)
            {
                contc = registroLeido1;
            }
        }

        datos?.Dispose();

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
    static Contacto? LeerContacto(FileStream? archivo)
    {
        byte[] bloque = new byte[36];

        if (archivo == null || archivo.ReadAtLeast(bloque, 36, false) != 36)
        {
            return null;
        }

        var dato = new Contacto();

        dato.nombre = System.Text.Encoding.UTF8.GetString(bloque, 0, 30).Split('\0')[0];
        dato.edad = (int)BitConverter.ToUInt32(bloque, 32);

        return dato;
    }

}
