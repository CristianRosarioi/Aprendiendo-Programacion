// Este programa permite al usuario editar un registro en especifico
using System.IO;
using System;

class Programa
{
    class InventoryItem
    {
        public string desc = "";
        public int qty = 0;
        public double price = 0;
    }

    const int DESC_SIZE = 31;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        InventoryItem record = new();

        // Almacena un registro
        long recNum = 0;

        // Almacena el numero del registro
        // Abre el archivo en modo binario y de lectura y escritura
        FileStream? inventory = null;

        inventory = AbrirBinario("invent.dat", "r+");

        // Solicita el numero de record a editar
        Console.Write("Que record desea editar? ");
        recNum = long.Parse(LeerPalabra());

        // Nos movemos a ese numero de record y lo leemos
        inventory!.Seek(recNum * 48, SeekOrigin.Begin);
        InventoryItem? registroLeido0 = LeerInventoryItem(inventory);

        if (registroLeido0 != null)
        {
            record = registroLeido0;
        }

        // Desplegamos su contenido
        Console.Write("Descripcion: ");
        Console.WriteLine($"{record.desc}");
        Console.Write("Cantidad   : ");
        Console.WriteLine($"{record.qty}");
        Console.Write("Precio     : ");
        Console.WriteLine($"{record.price:g6}\n");

        // Solicitamos la nueva data
        Console.Write("Introduzca los nuevos datos:\n");
        Console.Write("Descripcion: ");
        Console.Read();
        record.desc = (Console.ReadLine() ?? "");

        if (record.desc.Length >= DESC_SIZE)
            record.desc = record.desc[..(DESC_SIZE - 1)];

        Console.Write("Cantidad   : ");
        record.qty = int.Parse(LeerPalabra());
        Console.Write("Precio     : ");
        record.price = double.Parse(LeerPalabra());

        // Nos movemos al inicio de la posicion de ese registro
        inventory!.Seek(recNum * 48, SeekOrigin.Begin);

        // Escribimos el registro nuevo sobre la data existente
        EscribirInventoryItem(inventory, record);

        // Cerramos el archivo
        inventory?.Dispose();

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
    static InventoryItem? LeerInventoryItem(FileStream? archivo)
    {
        byte[] bloque = new byte[48];

        if (archivo == null || archivo.ReadAtLeast(bloque, 48, false) != 48)
        {
            return null;
        }

        var dato = new InventoryItem();

        dato.desc = System.Text.Encoding.UTF8.GetString(bloque, 0, 31).Split('\0')[0];
        dato.qty = BitConverter.ToInt32(bloque, 32);
        dato.price = BitConverter.ToDouble(bloque, 40);

        return dato;
    }

    static void EscribirInventoryItem(FileStream? archivo, InventoryItem dato)
    {
        byte[] bloque = new byte[48];

        TextoFijo(dato.desc, 31).CopyTo(bloque, 0);
        BitConverter.GetBytes(dato.qty).CopyTo(bloque, 32);
        BitConverter.GetBytes(dato.price).CopyTo(bloque, 40);
        archivo!.Write(bloque);
    }

}
