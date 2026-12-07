# Este programa utiliza una estructura para leer un archivo binario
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

    continuar = ""
    archivoPersonas = None
    finarchivoPersonas = False

    archivoPersonas = abrir_binario("curso.dat", "r")

    # Verifica que no haya errores
    if archivoPersonas is None:
        print("Error abriendo el archivo.\n", end="", flush=True)

        return 0

    print("Aqui estan los registros en el archivo:\n\n", end="", flush=True)

    # Lee el primer registro del archivo
    registroLeido0 = leerInfo(archivoPersonas)

    finarchivoPersonas = registroLeido0 is None

    if registroLeido0 is not None:
        personas = registroLeido0

    # Leer el archivo mientras mientras no llegues al fin del archivo
    while not finarchivoPersonas:
        # Despliega la informacion del registro
        print("Nombre             : ", end="", flush=True)
        print(f"{personas.nombre}")
        print("Edad               : ", end="", flush=True)
        print(f"{personas.edad}")
        print("Direccion (linea 1): ", end="", flush=True)
        print(f"{personas.direccion1}")
        print("Direccion (linea 2): ", end="", flush=True)
        print(f"{personas.direccion2}")
        print("Telefono           : ", end="", flush=True)
        print(f"{personas.telefono}")

        # Realiza una pausa (espera que el usuario pulse enter)
        print("\nPresione Enter para ver el proximo record.\n", end="", flush=True)
        continuar = leer_caracter()

        # Lee el proximo registro del archivo
        registroLeido1 = leerInfo(archivoPersonas)

        finarchivoPersonas = registroLeido1 is None

        if registroLeido1 is not None:
            personas = registroLeido1

    print("Esa es toda la data en el archivo!\n", end="", flush=True)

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


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def leerInfo(archivo):
    bloque = archivo.read(172) if archivo is not None else b""

    if len(bloque) != 172:
        return None

    dato = Info()
    campos = struct.unpack("<51sxi51s51s14s", bloque)
    dato.nombre = campos[0].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")

    dato.edad = campos[1]

    dato.direccion1 = campos[2].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")
    dato.direccion2 = campos[3].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")
    dato.telefono = campos[4].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")

    return dato


if __name__ == "__main__":
    raise SystemExit(main())
