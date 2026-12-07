# Sigue los datos desde el mensaje «Entre datos de contacto (0 - Salir)» hasta «Nombre».
import sys
import struct
from dataclasses import dataclass


@dataclass
class Contacto:
    nombre: str = ""
    edad: int = 0


def main():
    contc = Contacto()

    datos = None

    datos = abrir_binario("contacto.dat", "a")
    print("Entre datos de contacto (0 - Salir):\n", end="", flush=True)

    while True:
        print("\nNombre: ", end="", flush=True)
        contc.nombre = leer_linea_consola()[:30 - 1]

        if ((contc.nombre > "0") - (contc.nombre < "0")) == 0:
            break

        print("Edad  : ", end="", flush=True)
        contc.edad = int(leer_palabra())
        leer_caracter()
        escribirContacto(datos, contc)

    if datos is not None:
        datos.close()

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


def escribirContacto(archivo, dato):
    archivo.write(struct.pack(
        "<30s2xI", dato.nombre.encode("utf-8"), dato.edad))


if __name__ == "__main__":
    raise SystemExit(main())
