# Sigue los datos desde el mensaje «Matricula» hasta «Desea continuar (S/N)?».
import sys
from dataclasses import dataclass


@dataclass
class Estudiante:
    matricula: str = ""
    nombre: str = ""
    carrera: int = 0


def main():
    continuar = ""

    e = Estudiante()

    dataFile = None

    dataFile = abrir_a("estud1.txt")

    while True:
        print("Matricula: ", end="", flush=True)
        e.matricula = leer_linea_consola()
        print("Nombre   : ", end="", flush=True)
        e.nombre = leer_linea_consola()
        print("Carrera  : ", end="", flush=True)
        e.carrera = int(leer_palabra())
        leer_caracter()
        dataFile.write(f"{e.matricula:<15}{e.nombre:<35}{e.carrera:<10}\n")
        print("Desea continuar (S/N)? ", end="", flush=True)
        continuar = leer_letra()
        leer_caracter()

        if not ((continuar == 'S') or (continuar == 's')):
            break

    if dataFile is not None:
        dataFile.close()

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


def abrir_a(nombre):
    try:
        return open(nombre, "a", encoding="utf-8")
    except OSError:
        return None


if __name__ == "__main__":
    raise SystemExit(main())
