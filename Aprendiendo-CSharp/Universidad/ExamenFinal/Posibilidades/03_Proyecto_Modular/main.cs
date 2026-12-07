// Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.
using System;
using System.IO;
using System.Linq;

partial class Programa
{
    static int Main()
    {
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        int opcion = 0;
        int cantidad = 0;

        // Variables para los datos del cliente
        string nombreCliente = "";
        string telefonoCliente = "";

        // Arreglo para guardar las cantidades compradas
        int[] cantidades = new int[MAX_PRODUCTOS];

        // Validar usuario y clave antes de dar acceso
        if (!(validarUsuario()))
        {
            return 0;
        }

        // Leer los productos del archivo menu.txt
        if (!(cargarMenu()))
        {
            return 0;
        }

        mostrarNegocio();

        // Mostrar quien esta atendiendo la venta
        Console.WriteLine($"Usuario: {usuarioActivo}");
        Console.WriteLine($"Perfil: {perfilActivo}");

        do
        {
            mostrarMenu();
            Console.Write($"\nSeleccione una opcion (0-{totalProductos}): ");
            opcion = int.Parse(LeerPalabra());

            // Validar la opcion
            while ((opcion < 0) || (opcion > totalProductos))
            {
                Console.Write($"Opcion invalida. Seleccione del 0 al {totalProductos}: ");
                opcion = int.Parse(LeerPalabra());
            }

            if (opcion != 0)
            {
                Console.WriteLine($"\nPerfume seleccionado: {obtenerPerfume(opcion)}");
                Console.WriteLine($"Precio: RD$ {obtenerPrecio(opcion):F2}");
                Console.Write("Cantidad que desea comprar: ");
                cantidad = int.Parse(LeerPalabra());

                // Validar la cantidad
                while (cantidad <= 0)
                {
                    Console.Write("Cantidad invalida. Introduzca una cantidad mayor que 0: ");
                    cantidad = int.Parse(LeerPalabra());
                }

                // Acumular las cantidades de cada perfume
                cantidades[opcion - 1] += cantidad;

                Console.WriteLine("\nProducto agregado a su pedido.");
                Console.WriteLine("Puede seguir comprando o elegir 0 para finalizar.");
            }
        }
        while (opcion != 0);

        // No generar una venta sin productos
        int totalUnidades = 0;

        for (int i = 0; i < totalProductos; i++)
        {
            totalUnidades += cantidades[i];
        }

        if (totalUnidades == 0)
        {
            Console.WriteLine("\nNo se realizo ninguna compra.");

            return 0;
        }

        // Solicitar los datos del cliente
        DescartarLinea();
        Console.Write("\nIntroduzca el nombre del cliente: ");
        nombreCliente = (Console.ReadLine() ?? "");
        Console.Write("Introduzca el numero de telefono: ");
        telefonoCliente = (Console.ReadLine() ?? "");

        // Obtener el numero consecutivo del recibo y la fecha actual
        int numeroRecibo = obtenerNumeroRecibo();
        string fecha = obtenerFecha();

        // Calcular el total de la venta incluyendo ITBIS
        double totalVenta = calcularTotalVenta(cantidades);

        // Registrar primero la venta para reservar su numero de recibo
        if (!(guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta)))
        {
            return 0;
        }

        // Mostrar factura al finalizar
        mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha);

        // Guardar los datos del cliente
        guardarCliente(nombreCliente, telefonoCliente);

        // Guardar la factura en el archivo recibo.txt
        guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha);

        return 0;
    }
}
