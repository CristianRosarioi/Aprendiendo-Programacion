// Sigue los datos desde el mensaje «El area del triangulo es».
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

        Triangulo triangulo = new Triangulo { baseNumero = 7.0, altura = 7.5 };
        double area = 0.0;

        area = (triangulo.baseNumero * triangulo.altura) / 2;

        Console.WriteLine($"El area del triangulo es: {area:g6}");

        return 0;
    }

}
