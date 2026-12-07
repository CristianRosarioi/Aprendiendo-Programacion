# Sigue los datos desde el mensaje «Presione cualquier tecla para listar los contactos».
import struct
from dataclasses import dataclass


@dataclass
class Contacto:
    nombre: str = ""
    edad: int = 0


def main():
    contc = Contacto()

    datos = None

    datos = abrir_binario("contacto.dat", "r")

    findatos = False

    print("Presione cualquier tecla para listar los contactos:", end="", flush=True)
    print("\n")
    registroLeido0 = leerContacto(datos)

    findatos = registroLeido0 is None

    if registroLeido0 is not None:
        contc = registroLeido0

    while not findatos:
        print(f"{contc.nombre:<30}\t{contc.edad:>5}")
        registroLeido1 = leerContacto(datos)

        findatos = registroLeido1 is None

        if registroLeido1 is not None:
            contc = registroLeido1

    if datos is not None:
        datos.close()

    return 0


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def leerContacto(archivo):
    bloque = archivo.read(36) if archivo is not None else b""

    if len(bloque) != 36:
        return None

    dato = Contacto()
    campos = struct.unpack("<30s2xI", bloque)
    dato.nombre = campos[0].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")

    dato.edad = campos[1]

    return dato


if __name__ == "__main__":
    raise SystemExit(main())
