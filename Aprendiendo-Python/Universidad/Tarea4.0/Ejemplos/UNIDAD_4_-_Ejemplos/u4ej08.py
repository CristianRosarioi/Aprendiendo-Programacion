# Sigue print en el programa y observa la salida «Introduzca los siguientes datos (0 para finalizar)».
import sys
import copy
from dataclasses import dataclass


@dataclass
class Contacto:
    codigo: int = 0
    nombre: str = ""
    email: str = ""
    edad: int = 0
    sueldoDeseado: float = 0.0


def main():
    c = Contacto()

    contactos = []

    print("Introduzca los siguientes datos (0 para finalizar)", end="", flush=True)

    while True:
        print("\n\nCodigo        : ", end="", flush=True)
        c.codigo = int(leer_palabra())

        if c.codigo == 0:
            break

        leer_caracter()
        print("Nombre        : ", end="", flush=True)
        c.nombre = leer_linea_consola()
        print("Email         : ", end="", flush=True)
        c.email = leer_linea_consola()
        print("Edad          : ", end="", flush=True)
        c.edad = int(leer_palabra())
        print("Sueldo deseado: ", end="", flush=True)
        c.sueldoDeseado = float(leer_palabra())
        contactos.append(copy.deepcopy(c))

    mostrar(contactos)

    return 0


def mostrar(x):
    print()

    for i in range(0, len(x)):
        print(f"{x[i].codigo:<5}", end="", flush=True)
        print(f"{x[i].nombre:<20}", end="", flush=True)
        print(f"{x[i].email:<35}", end="", flush=True)
        print(f"{x[i].edad:>5}", end="", flush=True)
        print(f"{x[i].sueldoDeseado:>10.2f}", end="", flush=True)
        print()

    print("\n")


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
