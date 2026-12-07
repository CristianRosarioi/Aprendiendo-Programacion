// Invocar las mismas funciones aunque sus definiciones estén en otro orden.
using System;

Uso();

static void Uso()
{
    F1();
    F2();
    F3();
}

static void F1()
{
    if (!Console.IsOutputRedirected)
        Console.Clear();
}

static void F2()
{
    Console.Write("\n\n=> Haiti se le empeorara la situacion\n\n");
}

static void F3()
{
    Console.Write("\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n");
}
