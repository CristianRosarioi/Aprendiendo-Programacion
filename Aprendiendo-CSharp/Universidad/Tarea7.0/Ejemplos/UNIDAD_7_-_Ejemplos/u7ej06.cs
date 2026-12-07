// Este programa usa una estructura para almacenar un registro en un archivo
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

        // Variable para almacenar la informacion sobre personas
        char continuar = '\0';

        // Definir un archivo para almacenar las personas
        FileStream? archivoPersonas = null;

        archivoPersonas = AbrirBinario("curso.dat", "a");

        do
        {
            // Leer la data por teclado
            Console.Write("Entre la siguiente informacion sobre una persona:\n");
            Console.Write("Nombre             : ");
            personas.nombre = (Console.ReadLine() ?? "");

            if (personas.nombre.Length >= NOMBRE_SIZE)
                personas.nombre = personas.nombre[..(NOMBRE_SIZE - 1)];

            Console.Write("Edad               : ");
            personas.edad = int.Parse(LeerPalabra());
            Console.Read();
            Console.Write("Direccion (linea 1): ");
            personas.direccion1 = (Console.ReadLine() ?? "");

            if (personas.direccion1.Length >= DIRECCION_SIZE)
                personas.direccion1 = personas.direccion1[..(DIRECCION_SIZE - 1)];

            Console.Write("Direccion (linea 2): ");
            personas.direccion2 = (Console.ReadLine() ?? "");

            if (personas.direccion2.Length >= DIRECCION_SIZE)
                personas.direccion2 = personas.direccion2[..(DIRECCION_SIZE - 1)];

            Console.Write("Telefono           : ");
            personas.telefono = (Console.ReadLine() ?? "");

            if (personas.telefono.Length >= TELEFONO_SIZE)
                personas.telefono = personas.telefono[..(TELEFONO_SIZE - 1)];

            // Escribir el contenido de la estructura persona en el archivo
            // reinterpret_cast es utilizado para convertir el parametro a
            // la derecha en un puntero char
            EscribirInfo(archivoPersonas, personas);
            Console.Write("Desea continuar? ");
            continuar = LeerLetra();
            Console.Read();
        }
        while ((continuar == 'S') || (continuar == 's'));

        // Cerrar el archivo
        archivoPersonas?.Dispose();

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
    static void EscribirInfo(FileStream? archivo, Info dato)
    {
        byte[] bloque = new byte[172];

        TextoFijo(dato.nombre, 51).CopyTo(bloque, 0);
        BitConverter.GetBytes(dato.edad).CopyTo(bloque, 52);
        TextoFijo(dato.direccion1, 51).CopyTo(bloque, 56);
        TextoFijo(dato.direccion2, 51).CopyTo(bloque, 107);
        TextoFijo(dato.telefono, 14).CopyTo(bloque, 158);
        archivo!.Write(bloque);
    }

}
