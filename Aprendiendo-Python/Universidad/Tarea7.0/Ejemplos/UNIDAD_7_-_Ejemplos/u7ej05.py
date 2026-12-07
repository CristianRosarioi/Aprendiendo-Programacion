# Práctica u7ej05: sigue los argumentos, los valores iniciales y el resultado del código.
import os
from dataclasses import dataclass


@dataclass
class Estudiante:
    matricula: str = ""
    nombre: str = ""
    carrera: int = 0


def main():
    linea = ""

    e = Estudiante()

    dataFile = None

    dataFile = abrir_r("estud1.txt")

    while not (dataFile is None or dataFile.tell() == os.fstat(dataFile.fileno()).st_size):
        linea = (leer_linea(dataFile) or "")
        print(f"{linea}")

    if dataFile is not None:
        dataFile.close()

    return 0


def leer_linea(archivo):
    linea = archivo.readline() if archivo is not None else ""

    return linea.rstrip("\n") if linea else None


def abrir_r(nombre):
    try:
        return open(nombre, "r", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
