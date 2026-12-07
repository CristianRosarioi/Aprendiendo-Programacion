# Sigue los datos desde el mensaje «Ubicaciones [0 - para salir]» hasta «Longitud».
import sys
import struct
from dataclasses import dataclass


@dataclass
class Ubicacion:
    nombre: str = ""
    latitud: float = 0.0
    longitud: float = 0.0


def main():
    lugar = Ubicacion()

    ubicaciones = None

    ubicaciones = abrir_binario("lugar.dat", "w")
    print("Ubicaciones [0 - para salir]\n\n", end="", flush=True)

    while True:
        print("Lugar   : ", end="", flush=True)
        lugar.nombre = leer_linea_consola()[:40 - 1]

        if ((lugar.nombre > "0") - (lugar.nombre < "0")) == 0:
            break

        print("Latitud : ", end="", flush=True)
        lugar.latitud = float(leer_palabra())
        print("Longitud: ", end="", flush=True)
        lugar.longitud = float(leer_palabra())
        leer_caracter()
        escribirUbicacion(ubicaciones, lugar)

    if ubicaciones is not None:
        ubicaciones.close()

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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def escribirUbicacion(archivo, dato):
    archivo.write(struct.pack("<40sdd", dato.nombre.encode(
        "utf-8"), dato.latitud, dato.longitud))


if __name__ == "__main__":
    raise SystemExit(main())
