# Este programa usa una estructura para almacenar un registro en un archivo
import sys
import struct
from dataclasses import dataclass


@dataclass
class Info:
    nombre: str = ""
    edad: int = 0
    direccion1: str = ""
    direccion2: str = ""
    telefono: str = ""


NOMBRE_SIZE = 51
DIRECCION_SIZE = 51
TELEFONO_SIZE = 14


def main():
    personas = Info()

    # Variable para almacenar la informacion sobre personas
    continuar = ""

    # Definir un archivo para almacenar las personas
    archivoPersonas = None

    archivoPersonas = abrir_binario("curso.dat", "a")

    while True:
        # Leer la data por teclado
        print("Entre la siguiente informacion sobre una persona:\n",
              end="", flush=True)
        print("Nombre             : ", end="", flush=True)
        personas.nombre = leer_linea_consola()[:NOMBRE_SIZE - 1]
        print("Edad               : ", end="", flush=True)
        personas.edad = int(leer_palabra())
        leer_caracter()
        print("Direccion (linea 1): ", end="", flush=True)
        personas.direccion1 = leer_linea_consola()[:DIRECCION_SIZE - 1]
        print("Direccion (linea 2): ", end="", flush=True)
        personas.direccion2 = leer_linea_consola()[:DIRECCION_SIZE - 1]
        print("Telefono           : ", end="", flush=True)
        personas.telefono = leer_linea_consola()[:TELEFONO_SIZE - 1]

        # Escribir el contenido de la estructura persona en el archivo
        # reinterpret_cast es utilizado para convertir el parametro a
        # la derecha en un puntero char
        escribirInfo(archivoPersonas, personas)
        print("Desea continuar? ", end="", flush=True)
        continuar = leer_letra()
        leer_caracter()

        if not ((continuar == 'S') or (continuar == 's')):
            break

    # Cerrar el archivo
    if archivoPersonas is not None:
        archivoPersonas.close()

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


def escribirInfo(archivo, dato):
    archivo.write(struct.pack("<51sxi51s51s14s", dato.nombre.encode("utf-8"), dato.edad,
                  dato.direccion1.encode("utf-8"), dato.direccion2.encode("utf-8"), dato.telefono.encode("utf-8")))


if __name__ == "__main__":
    raise SystemExit(main())
