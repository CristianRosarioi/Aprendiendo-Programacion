// Calcula área y perímetro a partir de las dimensiones privadas del mismo objeto.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var rectangulo = new Rectangulo(3, 4);

Console.WriteLine($"Area: {rectangulo.Area():g6}");
Console.WriteLine($"Perimetro: {rectangulo.Perimetro():g6}");

class Rectangulo
{
    private readonly double ancho, alto;
    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }
    public double Area() => ancho * alto;
    public double Perimetro() => 2 * (ancho + alto);
}
