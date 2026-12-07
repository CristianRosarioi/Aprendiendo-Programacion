// Sigue calculaArea en el programa y observa la salida «El area del triangulo es».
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

        // Declaramos una variable tipo Triangulo llamada "tri"
        Triangulo tri = new();

        // Ejecutamos la funcion "creaTriangulo" la cual recibe dos
        // valores tipo double (uno para la base, otro para la altura)
        // retornando un valor tipo Triangulo el cual es asignado a la
        // variable "tri"
        tri = creaTriangulo(3.5, 8);

        // Desplegamos por pantalla el area del triangulo colocando
        // la invocacion o llamado de la funcion "calculaArea" como
        // uno de los valores pasados al cout
        Console.WriteLine($"El area del triangulo es: {calculaArea(tri):g6}");

        return 0;
    }

    static double calculaArea(Triangulo b)
    {
        return b.baseNumero * b.altura / 2;
    }

    static Triangulo creaTriangulo(double x, double y)
    {
        Triangulo t = new();

        t.baseNumero = x;
        t.altura = y;

        return t;
    }

}
