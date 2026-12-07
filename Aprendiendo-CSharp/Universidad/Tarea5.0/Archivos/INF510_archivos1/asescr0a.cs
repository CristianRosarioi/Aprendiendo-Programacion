// Demuestra la creación exclusiva de un archivo: si ya existe, no se reemplaza.
using System.IO;

try
{
    using var flujo = new FileStream("arch1.dat", FileMode.CreateNew, FileAccess.Write);
    using var archivo = new StreamWriter(flujo);

    archivo.Write("\nEscritura de archivo de texto\n");
}
catch (IOException) when (File.Exists("arch1.dat"))
{
    // El modo «no reemplazar» conserva el contenido anterior.
}
