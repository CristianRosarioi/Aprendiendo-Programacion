# Sigue mostrarEstudiante en el programa y observa la salida «Nombre».
import sys
from dataclasses import dataclass


@dataclass
class Estudiante:
    nombre: str = ""
    edad: int = 0
    nota: float = 0.0


def main():
    estudiante1 = Estudiante()
    print("Nombre: ", end="", flush=True)
    estudiante1.nombre = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiante1.edad = int(leer_palabra())
    print("Nota: ", end="", flush=True)
    estudiante1.nota = float(leer_palabra())
    mostrarEstudiante(estudiante1)

    return 0


def mostrarEstudiante(alumno):
    print("\nDATOS DEL ESTUDIANTE")
    print(f"Nombre: {alumno.nombre}")
    print(f"Edad: {alumno.edad}")
    print(f"Nota: {alumno.nota:.6g}")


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
