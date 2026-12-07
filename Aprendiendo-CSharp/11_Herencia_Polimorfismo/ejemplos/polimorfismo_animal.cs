// La misma llamada usa el método de la clase concreta de cada objeto.
using System;

Presentar(new Perro());
Presentar(new Gato());

void Presentar(Animal elemento) => elemento.Sonar();

class Animal
{
    public virtual void Sonar() => Console.WriteLine("... silencio");
}

class Perro : Animal
{
    public override void Sonar() => Console.WriteLine("Guau guau");
}

class Gato : Animal
{
    public override void Sonar() => Console.WriteLine("Miau");
}
