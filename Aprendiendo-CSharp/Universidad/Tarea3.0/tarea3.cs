// Sigue los datos desde el mensaje «Numero de factura» hasta «Monto neto».
using System;

class Programa
{
    class Factura
    {
        public long factNumero = 0;
        public string factCliente = "";
        public string factFecha = "";
        public double factMonto = 0;
        public double factDescuento = 0;
        public double factNeto = 0;
    }

    static Factura factura = new();

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Console.Write("Numero de factura: ");
        factura.factNumero = long.Parse(LeerPalabra());
        Console.Read();
        Console.Write("Cliente: ");
        factura.factCliente = (Console.ReadLine() ?? "");
        Console.Write("Fecha: ");
        factura.factFecha = (Console.ReadLine() ?? "");
        Console.Write("Monto bruto: ");
        factura.factMonto = double.Parse(LeerPalabra());

        if (factura.factMonto >= 50000)
        {
            factura.factDescuento = factura.factMonto * 0.14;
        }
        else if (factura.factMonto >= 30000)
        {
            factura.factDescuento = factura.factMonto * 0.10;
        }
        else if (factura.factMonto >= 20000)
        {
            factura.factDescuento = factura.factMonto * 0.07;
        }
        else
        {
            factura.factDescuento = 0;
        }

        factura.factNeto = factura.factMonto - factura.factDescuento;

        Console.WriteLine("\nDatos de la factura:");
        Console.WriteLine($"Numero: {factura.factNumero}");
        Console.WriteLine($"Cliente: {factura.factCliente}");
        Console.WriteLine($"Fecha: {factura.factFecha}");
        Console.WriteLine($"Monto bruto: {factura.factMonto:F2}");
        Console.WriteLine($"Descuento: {factura.factDescuento:F2}");
        Console.WriteLine($"Monto neto: {factura.factNeto:F2}");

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

}
