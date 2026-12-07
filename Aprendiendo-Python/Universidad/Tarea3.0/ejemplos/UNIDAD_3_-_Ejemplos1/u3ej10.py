# Sigue los datos desde el mensaje «Nombre».
import sys
from dataclasses import dataclass


@dataclass
class Perro:
    nombre: str = ""
    edad: int = 0
    raza: str = ""


def main():
    miPerro = Perro()
    print("Nombre : ", end="", flush=True)
    miPerro.nombre = leer_linea_consola()
    print("Edad   : ", end="", flush=True)
    miPerro.edad = int(leer_palabra())
    leer_caracter()
    print("Raza   : ", end="", flush=True)
    miPerro.raza = leer_linea_consola()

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


if __name__ == "__main__":
    raise SystemExit(main())
