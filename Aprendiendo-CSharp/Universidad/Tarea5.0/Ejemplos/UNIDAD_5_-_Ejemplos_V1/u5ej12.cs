// Sigue calcAreaFigura, calcAreaFigura en el programa.
using System;

class Programa
{
    class Rectangulo
    {
        public double ancho = 0;
        public double altura = 0;
    }

    class Triangulo
    {
        public double baseNumero = 0;
        public double altura = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Triangulo tri = new Triangulo { baseNumero = 10.0, altura = 15.0 };
        Rectangulo rec = new Rectangulo { ancho = 15.5, altura = 21.3 };

        Console.WriteLine($"{areaTriangulo(tri):g6}");
        Console.WriteLine($"{areaRectangulo(rec):g6}");

        return 0;
    }

    static double areaTriangulo(Triangulo t)
    {
        return t.baseNumero * t.altura / 2;
    }

    static double areaRectangulo(Rectangulo r)
    {
        return r.ancho * r.altura;
    }

}
