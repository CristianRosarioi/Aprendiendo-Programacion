# Sigue los datos desde el mensaje «Codigo» hasta «Precio 3».
import sys
from dataclasses import dataclass, field


@dataclass
class Precio:
    precio1: float = 0.0
    precio2: float = 0.0
    precio3: float = 0.0


@dataclass
class Articulo:
    codigo: int = 0
    descripcion: str = ""

    precios: Precio = field(default_factory=Precio)


def main():
    x = Articulo()
    print("Codigo    : ", end="", flush=True)
    x.codigo = int(leer_palabra())
    print("Descipcion: ", end="", flush=True)
    leer_caracter()
    x.descripcion = leer_linea_consola()
    print("Precio 1  : ", end="", flush=True)
    x.precios.precio1 = float(leer_palabra())
    print("Precio 2  : ", end="", flush=True)
    x.precios.precio2 = float(leer_palabra())
    print("Precio 3  : ", end="", flush=True)
    x.precios.precio3 = float(leer_palabra())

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
