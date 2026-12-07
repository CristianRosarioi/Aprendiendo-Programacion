// Comparar las cadenas antes y después del cambio realizado por las funciones.
using System;

static void F1()
{
    if (!Console.IsOutputRedirected)
        Console.Clear();
}

static void F2(ref string texto)
{
    texto += "  me se ocurre";
}

static void F3(ref string texto)
{
    texto += " Jonas se quedo igual, 50%\n\n";
}

static void Uso()
{
    string primero = "\n\n=> Haiti se le empeorara la situacion\n\n";
    string segundo = "\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n";

    F1();
    Console.Write(primero);
    Console.Write(segundo);
    F2(ref primero);
    F3(ref segundo);
    Console.Write(primero);
    Console.Write(segundo);
}

Uso();
