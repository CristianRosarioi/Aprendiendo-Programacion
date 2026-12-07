// Sigue los datos desde el mensaje «Codigo» hasta «Precio 3».
using System;

class Programa
{
    class Precio
    {
        public double precio1 = 0;
        public double precio2 = 0;
        public double precio3 = 0;
    }

    class Articulo
    {
        public int codigo = 0;
        public string descripcion = "";
        public Precio precios = new();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Articulo x = new();

        Console.Write("Codigo    : ");
        x.codigo = int.Parse(LeerPalabra());
        Console.Write("Descipcion: ");
        Console.Read();
        x.descripcion = (Console.ReadLine() ?? "");
        Console.Write("Precio 1  : ");
        x.precios.precio1 = double.Parse(LeerPalabra());
        Console.Write("Precio 2  : ");
        x.precios.precio2 = double.Parse(LeerPalabra());
        Console.Write("Precio 3  : ");
        x.precios.precio3 = double.Parse(LeerPalabra());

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
