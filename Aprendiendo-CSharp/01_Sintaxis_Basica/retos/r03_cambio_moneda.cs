// Cambio de pesos dominicanos a dólares: cantidad dividida por la tasa indicada.
using System;
using System.Globalization;

Console.Write("cantidad en peso dominicano: ");
double dop = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
Console.Write("cual es la tasa del dolar hoy: ");
double tasa = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

double dolares = dop / tasa;

Console.WriteLine("el cambio a usd es: " + dolares.ToString("G6", CultureInfo.InvariantCulture));
