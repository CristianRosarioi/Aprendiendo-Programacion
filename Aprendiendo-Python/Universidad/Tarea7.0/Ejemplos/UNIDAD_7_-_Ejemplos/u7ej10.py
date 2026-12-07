# Este programa lee de forma aleatoria un registro en un archivo
import struct
from dataclasses import dataclass


@dataclass
class Info:
    name: str = ""
    age: int = 0
    address1: str = ""
    address2: str = ""
    phone: str = ""


NAME_SIZE = 51
ADDR_SIZE = 51
PHONE_SIZE = 14


def main():
    person = Info()

    people = None

    # Abrimos el archivo en modo binario y solo lectura
    people = abrir_binario("curso.dat", "r")

    # Validamos si hay un error al abrir el archivo
    if people is None:
        print("Error abriendo el archivo.  Fin del programa.\n", end="", flush=True)

        return 0

    # Lee y muestra el record 1 (el 2do registro)
    print("Record 1:\n", end="", flush=True)
    people.seek(byteNum(1), 0)
    registroLeido0 = leerInfo(people)

    if registroLeido0 is not None:
        person = registroLeido0

    showRec(person)

    # Lee y muestra el record 0 (el 1er registro)
    print("\nRecord 0:\n", end="", flush=True)
    people.seek(byteNum(0), 0)
    registroLeido1 = leerInfo(people)

    if registroLeido1 is not None:
        person = registroLeido1

    showRec(person)

    # Cerrar el archivo
    if people is not None:
        people.close()

    return 0


def byteNum(recNum):
    return 172 * recNum


def showRec(record):
    print("Nombre             : ", end="", flush=True)
    print(f"{record.name}")
    print("Edad               : ", end="", flush=True)
    print(f"{record.age}")
    print("Direccion (linea 1): ", end="", flush=True)
    print(f"{record.address1}")
    print("Direccion (linea 2): ", end="", flush=True)
    print(f"{record.address2}")
    print("Telefono           : ", end="", flush=True)
    print(f"{record.phone}")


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
    dato.name = campos[0].split(b"\0", 1)[0].decode("utf-8", errors="replace")

    dato.age = campos[1]

    dato.address1 = campos[2].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")
    dato.address2 = campos[3].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")
    dato.phone = campos[4].split(b"\0", 1)[0].decode("utf-8", errors="replace")

    return dato


if __name__ == "__main__":
    raise SystemExit(main())
