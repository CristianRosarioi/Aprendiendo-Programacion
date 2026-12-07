# Calcula los importes, asigna un número al recibo y registra la venta.
import datos
import datetime
from datos import abrir_a, abrir_r, leer_linea, palabra_archivo
from productos import obtenerPrecio


def calcularITBIS(subtotal):
    itbis = 0.0
    itbis = subtotal * 0.18

    return itbis


def calcularTotalVenta(cantidades):
    subtotal = 0

    for i in range(0, datos.totalProductos):
        subtotal += cantidades[i] * obtenerPrecio(i + 1)

    return subtotal + calcularITBIS(subtotal)


def obtenerFecha():
    return datetime.date.today().strftime("%d/%m/%Y")


def obtenerNumeroRecibo():
    archivo = abrir_r("ventas.txt")

    ultimoRecibo = 0
    numero = 0
    linea = ""

    if archivo is not None:
        # Saltar la primera linea de titulos y la linea separadora
        linea = (leer_linea(archivo) or "")
        linea = (leer_linea(archivo) or "")

        # Leer el primer numero de cada fila
        while True:
            datoValido8 = True

            try:
                numero = int(palabra_archivo(archivo))
            except (ValueError, EOFError, StopIteration):
                datoValido8 = False

            if not datoValido8:
                break

            linea = (leer_linea(archivo) or "")

            if numero > ultimoRecibo:
                ultimoRecibo = numero

        if archivo is not None:
            archivo.close()

    return ultimoRecibo + 1


def guardarVenta(numeroRecibo, nombreCliente, fecha, totalVenta):
    archivoVacio = True
    primeraLinea = ""

    # Verificar si ya existen registros para no repetir los titulos
    lectura = abrir_r("ventas.txt")

    if lectura is not None:
        lineaLeida9 = leer_linea(lectura)

        if lineaLeida9 is not None:
            primeraLinea = lineaLeida9

        if lineaLeida9 is not None:
            archivoVacio = False

        if lectura is not None:
            lectura.close()

    # Abrir en modo agregar para conservar las ventas anteriores
    archivo = abrir_a("ventas.txt")

    if archivo is None:
        print("Error al abrir el archivo ventas.txt")

        return False

    # Escribir titulos solamente cuando el archivo esta vacio
    if archivoVacio:
        archivo.write(
            f"{"Recibo":<12}{"Usuario (perfil)":<27}{"Nombre del cliente":<30}{"Fecha":<14}Total con ITBIS\n")
        archivo.write(
            "------------------------------------------------------------------------------------------\n")

    # Usuario y perfil ocupan una misma columna
    usuarioPerfil = datos.usuarioActivo + " (" + datos.perfilActivo + ")"

    archivo.write(
        f"{numeroRecibo:<12}{usuarioPerfil:<27}{nombreCliente:<30}{fecha:<14}{totalVenta:.2f}\n")

    guardado = archivo is not None

    if archivo is not None:
        archivo.close()

    if not guardado:
        print("Error al guardar la venta en ventas.txt")

        return False

    print(f"\nVenta No. {numeroRecibo} registrada en ventas.txt")

    return True
