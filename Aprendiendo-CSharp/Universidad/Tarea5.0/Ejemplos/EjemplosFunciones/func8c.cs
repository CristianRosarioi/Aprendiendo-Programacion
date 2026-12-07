// Distinguir devolver el texto de mostrarlo.
using System;

static void F1()
{
    if (!Console.IsOutputRedirected)
        Console.Clear();
}

static string F2() => "\n\n=> Haiti se le empeorara la situacion\n\n";

static string F3() => "\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n";

static void Uso()
{
    F1();
    Console.Write(F2());
    Console.Write(F3());
}

Uso();
