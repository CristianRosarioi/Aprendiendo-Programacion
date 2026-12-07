# Sigue byteNumero, muestraUbicacion en el programa y observa la salida «Existe».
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
    bytes = 0
    pos = 0

    ubicaciones = abrir_binario("lugar.dat", "r")

    if ubicaciones is not None:
        ubicaciones.seek(0, 2)
        bytes = ubicaciones.tell()
        print(
            f"Existen {int(bytes / 56)} ubicaciones, cual desea visualizar (1 - {int(bytes / 56)})? [0 - Salir]\n\n", end="", flush=True)

        while True:
            print("Ubicacion No.: ", end="", flush=True)
            pos = int(leer_palabra())

            if pos == 0:
                break
            elif (pos > int(bytes / 56)) or (pos < 0):
                print("Numero de ubicacion incorrecto.\n\n", end="", flush=True)
                continue

            ubicaciones.seek(byteNumero(pos), 0)
            registroLeido0 = leerUbicacion(ubicaciones)

            if registroLeido0 is not None:
                lugar = registroLeido0

            muestraUbicacion(lugar)

    if ubicaciones is not None:
        ubicaciones.close()

    return 0


def byteNumero(recNumero):
    return 56 * (recNumero - 1)


def muestraUbicacion(record):
    print(f"{record.nombre} -> Latitud: {record.latitud:.6g} Longitud: {record.longitud:.6g}\n")


def leer_palabra():
    return next(palabras)


palabras = (p for linea in sys.stdin for p in linea.split())


def abrir_binario(nombre, modo):
    try:
        return open(nombre, modo + "b")
    except OSError:
        return None


def leerUbicacion(archivo):
    bloque = archivo.read(56) if archivo is not None else b""

    if len(bloque) != 56:
        return None

    dato = Ubicacion()
    campos = struct.unpack("<40sdd", bloque)
    dato.nombre = campos[0].split(
        b"\0", 1)[0].decode("utf-8", errors="replace")

    dato.latitud = campos[1]
    dato.longitud = campos[2]

    return dato


if __name__ == "__main__":
    raise SystemExit(main())
