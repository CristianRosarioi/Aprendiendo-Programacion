# SIMULACRO 10 - CONTROL DE PARQUEO Registrar entradas por placa, salidas con cobro y espacios disponibles. Practica: struct, arreglos, funciones, while, switch y fstream. Las horas se introducen manualmente para practicar calculos.
import sys
from dataclasses import dataclass


@dataclass
class Vehiculo:
    placa: str = ""
    horaEntrada: int = 0
    ocupado: bool = False


ESPACIOS = 12
TARIFA_HORA = 80

espacios = [Vehiculo() for _ in range(ESPACIOS)]

totalCobrado = 0


def inicializar():
    for i in range(0, ESPACIOS):
        espacios[i].placa = ""
        espacios[i].horaEntrada = 0
        espacios[i].ocupado = False


def cargar():
    global totalCobrado
    archivo = abrir_r("parqueo.txt")

    if archivo is None:
        return

    datoValido1 = True

    try:
        totalCobrado = float(palabra_archivo(archivo))
    except (ValueError, EOFError, StopIteration):
        datoValido1 = False

    if not datoValido1:
        if archivo is not None:
            archivo.close()

        return

    for i in range(0, ESPACIOS):
        ocupado = 0
        datoValido2 = True

        try:
            ocupado = int(palabra_archivo(archivo))
            espacios[i].horaEntrada = int(palabra_archivo(archivo))
        except (ValueError, EOFError, StopIteration):
            datoValido2 = False

        if not datoValido2:
            break

        archivo.readline()
        lineaLeida3 = leer_linea(archivo)

        if lineaLeida3 is not None:
            espacios[i].placa = lineaLeida3

        if lineaLeida3 is None:
            break

        espacios[i].ocupado = ocupado == 1

    if archivo is not None:
        archivo.close()


def guardar():
    archivo = abrir_w("parqueo.txt")

    if archivo is None:
        print("Error al guardar.\n", end="", flush=True)

        return

    archivo.write(f"{totalCobrado:.6g}\n")

    for i in range(0, ESPACIOS):
        archivo.write(
            f"{int(espacios[i].ocupado)} {espacios[i].horaEntrada}\n{espacios[i].placa}\n")

    if archivo is not None:
        archivo.close()


def buscarPlaca(placa):
    for i in range(0, ESPACIOS):
        if (espacios[i].ocupado) and (espacios[i].placa == placa):
            return i

    return -1


def mostrar():
    libres = 0

    for i in range(0, ESPACIOS):
        print(f"Espacio {i + 1}: ", end="", flush=True)

        if espacios[i].ocupado:
            print(
                f"{espacios[i].placa} (hora {espacios[i].horaEntrada})\n", end="", flush=True)
        else:
            print("Libre\n", end="", flush=True)

            libres += 1

    print(f"Espacios disponibles: {libres}")


def entrada():
    placa = ""
    hora = 0

    descartar_linea()
    print("Placa: ", end="", flush=True)
    placa = leer_linea_consola()

    if (placa == "") or (buscarPlaca(placa) != -1):
        print("Placa invalida o ya estacionada.\n", end="", flush=True)

        return

    print("Hora de entrada (0-23): ", end="", flush=True)
    hora = int(leer_palabra())

    if (hora < 0) or (hora > 23):
        print("Hora invalida.\n", end="", flush=True)

        return

    for i in range(0, ESPACIOS):
        if not (espacios[i].ocupado):
            espacios[i].placa = placa
            espacios[i].horaEntrada = hora
            espacios[i].ocupado = True

            guardar()
            print(f"Entrada registrada en espacio {i + 1}")

            return

    print("Parqueo lleno.\n", end="", flush=True)


def salida():
    global totalCobrado

    placa = ""
    horaSalida = 0

    descartar_linea()
    print("Placa: ", end="", flush=True)
    placa = leer_linea_consola()
    i = buscarPlaca(placa)

    if i == -1:
        print("Vehiculo no encontrado.\n", end="", flush=True)

        return

    print("Hora de salida (0-23): ", end="", flush=True)
    horaSalida = int(leer_palabra())

    if (horaSalida < 0) or (horaSalida > 23):
        print("Hora invalida.\n", end="", flush=True)

        return

    horas = horaSalida - espacios[i].horaEntrada

    if horas < 0:
        horas += 24

    # Si la salida ocurre al dia siguiente
    if horas == 0:
        horas = 1

    # Cobro minimo de una hora
    cobro = horas * TARIFA_HORA

    print(f"Horas: {horas} | Total RD$ {cobro:.2f}")

    totalCobrado += cobro
    espacios[i].placa = ""
    espacios[i].horaEntrada = 0
    espacios[i].ocupado = False

    guardar()


def main():
    inicializar()
    cargar()

    opcion = 0

    while True:
        print("\n=== PARQUEO ===\n1. Ver espacios\n2. Registrar entrada\n3. Registrar salida\n4. Total cobrado\n0. Salir\nOpcion: ", end="", flush=True)
        opcion = int(leer_palabra())

        if opcion == 1:
            mostrar()
        elif opcion == 2:
            entrada()
        elif opcion == 3:
            salida()
        elif opcion == 4:
            print(f"RD$ {totalCobrado:.2f}")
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
