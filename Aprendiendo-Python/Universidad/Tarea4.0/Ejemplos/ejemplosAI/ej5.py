# Sigue los datos desde el mensaje «Estudiante» hasta «Estudiante con la nota mayor».
import sys
import copy
from dataclasses import dataclass


@dataclass
class Estudiante:
    matricula: str = ""
    nombre: str = ""
    nota: float = 0.0


def main():
    estudiantes = []

    estudiante = Estudiante()

    CANTIDAD = 3
    i = 0
    posicionMayor = 0
    i = 0

    while i < CANTIDAD:
        print(f"\nEstudiante {i + 1}")
        print("Matricula: ", end="", flush=True)
        estudiante.matricula = leer_linea_consola()
        print("Nombre: ", end="", flush=True)
        estudiante.nombre = leer_linea_consola()
        print("Nota: ", end="", flush=True)
        estudiante.nota = float(leer_palabra())
        leer_caracter()
        estudiantes.append(copy.deepcopy(estudiante))

        i += 1

    print("\nMatricula | Nombre | Nota")

    i = 0

    while i < len(estudiantes):
        print(
            f"{estudiantes[i].matricula} | {estudiantes[i].nombre} | {estudiantes[i].nota:.6g}")

        if estudiantes[i].nota > estudiantes[posicionMayor].nota:
            posicionMayor = i

        i += 1

    print("\nEstudiante con la nota mayor:")
    print(f"{estudiantes[posicionMayor].nombre}")
    print(f"Nota: {estudiantes[posicionMayor].nota:.6g}")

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


if __name__ == "__main__":
    raise SystemExit(main())
