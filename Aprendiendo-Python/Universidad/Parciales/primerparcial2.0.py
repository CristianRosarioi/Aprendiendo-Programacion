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


estudiante1 = Estudiantes()
estudiante2 = Estudiantes()
estudiante3 = Estudiantes()
estudiante4 = Estudiantes()

notamayor = 0.0


def main():
    global notamayor
    print("DATOS DEL ESTUDIANTE 1")
    print("Matricula: ", end="", flush=True)
    estudiante1.matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiante1.primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiante1.primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiante1.edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiante1.sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiante1.notafinal = float(leer_palabra())
    leer_caracter()
    print("\nDATOS DEL ESTUDIANTE 2")
    print("Matricula: ", end="", flush=True)
    estudiante2.matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiante2.primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiante2.primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiante2.edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiante2.sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiante2.notafinal = float(leer_palabra())
    leer_caracter()
    print("\nDATOS DEL ESTUDIANTE 3")
    print("Matricula: ", end="", flush=True)
    estudiante3.matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiante3.primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiante3.primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiante3.edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiante3.sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiante3.notafinal = float(leer_palabra())
    leer_caracter()
    print("\nDATOS DEL ESTUDIANTE 4")
    print("Matricula: ", end="", flush=True)
    estudiante4.matricula = leer_linea_consola()
    print("Primer nombre: ", end="", flush=True)
    estudiante4.primernombre = leer_linea_consola()
    print("Primer apellido: ", end="", flush=True)
    estudiante4.primerapellido = leer_linea_consola()
    print("Edad: ", end="", flush=True)
    estudiante4.edad = int(leer_palabra())
    print("Sexo (F o M): ", end="", flush=True)
    estudiante4.sexo = leer_letra()
    print("Nota final: ", end="", flush=True)
    estudiante4.notafinal = float(leer_palabra())
    print("\nLista de los estudiantes:")
    print("Matricula | Nombre | Apellido | Edad | Sexo | Nota")
    print("------------------------------------------------")
    print(f"{estudiante1.matricula} | {estudiante1.primernombre} | {estudiante1.primerapellido} | {estudiante1.edad} | {estudiante1.sexo} | {estudiante1.notafinal:.6g}")
    print(f"{estudiante2.matricula} | {estudiante2.primernombre} | {estudiante2.primerapellido} | {estudiante2.edad} | {estudiante2.sexo} | {estudiante2.notafinal:.6g}")
    print(f"{estudiante3.matricula} | {estudiante3.primernombre} | {estudiante3.primerapellido} | {estudiante3.edad} | {estudiante3.sexo} | {estudiante3.notafinal:.6g}")
    print(f"{estudiante4.matricula} | {estudiante4.primernombre} | {estudiante4.primerapellido} | {estudiante4.edad} | {estudiante4.sexo} | {estudiante4.notafinal:.6g}")

    if ((estudiante1.notafinal >= estudiante2.notafinal) and (estudiante1.notafinal >= estudiante3.notafinal)) and (estudiante1.notafinal >= estudiante4.notafinal):
        notamayor = estudiante1.notafinal
    elif ((estudiante2.notafinal >= estudiante1.notafinal) and (estudiante2.notafinal >= estudiante3.notafinal)) and (estudiante2.notafinal >= estudiante4.notafinal):
        notamayor = estudiante2.notafinal
    elif ((estudiante3.notafinal >= estudiante1.notafinal) and (estudiante3.notafinal >= estudiante2.notafinal)) and (estudiante3.notafinal >= estudiante4.notafinal):
        notamayor = estudiante3.notafinal
    else:
        notamayor = estudiante4.notafinal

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
