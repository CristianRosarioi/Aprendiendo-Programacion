# Sigue los datos desde el mensaje «DATOS DEL ESTUDIANTE 1» hasta «LA NOTA MAYOR ES».
import sys
from dataclasses import dataclass


@dataclass
class Estudiantes:
    matricula: str = ""
    primernombre: str = ""
    primerapellido: str = ""
    edad: int = 0
    sexo: str = ""
    notafinal: float = 0.0


estudiantes = [Estudiantes() for _ in range(4)]


def main():
    print("DATOS DEL ESTUDIANTE 1")
    print("Matricula: ", end="", flush=True)
    estudiantes[0].matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiantes[0].primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiantes[0].primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiantes[0].edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiantes[0].sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiantes[0].notafinal = float(leer_palabra())
    leer_caracter()
    print("\nDATOS DEL ESTUDIANTE 2")
    print("Matricula: ", end="", flush=True)
    estudiantes[1].matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiantes[1].primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiantes[1].primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiantes[1].edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiantes[1].sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiantes[1].notafinal = float(leer_palabra())
    leer_caracter()
    print("\nDATOS DEL ESTUDIANTE 3")
    print("Matricula: ", end="", flush=True)
    estudiantes[2].matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiantes[2].primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiantes[2].primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiantes[2].edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiantes[2].sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiantes[2].notafinal = float(leer_palabra())
    leer_caracter()
    print("\nDATOS DEL ESTUDIANTE 4")
    print("Matricula: ", end="", flush=True)
    estudiantes[3].matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiantes[3].primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiantes[3].primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiantes[3].edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiantes[3].sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiantes[3].notafinal = float(leer_palabra())
    print("\nLista de los estudiantes:")
    print("Matricula | Nombre | Apellido | Edad | Sexo | Nota")
    print("------------------------------------------------")

    for i in range(0, 4):
        print(f"{estudiantes[i].matricula} | {estudiantes[i].primernombre} | {estudiantes[i].primerapellido} | {estudiantes[i].edad} | {estudiantes[i].sexo} | {estudiantes[i].notafinal:.6g}")

    notamayor = estudiantes[0].notafinal

    for i in range(1, 4):
        if estudiantes[i].notafinal > notamayor:
            notamayor = estudiantes[i].notafinal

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
