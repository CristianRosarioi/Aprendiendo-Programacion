// Sigue imprimeTriangulo en el programa y observa la salida «Altura».
using System;

class Programa
{
    class Triangulo
    {
        public double baseNumero = 0;
        public double altura = 0;
    }

    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Triangulo tri1 = new Triangulo { baseNumero = 2.5, altura = 4.8 };
        Triangulo tri2 = new Triangulo { baseNumero = 6.3, altura = 9.2 };

        imprimeTriangulo(tri1);
        imprimeTriangulo(tri2);

        return 0;
    }

    static double areaTriangulo(Triangulo triangulo)
    {
        return triangulo.baseNumero * triangulo.altura / 2;
    }

    static void imprimeTriangulo(Triangulo t)
    {
        Console.Write($"\nBase  : {t.baseNumero:g6}");
        Console.Write($"\nAltura: {t.altura:g6}");
        Console.WriteLine($"\nArea  : {areaTriangulo(t):g6}");
    }

}
