# SIMULACRO 13 - FACTURACION DE ENERGIA ELECTRICA Calcular factura segun consumo kWh, guardar y consultar historial. Practica: funciones con return, if/else, switch, fstream, setw. Tarifas ficticias para el ejercicio: NO son tarifas oficiales.
import sys


def calcularConsumo(kwh):
    # Tramos simulados: primeros 100 a 6, siguientes 100 a 8, resto a 10.
    if kwh <= 100:
        return kwh * 6

    if kwh <= 200:
        return 100 * 6 + (kwh - 100) * 8

    return 100 * 6 + 100 * 8 + (kwh - 200) * 10


def calcularTotal(kwh):
    return calcularConsumo(kwh) + 150


def generarFactura():
    cliente = ""
    contrato = ""
    anterior = 0.0
    actual = 0.0

    descartar_linea()
    print("Numero de contrato: ", end="", flush=True)
    contrato = leer_linea_consola()
    print("Nombre del cliente: ", end="", flush=True)
    cliente = leer_linea_consola()
    print("Lectura anterior: ", end="", flush=True)
    anterior = float(leer_palabra())
    print("Lectura actual: ", end="", flush=True)
    actual = float(leer_palabra())

    if (((contrato == "") or (cliente == "")) or (anterior < 0)) or (actual < anterior):
        print("Lecturas o datos invalidos.\n", end="", flush=True)

        return

    kwh = actual - anterior

    baseNumero = calcularConsumo(kwh)
    total = calcularTotal(kwh)
    print("\n========== FACTURA ELECTRICA ==========")
    print(f"Contrato: {contrato}\nCliente: {cliente}")
    print(f"Consumo: {kwh:.2f} kWh")
    print(f"Energia: RD$ {baseNumero:.2f}")
    print("Cargo fijo: RD$ 150.00")
    print(f"TOTAL: RD$ {total:.2f}")
    archivo = abrir_a("facturas_electricas.txt")

    if archivo is None:
        print("Error al guardar la factura.\n", end="", flush=True)

        return

    archivo.write(
        f"{contrato}\n{cliente}\n{kwh:.2f} {baseNumero:.2f} {total:.2f}\n")

    if archivo is not None:
        archivo.close()

    print("Factura agregada al historial.\n", end="", flush=True)


def consultarHistorial():
    archivo = abrir_r("facturas_electricas.txt")

    if archivo is None:
        print("No hay facturas guardadas.\n", end="", flush=True)

        return

    contrato = ""
    cliente = ""
    kwh = 0.0
    baseNumero = 0.0
    total = 0.0

    print(f"{"Contrato":<15}{"Cliente":<24}{"kWh":<12}Total\n", end="", flush=True)

    while True:
        lineaLeida1 = leer_linea(archivo)

        if lineaLeida1 is not None:
            contrato = lineaLeida1

        if lineaLeida1 is None:
            break

        if contrato == "":
            continue

        lineaLeida2 = leer_linea(archivo)

        if lineaLeida2 is not None:
            cliente = lineaLeida2

        if lineaLeida2 is None:
            break

        datoValido3 = True

        try:
            kwh = float(palabra_archivo(archivo))
            baseNumero = float(palabra_archivo(archivo))
            total = float(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido3 = False

        if not datoValido3:
            break

        archivo.readline()
        print(f"{contrato:<15}{cliente:<24}{kwh:<12.2f}{total:.2f}")

    if archivo is not None:
        archivo.close()


def main():
    opcion = 0

    while True:
        print("\n=== ENERGIA ELECTRICA ===\n1. Calcular y guardar factura\n2. Ver facturas anteriores\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            generarFactura()
        elif opcion == 2:
            consultarHistorial()
        elif opcion == 0:
            pass
        else:
            print("Opcion invalida.\n", end="", flush=True)

        if opcion == 0:
            break

    return 0


# Conserva el separador de la última palabra para los ejemplos que luego leen una línea.
pendiente = ""


def leer_caracter():
    global pendiente

    if pendiente:
        caracter, pendiente = pendiente, ""

        return caracter

    return sys.stdin.read(1)


def leer_letra():
    caracter = leer_caracter()

    while caracter and caracter.isspace():
        caracter = leer_caracter()

    if not caracter:
        raise EOFError("Se esperaba otro dato")

    return caracter


def leer_palabra():
    global pendiente
    palabra = leer_letra()
    caracter = leer_caracter()

    while caracter and not caracter.isspace():
        palabra += caracter

        caracter = leer_caracter()

    pendiente = caracter

    return palabra


def leer_linea_consola():
    inicial = leer_caracter()

    if inicial in ("", "\n"):
        return ""

    return inicial + sys.stdin.readline().rstrip("\n")


def descartar_linea():
    leer_linea_consola()


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def palabra_archivo(archivo):
    letra = archivo.read(1)

    while letra and letra.isspace():
        letra = archivo.read(1)

    if not letra:
        raise EOFError

    palabra = letra

    while True:
        posicion = archivo.tell()
        letra = archivo.read(1)

        if not letra or letra.isspace():
            archivo.seek(posicion)

            return palabra

        palabra += letra


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
