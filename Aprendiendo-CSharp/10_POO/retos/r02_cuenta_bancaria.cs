// Reutiliza el saldo de la misma cuenta durante todo el menú.
using System;
using System.Collections.Generic;
using System.Globalization;

// Al leer dos datos en una línea, conserva las palabras que faltan por usar.
var pendientes = new Queue<string>();

string LeerPalabra()
{
    while (pendientes.Count == 0)
    {
        string linea = Console.ReadLine() ?? throw new System.IO.EndOfStreamException();

        foreach (string palabra in linea.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            pendientes.Enqueue(palabra);
    }

    return pendientes.Dequeue();
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var cuenta = new Cuenta(0);

while (true)
{
    Console.WriteLine("1. Depositar  2. Retirar  3. Ver saldo  4. Salir");
    Console.Write("Opcion: ");
    int opcion = int.Parse(LeerPalabra());

    if (opcion == 4)
        break;

    switch (opcion)
    {
        case 1:
            Console.Write("Deposito: ");
            double deposito = double.Parse(LeerPalabra());
            cuenta.Depositar(deposito);
            break;
        case 2:
            Console.Write("Retiro: ");
            double retiro = double.Parse(LeerPalabra());

            if (!cuenta.Retirar(retiro))
                Console.WriteLine("Retiro rechazado");

            break;
        case 3:
            Console.WriteLine($"Saldo: {cuenta.Saldo:g6}");
            break;
        default:
            Console.WriteLine("Opcion invalida");
            break;
    }
}

class Cuenta
{
    public double Saldo
    {
        get; private set;
    }

    public Cuenta(double inicial)
    {
        Saldo = Math.Max(0, inicial);
    }

    public void Depositar(double monto)
    {
        if (monto > 0)
            Saldo += monto;
    }

    public bool Retirar(double monto)
    {
        if (monto <= 0 || monto > Saldo)
            return false;

        Saldo -= monto;

        return true;
    }
}
