# Presenta los importes de la venta y escribe el recibo detallado.
import datos
from datos import abrir_w
from productos import obtenerPerfume, obtenerPrecio
from ventas import calcularITBIS


def mostrarFactura(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):
    subtotal = 0
    itbis = 0.0
    totalGeneral = 0.0
    importe = 0.0
    totalUnidades = 0

    print("\n\n========================================================================")
    print("                       ACCESORIOS MASHIAJ")
    print("                         FACTURA DE COMPRA")
    print("========================================================================")

    # Mostrar el numero de recibo, fecha, usuario y perfil
    print(f"Numero de recibo: {numeroRecibo}")
    print(f"Fecha: {fecha}")
    print(f"Usuario: {datos.usuarioActivo}")
    print(f"Perfil: {datos.perfilActivo}")

    # Mostrar los datos del cliente en la factura de pantalla
    print(f"Nombre del cliente: {nombreCliente}")
    print(f"Numero de telefono: {telefonoCliente}")
    print()
    print(f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}")
    print("------------------------------------------------------------------------")

    # Recorrer los productos del menu
    for i in range(0, datos.totalProductos):
        # Mostrar solamente los perfumes comprados
        if cantidades[i] > 0:
            importe = cantidades[i] * obtenerPrecio(i + 1)
            print(
                f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}")

            subtotal += importe
            totalUnidades += cantidades[i]

    # Llamar la funcion que calcula el ITBIS
    itbis = calcularITBIS(subtotal)

    # Calcular el total general
    totalGeneral = subtotal + itbis

    print("------------------------------------------------------------------------")
    print(f"Total de unidades: {totalUnidades}")
    print(f"Subtotal: RD$ {subtotal:.2f}")
    print(f"ITBIS (18%): RD$ {itbis:.2f}")
    print("------------------------------------------------------------------------")
    print(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}")
    print("========================================================================")
    print("Gracias por comprar en Accesorios Mashiaj.")


def guardarRecibo(cantidades, nombreCliente, telefonoCliente, numeroRecibo, fecha):
    # Abrir el archivo en modo salida
    archivo = abrir_w("recibo.txt")

    # Validar que el archivo se haya abierto
    if archivo is None:
        print("Error al abrir el archivo recibo.txt")

        return

    subtotal = 0
    itbis = 0.0
    totalGeneral = 0.0
    importe = 0.0
    totalUnidades = 0

    # Escribir el encabezado del recibo
    archivo.write(
        "\n\n===============================================================\n")
    archivo.write("                       ACCESORIOS MASHIAJ\n")
    archivo.write("                         FACTURA DE COMPRA\n")
    archivo.write(
        "===============================================================\n")

    # Escribir el numero de recibo, fecha, usuario y perfil
    archivo.write(f"Numero de recibo: {numeroRecibo}\n")
    archivo.write(f"Fecha: {fecha}\n")
    archivo.write(f"Usuario: {datos.usuarioActivo}\n")
    archivo.write(f"Perfil: {datos.perfilActivo}\n")

    # Escribir los datos del cliente en el recibo
    archivo.write(f"Nombre del cliente: {nombreCliente}\n")
    archivo.write(f"Numero de telefono: {telefonoCliente}\n")
    archivo.write("\n")
    archivo.write(
        f"{"Perfume":<36}{"Cantidad":>10}{"Precio":>12}{"Importe":>14}\n")
    archivo.write(
        "------------------------------------------------------------------------\n")

    # Recorrer los productos del menu
    for i in range(0, datos.totalProductos):
        # Mostrar solamente los perfumes comprados
        if cantidades[i] > 0:
            importe = cantidades[i] * obtenerPrecio(i + 1)
            archivo.write(
                f"{obtenerPerfume(i + 1):<36}{cantidades[i]:>10}{obtenerPrecio(i + 1):>12.2f}{importe:>14.2f}\n")

            subtotal += importe
            totalUnidades += cantidades[i]

    # Llamar la funcion que calcula el ITBIS
    itbis = calcularITBIS(subtotal)

    # Calcular el total general
    totalGeneral = subtotal + itbis

    archivo.write(
        "------------------------------------------------------------------------\n")
    archivo.write(f"Total de unidades: {totalUnidades}\n")
    archivo.write(f"Subtotal: RD$ {subtotal:.2f}\n")
    archivo.write(f"ITBIS (18%): RD$ {itbis:.2f}\n")
    archivo.write(
        "------------------------------------------------------------------------\n")
    archivo.write(f"TOTAL GENERAL: RD$ {totalGeneral:.2f}\n")
    archivo.write(
        "===============================================================\n")
    archivo.write("Gracias por comprar en Accesorios Mashiaj.\n")

    # Cerrar el archivo
    if archivo is not None:
        archivo.close()

    print("\nFactura guardada en recibo.txt")
