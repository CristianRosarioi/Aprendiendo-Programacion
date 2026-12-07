// Este programa muestra el contenido del archivo de inventario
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

        // Define la estructura para almacenar el registro
        // Abre el archivo de solo lectura y modo binario
        FileStream? inventory = null;

        inventory = AbrirBinario("invent.dat", "r");

        bool fininventory = false;

        // Leemos y mostramos los registros
        // Leemos el 1er record
        InventoryItem? registroLeido0 = LeerInventoryItem(inventory);

        fininventory = registroLeido0 == null;

        if (registroLeido0 != null)
        {
            record = registroLeido0;
        }

        // Mientras no encontremos el fin del archivo
        // iteramos con un ciclo while desplegando y leyendo
        // el contenido del archivo
        while (!(fininventory))
        {
            Console.Write("Descripcion: ");
            Console.WriteLine($"{record.desc}");
            Console.Write("Cantidad   : ");
            Console.WriteLine($"{record.qty}");
            Console.Write("Precio     : ");
            Console.WriteLine($"{record.price:g6}\n");
            InventoryItem? registroLeido1 = LeerInventoryItem(inventory);

            fininventory = registroLeido1 == null;

            if (registroLeido1 != null)
            {
                record = registroLeido1;
            }
        }

        // Cerrar el archivo
        inventory?.Dispose();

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

}
