// Sigue print en el programa y observa la salida «Introduzca los siguientes datos (0 para finalizar)».
using System;
using System.Collections.Generic;

class Programa
{
    class Contacto
    {
        public int codigo = 0;
        public string nombre = "";
        public string email = "";
        public int edad = 0;
        public double sueldoDeseado = 0;
        public Contacto Copiar() => (Contacto)MemberwiseClone();
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Contacto c = new();
        List<Contacto> contactos = new();

        Console.Write("Introduzca los siguientes datos (0 para finalizar)");

        do
        {
            Console.Write("\n\nCodigo        : ");
            c.codigo = int.Parse(LeerPalabra());

            if (c.codigo == 0)
            {
                break;
            }

            Console.Read();
            Console.Write("Nombre        : ");
            c.nombre = (Console.ReadLine() ?? "");
            Console.Write("Email         : ");
            c.email = (Console.ReadLine() ?? "");
            Console.Write("Edad          : ");
            c.edad = int.Parse(LeerPalabra());
            Console.Write("Sueldo deseado: ");
            c.sueldoDeseado = double.Parse(LeerPalabra());
            contactos.Add(c.Copiar());
        }
        while (true);

        mostrar(contactos);

        return 0;
    }

    static void mostrar(List<Contacto> x)
    {
        Console.WriteLine();

        for (int i = 0; i < x.Count; i++)
        {
            Console.Write($"{x[i].codigo,-5}");
            Console.Write($"{x[i].nombre,-20}");
            Console.Write($"{x[i].email,-35}");
            Console.Write($"{x[i].edad,5}");
            Console.Write($"{x[i].sueldoDeseado,10:F2}");
            Console.WriteLine();
        }

        Console.WriteLine("\n");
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
