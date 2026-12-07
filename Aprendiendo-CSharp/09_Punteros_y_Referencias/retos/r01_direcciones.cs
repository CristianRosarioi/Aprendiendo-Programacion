// Usa una referencia por valor almacenado y nombra su ubicación sin inventar direcciones físicas.
using System;
using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

int edad = 20;
double precio = 8.5;
char letra = 'A';
ref int referenciaEdad = ref edad;
ref double referenciaPrecio = ref precio;
ref char referenciaLetra = ref letra;

Console.WriteLine($"Valor: {edad} | Ubicacion: edad | Por referencia: {referenciaEdad}");
Console.WriteLine($"Valor: {precio} | Ubicacion: precio | Por referencia: {referenciaPrecio}");
Console.WriteLine($"Valor: {letra} | Ubicacion: letra | Por referencia: {referenciaLetra}");
