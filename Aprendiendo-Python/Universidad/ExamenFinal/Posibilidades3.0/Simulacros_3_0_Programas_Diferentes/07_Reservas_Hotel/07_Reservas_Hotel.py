# SIMULACRO 07 - RECEPCION DE HOTEL Reservar habitaciones, calcular estadia y liberar habitaciones. Practica: arreglos, struct, switch, funciones, validacion, archivos. Modelo sencillo: no se gestionan fechas reales ni reservas futuras.
import sys
from dataclasses import dataclass


@dataclass
class Habitacion:
    cliente: str = ""
    noches: int = 0
    ocupada: bool = False
    tarifa: float = 0.0


HAB = 8

habitaciones = [Habitacion() for _ in range(HAB)]


def iniciarTarifas():
    for i in range(0, HAB):
        habitaciones[i].cliente = ""
        habitaciones[i].noches = 0
        habitaciones[i].ocupada = False
        habitaciones[i].tarifa = (1800.0 if i < 4 else 2700.0)


def cargar():
    archivo = abrir_r("habitaciones.txt")

    if archivo is None:
        return

    ocupada = 0
    noches = 0
    nombre = ""

    for i in range(0, HAB):
        datoValido1 = True

        try:
            ocupada = int(palabra_archivo(archivo))
            noches = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido1 = False

        if not datoValido1:
            break

        archivo.readline()
        lineaLeida2 = leer_linea(archivo)

        if lineaLeida2 is not None:
            nombre = lineaLeida2

        if lineaLeida2 is None:
            break

        habitaciones[i].ocupada = ocupada == 1
        habitaciones[i].noches = noches
        habitaciones[i].cliente = nombre

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("habitaciones.txt")

    if archivo is None:
        print("No se guardaron los datos.\n", end="", flush=True)

        return

    for i in range(0, HAB):
        archivo.write(
            f"{int(habitaciones[i].ocupada)} {habitaciones[i].noches}\n{habitaciones[i].cliente}\n")

    if archivo is not None:
        archivo.close()


def listar():
    for i in range(0, HAB):
        print(
            f"Habitacion {i + 101} | RD$ {habitaciones[i].tarifa:.2f} | ", end="", flush=True)

        if habitaciones[i].ocupada:
            print(f"Ocupada: {habitaciones[i].cliente}")
        else:
            print("Disponible\n", end="", flush=True)


def reservar():
    numero = 0
    noches = 0

    print("Habitacion (101-108): ", end="", flush=True)
    numero = int(leer_palabra())

    i = numero - 101

    if ((i < 0) or (i >= HAB)) or (habitaciones[i].ocupada):
        print("Habitacion invalida u ocupada.\n", end="", flush=True)

        return

    nombre = ""

    descartar_linea()
    print("Nombre del huesped: ", end="", flush=True)
    nombre = leer_linea_consola()
    print("Noches: ", end="", flush=True)
    noches = int(leer_palabra())

    if (nombre == "") or (noches <= 0):
        print("Datos invalidos.\n", end="", flush=True)

        return

    habitaciones[i].cliente = nombre
    habitaciones[i].noches = noches
    habitaciones[i].ocupada = True

    guardar()
    print(
        f"Reserva registrada. Total RD$ {noches * habitaciones[i].tarifa:.2f}")


def salida():
    numero = 0

    print("Habitacion para salida: ", end="", flush=True)
    numero = int(leer_palabra())

    i = numero - 101

    if ((i < 0) or (i >= HAB)) or (not (habitaciones[i].ocupada)):
        print("No hay huesped en esa habitacion.\n", end="", flush=True)

        return

    print(
        f"Salida de {habitaciones[i].cliente}. Total RD$ {habitaciones[i].noches * habitaciones[i].tarifa:.2f}")

    habitaciones[i].cliente = ""
    habitaciones[i].noches = 0
    habitaciones[i].ocupada = False

    guardar()


def main():
    iniciarTarifas()
    cargar()

    opcion = 0

    while True:
        print("\n=== HOTEL ===\n1. Ver habitaciones\n2. Registrar entrada\n3. Registrar salida\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            listar()
        elif opcion == 2:
            reservar()
        elif opcion == 3:
            salida()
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


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
