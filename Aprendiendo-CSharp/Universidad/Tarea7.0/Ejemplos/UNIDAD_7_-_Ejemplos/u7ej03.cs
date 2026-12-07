// Sigue los datos desde el mensaje «Crea archivo ya que no existe» hasta «Archivo ya existe :)».
using System;
using System.IO;

const string nombre = "existe.txt";

try
{
    using var flujo = new FileStream(nombre, FileMode.CreateNew, FileAccess.Write);
    using var archivo = new StreamWriter(flujo);

    Console.WriteLine("Crea archivo ya que no existe.");
    archivo.WriteLine("Esta es una nueva linea.");
}
catch (IOException) when (File.Exists(nombre))
{
    Console.WriteLine("Archivo ya existe :)");
}
