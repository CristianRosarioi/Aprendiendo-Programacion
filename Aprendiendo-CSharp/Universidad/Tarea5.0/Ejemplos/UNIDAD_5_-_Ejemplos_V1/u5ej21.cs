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

        Triangulo tri1 = creaTriangulo(2.5, 4.8);
        Triangulo tri2 = creaTrianguloAleatorio();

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

    static Triangulo creaTrianguloAleatorio()
    {
        // El generador de números aleatorios ya se inicializa al arrancar.
        double baseNumero = Random.Shared.Next() % 10 + 1;
        double altura = Random.Shared.Next() % 15 + 1;
        Triangulo t = new Triangulo { baseNumero = baseNumero, altura = altura };

        return t;
    }

    static Triangulo creaTriangulo(double baseNumero, double altura)
    {
        Triangulo t = new Triangulo { baseNumero = baseNumero, altura = altura };

        return t;
    }

}
