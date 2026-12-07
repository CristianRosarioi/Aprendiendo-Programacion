// Escribe diez valores de ancho cinco al inicio de un archivo existente sin borrar los bytes siguientes.
using System;
using System.Globalization;
using System.IO;
using System.Text;

if (File.Exists("salida.dat"))
{
    using var archivo = new FileStream("salida.dat", FileMode.Open, FileAccess.Write);
    using var salida = new StreamWriter(archivo, Encoding.ASCII);
    float[] numeros = new float[10];

    Array.Fill(numeros, 5.5f);

    for (int k = 0; k < numeros.Length; k++)
    {
        double valor = numeros[k] + 1.5 * k;

        salida.Write(valor.ToString("g2", CultureInfo.InvariantCulture).PadLeft(5));
    }
}

Console.WriteLine("\nEL ARCHIVO salida.dat YA ESTA CREADO...\n\nPUEDES VER SU CONTENIDO CON type salida.dat\n");
