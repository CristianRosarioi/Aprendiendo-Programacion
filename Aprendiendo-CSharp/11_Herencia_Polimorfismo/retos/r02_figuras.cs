// Dos figuras implementan la operación área con fórmulas distintas.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

Figura[] figuras = { new Circulo(2), new Rectangulo(3, 4) };

foreach (Figura figura in figuras)
    Console.WriteLine($"Area: {figura.Area():g6}");

abstract class Figura
{
    public abstract double Area();
}

class Circulo : Figura
{
    private double radio;
    public Circulo(double radio)
    {
        this.radio = radio;
    }
    public override double Area() => 3.1416 * radio * radio;
}

class Rectangulo : Figura
{
    private double ancho, alto;
    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }
    public override double Area() => ancho * alto;
}
