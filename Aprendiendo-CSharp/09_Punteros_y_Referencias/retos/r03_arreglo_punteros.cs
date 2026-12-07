// Recorre el mismo arreglo a través de un segundo nombre y suma sus elementos.
using System;

int[] numeros = { 10, 20, 30, 40, 50 };
int[] referencia = numeros;
int suma = 0;

foreach (int valor in referencia) suma += valor;

Console.WriteLine($"Suma: {suma}");
Console.WriteLine("Primer elemento: numeros[0]");
