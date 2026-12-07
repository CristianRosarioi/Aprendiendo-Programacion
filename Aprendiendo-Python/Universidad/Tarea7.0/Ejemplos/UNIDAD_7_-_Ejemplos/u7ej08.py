# archivo en formato HTML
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
    htmlFile = None

    # Abrir el archivo para lectura en modo binario
    archivoPersonas = abrir_binario("curso.dat", "r")
    htmlFile = abrir_w("curso.html")

    if archivoPersonas is None:
        print("Error opening file. Program aborting.\n", end="", flush=True)

        return 0

    print("Aqui estan los registros en el archivo:\n\n", end="", flush=True)
    registroLeido0 = leerInfo(archivoPersonas)

    finarchivoPersonas = registroLeido0 is None

    if registroLeido0 is not None:
        personas = registroLeido0

    htmlFile.write("<table border=\"1\" cellpadding=\"1\">\n")
    htmlFile.write("<tr>\n")
    htmlFile.write(
        "<th>Nombre</th><th>Edad</th><th>Direccion</th><th>Sector</th><th>Telefono</th>\n")
    htmlFile.write("</tr>\n")

    while not finarchivoPersonas:
        htmlFile.write("<tr>\n")
        htmlFile.write(
            f"<td>{personas.nombre}</td><td>{personas.edad}</td><td>{personas.direccion1}</td><td>{personas.direccion2}</td><td>{personas.telefono}</td>\n")
        htmlFile.write("</tr>\n")
        registroLeido1 = leerInfo(archivoPersonas)

        finarchivoPersonas = registroLeido1 is None

        if registroLeido1 is not None:
            personas = registroLeido1

    htmlFile.write("</table>")

    if htmlFile is not None:
        htmlFile.close()

    if archivoPersonas is not None:
        archivoPersonas.close()

    return 0


def abrir_w(nombre):
    try:
        return open(nombre, "w", encoding="utf-8")
    except OSError:
        return None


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
