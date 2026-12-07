# Sigue los datos desde el mensaje «Titulo» hasta «Desea agregar otra cancion (s/n)?».
import sys
import struct
from dataclasses import dataclass


@dataclass
class Track:
    trackId: int = 0
    titulo: str = ""
    duracion: int = 0


def main():
    track = Track()

    continuar = ""
    musicFile = None
    contador = 0

    musicFile = abrir_binario("musica.dat", "w")

    while True:
        track.trackId = contador
        contador += 1

        print("Titulo         : ", end="", flush=True)
        track.titulo = leer_linea_consola()[:40 - 1]
        print("Duracion (segs): ", end="", flush=True)
        track.duracion = int(leer_palabra())
        escribirTrack(musicFile, track)
        print("\nDesea agregar otra cancion (s/n)? ", end="", flush=True)
        continuar = leer_caracter()

        if not (continuar.upper() == 'S'):
            break

    if musicFile is not None:
        musicFile.close()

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


def escribirTrack(archivo, dato):
    archivo.write(struct.pack("<i40si", dato.trackId,
                  dato.titulo.encode("utf-8"), dato.duracion))


if __name__ == "__main__":
    raise SystemExit(main())
