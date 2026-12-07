// Pasar cadenas como argumentos y recibir el resultado.
using System;

static void F1()
{
    if (!Console.IsOutputRedirected)
        Console.Clear();
}

static string F2(string texto) => texto;

static string F3(string texto) => texto;

static void Uso()
{
    string primero = "\n\n=> Haiti se le empeorara la situacion\n\n";
    string segundo = "\n\n=> Colera, ya tiene, Tomas, viene por ahi\n\n";

    F1();
    Console.Write(F2(primero));
    Console.Write(F3(segundo));
}

Uso();
