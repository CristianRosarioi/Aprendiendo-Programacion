// Guarda el nombre y teléfono del comprador en el archivo de clientes.
using System;
using System.IO;
using System.Linq;

partial class Programa
{
    static void guardarCliente(string nombreCliente, string telefonoCliente)
    {
        // Abrir el archivo cliente.txt en modo agregar
        StreamWriter? archivo = Abrir_a("cliente.txt");

        // Validar que el archivo se haya abierto
        if (archivo == null)
        {
            Console.WriteLine("Error al abrir el archivo cliente.txt");

            return;
        }

        // Escribir los datos del cliente
        archivo!.Write("DATOS DEL CLIENTE\n");
        archivo!.Write($"Nombre: {nombreCliente}\n");
        archivo!.Write($"Telefono: {telefonoCliente}\n\n");

        // Cerrar el archivo
        archivo?.Dispose();
        Console.WriteLine("\nDatos del cliente guardados en cliente.txt");
    }
}
