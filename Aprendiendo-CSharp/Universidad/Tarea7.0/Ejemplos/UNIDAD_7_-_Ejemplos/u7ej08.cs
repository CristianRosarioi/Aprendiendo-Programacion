// archivo en formato HTML
using System;
using System.IO;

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
        StreamWriter? htmlFile = null;

        // Abrir el archivo para lectura en modo binario
        archivoPersonas = AbrirBinario("curso.dat", "r");
        htmlFile = Abrir_w("curso.html");

        if (archivoPersonas == null)
        {
            Console.Write("Error opening file. Program aborting.\n");

            return 0;
        }

        Console.Write("Aqui estan los registros en el archivo:\n\n");
        Info? registroLeido0 = LeerInfo(archivoPersonas);

        finarchivoPersonas = registroLeido0 == null;

        if (registroLeido0 != null)
        {
            personas = registroLeido0;
        }

        htmlFile!.Write("<table border=\"1\" cellpadding=\"1\">\n");
        htmlFile!.Write("<tr>\n");
        htmlFile!.Write("<th>Nombre</th><th>Edad</th><th>Direccion</th><th>Sector</th><th>Telefono</th>\n");
        htmlFile!.Write("</tr>\n");

        while (!(finarchivoPersonas))
        {
            htmlFile!.Write("<tr>\n");
            htmlFile!.Write($"<td>{personas.nombre}</td><td>{personas.edad}</td><td>{personas.direccion1}</td><td>{personas.direccion2}</td><td>{personas.telefono}</td>\n");
            htmlFile!.Write("</tr>\n");
            Info? registroLeido1 = LeerInfo(archivoPersonas);

            finarchivoPersonas = registroLeido1 == null;

            if (registroLeido1 != null)
            {
                personas = registroLeido1;
            }
        }

        htmlFile!.Write("</table>");
        htmlFile?.Dispose();
        archivoPersonas?.Dispose();

        return 0;
    }

    static StreamWriter? Abrir_w(string nombre)
    {
        try
        {
            return new StreamWriter(nombre);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return null;
        }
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
