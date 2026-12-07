# Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE» hasta «LA NOTA MAYOR ES».
import sys
import copy
from dataclasses import dataclass


@dataclass
class Estudiantes:
    matricula: str = ""
    primernombre: str = ""
    primerapellido: str = ""
    edad: int = 0
    sexo: str = ""
    notafinal: float = 0.0


def main():
    estudiantes = []

    estudiante = Estudiantes()

    CANTIDAD = 4
    numero = 0
    i = 0
    numero = 0

    while numero < CANTIDAD:
        print(f"\nDATOS DEL ESTUDIANTE {numero + 1}")
        print("Matricula: ", end="", flush=True)
        estudiante.matricula = leer_linea_consola()
        print("Primer nombre: ", end="", flush=True)
        estudiante.primernombre = leer_linea_consola()
        print("Primer apellido: ", end="", flush=True)
        estudiante.primerapellido = leer_linea_consola()
        print("Edad: ", end="", flush=True)
        estudiante.edad = int(leer_palabra())
        print("Sexo (F o M): ", end="", flush=True)
        estudiante.sexo = leer_letra()
        print("Nota final: ", end="", flush=True)
        estudiante.notafinal = float(leer_palabra())
        leer_caracter()
        estudiantes.append(copy.deepcopy(estudiante))

        numero += 1

    print("\nLista de los estudiantes:")
    print("Matricula | Nombre | Apellido | Edad | Sexo | Nota")
    print("------------------------------------------------")

    i = 0

    while i < len(estudiantes):
        print(f"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:.6g}")

        i += 1

    notamayor = estudiantes[0].notafinal
    i = 1

    while i < len(estudiantes):
        if estudiantes[i].notafinal > notamayor:
            notamayor = estudiantes[i].notafinal

        i += 1

    print(f"\nLA NOTA MAYOR ES: {notamayor:.6g}")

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
