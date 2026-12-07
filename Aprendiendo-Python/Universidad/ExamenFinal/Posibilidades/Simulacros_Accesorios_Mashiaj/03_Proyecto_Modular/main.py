# Coordina el inicio de sesión, el pedido y la facturación mediante los módulos de este directorio.
import datos
from clientes import guardarCliente
from datos import descartar_linea, leer_linea_consola, leer_palabra
from facturas import guardarRecibo, mostrarFactura
from productos import cargarMenu, mostrarMenu, mostrarNegocio, obtenerPerfume, obtenerPrecio
from usuarios import validarUsuario
from ventas import calcularTotalVenta, guardarVenta, obtenerFecha, obtenerNumeroRecibo


def main():
    opcion = 0
    cantidad = 0

    # Variables para los datos del cliente
    nombreCliente = ""
    telefonoCliente = ""

    # Arreglo para guardar las cantidades compradas
    cantidades = [0] * datos.MAX_PRODUCTOS

    # Validar usuario y clave antes de dar acceso
    if not validarUsuario():
        return 0

    # Leer los productos del archivo menu.txt
    if not cargarMenu():
        return 0

    mostrarNegocio()

    # Mostrar quien esta atendiendo la venta
    print(f"Usuario: {datos.usuarioActivo}")
    print(f"Perfil: {datos.perfilActivo}")

    while True:
        mostrarMenu()
        print(
            f"\nSeleccione una opcion (0-{datos.totalProductos}): ", end="", flush=True)
        opcion = int(leer_palabra())

        # Validar la opcion
        while (opcion < 0) or (opcion > datos.totalProductos):
            print(
                f"Opcion invalida. Seleccione del 0 al {datos.totalProductos}: ", end="", flush=True)
            opcion = int(leer_palabra())

        if opcion != 0:
            print(f"\nPerfume seleccionado: {obtenerPerfume(opcion)}")
            print(f"Precio: RD$ {obtenerPrecio(opcion):.2f}")
            print("Cantidad que desea comprar: ", end="", flush=True)
            cantidad = int(leer_palabra())

            # Validar la cantidad
            while cantidad <= 0:
                print(
                    "Cantidad invalida. Introduzca una cantidad mayor que 0: ", end="", flush=True)
                cantidad = int(leer_palabra())

            # Acumular las cantidades de cada perfume
            cantidades[opcion - 1] += cantidad

            print("\nProducto agregado a su pedido.")
            print("Puede seguir comprando o elegir 0 para finalizar.")

        if opcion == 0:
            break

    # No generar una venta sin productos
    totalUnidades = 0

    for i in range(0, datos.totalProductos):
        totalUnidades += cantidades[i]

    if totalUnidades == 0:
        print("\nNo se realizo ninguna compra.")

        return 0

    # Solicitar los datos del cliente
    descartar_linea()
    print("\nIntroduzca el nombre del cliente: ", end="", flush=True)
    nombreCliente = leer_linea_consola()
    print("Introduzca el numero de telefono: ", end="", flush=True)
    telefonoCliente = leer_linea_consola()

    # Obtener el numero consecutivo del recibo y la fecha actual
    numeroRecibo = obtenerNumeroRecibo()
    fecha = obtenerFecha()

    # Calcular el total de la venta incluyendo ITBIS
    totalVenta = calcularTotalVenta(cantidades)

    # Registrar primero la venta para reservar su numero de recibo
    if not (guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta)):
        return 0

    # Mostrar factura al finalizar
    mostrarFactura(cantidades, nombreCliente,
                   telefonoCliente, numeroRecibo, fecha)

    # Guardar los datos del cliente
    guardarCliente(nombreCliente, telefonoCliente)

    # Guardar la factura en el archivo recibo.txt
    guardarRecibo(cantidades, nombreCliente,
                  telefonoCliente, numeroRecibo, fecha)

    return 0


if __name__ == "__main__":
    raise SystemExit(main())
