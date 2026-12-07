// Una enumeración relaciona cada nombre de día con un entero que empieza en cero.
using System;

Dia hoy = Dia.Miercoles;

Console.WriteLine($"Valor interno de MIERCOLES: {(int)hoy}");

if (hoy == Dia.Lunes)
    Console.WriteLine("Uf, lunes");
else if (hoy >= Dia.Sabado)
    Console.WriteLine("Es fin de semana");
else
    Console.WriteLine("Entre semana");

enum Dia
{
    Lunes, Martes, Miercoles, Jueves, Viernes, Sabado, Domingo
}
