// Solo la cuenta puede cambiar su saldo; un retiro inválido no lo altera.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

var cuenta = new Cuenta(100);

cuenta.Depositar(50);

if (cuenta.Retirar(30))
    Console.WriteLine("Retiro exitoso");
else
    Console.WriteLine("Saldo insuficiente");

Console.WriteLine($"Saldo: {cuenta.Saldo:g6}");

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
