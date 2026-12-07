// Intercambia los valores sin perder el primero.
using System;

void Intercambiar(ref int x, ref int y)
{
    int temporal = x;

    x = y;
    y = temporal;
}

int a = 10, b = 20;

Console.WriteLine($"Antes: a={a} b={b}");
Intercambiar(ref a, ref b);
Console.WriteLine($"Despues: a={a} b={b}");
