// Programa que agrega registros a un archivo (los registros no tendran datos)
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
    const int NUM_RECORDS = 5;

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        // Crea una estructura vacia
        InventoryItem record = new InventoryItem { desc = "", qty = 0, price = 0.0 };

        // Abrimos el archivo en modo binario y solo escritura
        FileStream? inventory = null;

        inventory = AbrirBinario("invent.dat", "w");

        // Escribimos los registros en blanco
        for (int count = 0; count < NUM_RECORDS; count++)
        {
            Console.WriteLine($"Escribiendo el record {count}");
            EscribirInventoryItem(inventory, record);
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
    static byte[] TextoFijo(string texto, int longitud)
    {
        byte[] resultado = new byte[longitud];
        byte[] origen = System.Text.Encoding.UTF8.GetBytes(texto);

        Array.Copy(origen, resultado, Math.Min(origen.Length, longitud));

        return resultado;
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
