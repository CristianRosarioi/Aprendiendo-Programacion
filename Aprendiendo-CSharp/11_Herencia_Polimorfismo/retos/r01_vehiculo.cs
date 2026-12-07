// La misma llamada usa el método de la clase concreta de cada objeto.
using System;

Presentar(new Auto());
Presentar(new Moto());

void Presentar(Vehiculo elemento) => elemento.Mover();

class Vehiculo
{
    public virtual void Mover() => Console.WriteLine("El vehiculo se mueve");
}

class Auto : Vehiculo
{
    public override void Mover() => Console.WriteLine("El auto avanza");
}

class Moto : Vehiculo
{
    public override void Mover() => Console.WriteLine("La moto acelera");
}
